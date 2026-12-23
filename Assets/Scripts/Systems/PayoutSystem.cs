using UnityEngine;
using SlotMachine.Utilities;

namespace SlotMachine.Systems
{
    /// <summary>
    /// Manages win detection and payout calculation.
    /// Determines if the player has won, calculates the payout amount,
    /// and identifies the type of win for animation/sound purposes.
    /// </summary>
    public class PayoutSystem
    {
        private float _currentJackpot = 0f;
        private float _totalPayoutsThisSession = 0f;
        private int _totalWinsThisSession = 0;

        /// <summary>
        /// Initializes the payout system and loads saved jackpot amount.
        /// </summary>
        public PayoutSystem()
        {
            _currentJackpot = PlayerPrefs.GetFloat(Constants.PLAYERPREFS_JACKPOT, 0f);
        }

        /// <summary>
        /// Checks if the player has won based on the three reel results.
        /// </summary>
        /// <param name="reel1Symbol">Symbol on first reel</param>
        /// <param name="reel2Symbol">Symbol on second reel</param>
        /// <param name="reel3Symbol">Symbol on third reel</param>
        /// <returns>True if all symbols match or contain wild</returns>
        public bool CheckWin(int reel1Symbol, int reel2Symbol, int reel3Symbol)
        {
            // Check if all three symbols are the same
            if (reel1Symbol == reel2Symbol && reel2Symbol == reel3Symbol)
            {
                return true;
            }

            // Check if any symbol is wild (matches all)
            int wildSymbolIndex = Constants.SYMBOL_WILD;
            if (reel1Symbol == wildSymbolIndex || reel2Symbol == wildSymbolIndex || reel3Symbol == wildSymbolIndex)
            {
                // Wild acts as a wildcard - check if at least two symbols match
                return true;
            }

            return false;
        }

        /// <summary>
        /// Calculates the payout for a winning combination.
        /// </summary>
        /// <param name="reel1Symbol">Symbol on first reel</param>
        /// <param name="reel2Symbol">Symbol on second reel</param>
        /// <param name="reel3Symbol">Symbol on third reel</param>
        /// <param name="betAmount">The amount the player bet</param>
        /// <returns>Payout amount</returns>
        public float CalculatePayout(int reel1Symbol, int reel2Symbol, int reel3Symbol, float betAmount)
        {
            if (!CheckWin(reel1Symbol, reel2Symbol, reel3Symbol))
            {
                return 0f;
            }

            // Get the multiplier for the winning symbol
            float multiplier = GetSymbolMultiplier(reel1Symbol, reel2Symbol, reel3Symbol);

            // Calculate base payout
            float payout = betAmount * multiplier;

            // Apply rare symbol bonus
            if (IsRareSymbolWin(reel1Symbol, reel2Symbol, reel3Symbol))
            {
                payout *= Constants.RARE_SYMBOL_BONUS;
            }

            // Apply wild bonus if applicable
            if (ContainsWild(reel1Symbol, reel2Symbol, reel3Symbol))
            {
                payout *= Constants.WILD_BONUS_MULTIPLIER;
            }

            if (Constants.LOG_PAYOUT_CALCULATIONS)
            {
                Debug.Log($"Payout Calculation: {reel1Symbol},{reel2Symbol},{reel3Symbol} | Bet: {betAmount} | Multiplier: {multiplier} | Total Payout: {payout}");
            }

            return payout;
        }

        /// <summary>
        /// Determines the type of win based on the symbols.
        /// </summary>
        /// <param name="reel1Symbol">Symbol on first reel</param>
        /// <param name="reel2Symbol">Symbol on second reel</param>
        /// <param name="reel3Symbol">Symbol on third reel</param>
        /// <returns>The type of win that occurred</returns>
        public WinResultType DetermineWinType(int reel1Symbol, int reel2Symbol, int reel3Symbol)
        {
            if (!CheckWin(reel1Symbol, reel2Symbol, reel3Symbol))
            {
                return WinResultType.Loss;
            }

            // Check for wild win
            if (ContainsWild(reel1Symbol, reel2Symbol, reel3Symbol))
            {
                return WinResultType.WildWin;
            }

            // Check for rare symbol win
            if (IsRareSymbolWin(reel1Symbol, reel2Symbol, reel3Symbol))
            {
                return WinResultType.RareSymbolWin;
            }

            return WinResultType.RegularWin;
        }

        /// <summary>
        /// Gets the multiplier value for a winning symbol combination.
        /// </summary>
        private float GetSymbolMultiplier(int reel1Symbol, int reel2Symbol, int reel3Symbol)
        {
            // Determine which symbol won (handle wild cards)
            int winningSymbol = reel1Symbol;
            if (reel1Symbol == Constants.SYMBOL_WILD)
            {
                winningSymbol = reel2Symbol != Constants.SYMBOL_WILD ? reel2Symbol : reel3Symbol;
            }

            return GetSymbolMultiplier(winningSymbol);
        }

        /// <summary>
        /// Gets the multiplier value for a specific symbol type.
        /// </summary>
        private float GetSymbolMultiplier(int symbolIndex)
        {
            return symbolIndex switch
            {
                Constants.SYMBOL_CHERRY => Constants.CHERRY_MULTIPLIER,
                Constants.SYMBOL_LEMON => Constants.LEMON_MULTIPLIER,
                Constants.SYMBOL_ORANGE => Constants.ORANGE_MULTIPLIER,
                Constants.SYMBOL_BELL => Constants.BELL_MULTIPLIER,
                Constants.SYMBOL_SEVEN => Constants.SEVEN_MULTIPLIER,
                Constants.SYMBOL_WILD => Constants.WILD_MULTIPLIER,
                _ => 1f
            };
        }

        /// <summary>
        /// Checks if the winning combination is a rare symbol (high multiplier).
        /// </summary>
        private bool IsRareSymbolWin(int reel1Symbol, int reel2Symbol, int reel3Symbol)
        {
            // Rare symbols are seven and bell
            int mainSymbol = reel1Symbol;
            if (mainSymbol == Constants.SYMBOL_WILD)
            {
                mainSymbol = reel2Symbol != Constants.SYMBOL_WILD ? reel2Symbol : reel3Symbol;
            }

            return mainSymbol == Constants.SYMBOL_SEVEN || mainSymbol == Constants.SYMBOL_BELL;
        }

        /// <summary>
        /// Checks if the combination contains a wild symbol.
        /// </summary>
        private bool ContainsWild(int reel1Symbol, int reel2Symbol, int reel3Symbol)
        {
            return reel1Symbol == Constants.SYMBOL_WILD ||
                   reel2Symbol == Constants.SYMBOL_WILD ||
                   reel3Symbol == Constants.SYMBOL_WILD;
        }

        /// <summary>
        /// Adds amount to the progressive jackpot.
        /// </summary>
        /// <param name="amount">Amount to add</param>
        public void AddToJackpot(float amount)
        {
            _currentJackpot += amount;
            PlayerPrefs.SetFloat(Constants.PLAYERPREFS_JACKPOT, _currentJackpot);
        }

        /// <summary>
        /// Attempts to trigger the jackpot based on probability.
        /// </summary>
        /// <param name="rngSystem">The RNG system for probability checks</param>
        /// <param name="betAmount">The current bet amount</param>
        /// <returns>Jackpot amount if won, 0 if not won</returns>
        public float CheckJackpotTrigger(RNGSystem rngSystem, float betAmount)
        {
            // Jackpot probability: very rare, approximately 0.1% per spin when betting max
            float jackpotProbability = (betAmount / Constants.MAXIMUM_BET) * 0.001f;

            if (rngSystem.CheckRandomEvent(jackpotProbability) && _currentJackpot > 0)
            {
                float winAmount = _currentJackpot;
                _currentJackpot = 0f;
                PlayerPrefs.SetFloat(Constants.PLAYERPREFS_JACKPOT, 0f);
                return winAmount;
            }

            return 0f;
        }

        /// <summary>
        /// Records a win for statistics tracking.
        /// </summary>
        /// <param name="payoutAmount">The amount won</param>
        public void RecordWin(float payoutAmount)
        {
            _totalWinsThisSession++;
            _totalPayoutsThisSession += payoutAmount;

            // Update player prefs for persistent tracking
            int totalWins = PlayerPrefs.GetInt(Constants.PLAYERPREFS_TOTAL_WINS, 0) + 1;
            PlayerPrefs.SetInt(Constants.PLAYERPREFS_TOTAL_WINS, totalWins);
        }

        /// <summary>
        /// Gets the current jackpot amount.
        /// </summary>
        public float GetCurrentJackpot()
        {
            return _currentJackpot;
        }

        /// <summary>
        /// Gets total payouts in this session.
        /// </summary>
        public float GetSessionPayouts()
        {
            return _totalPayoutsThisSession;
        }

        /// <summary>
        /// Gets total wins in this session.
        /// </summary>
        public int GetSessionWins()
        {
            return _totalWinsThisSession;
        }

        /// <summary>
        /// Gets the win rate for this session (wins / total spins).
        /// </summary>
        public float GetSessionWinRate(int totalSpins)
        {
            if (totalSpins == 0) return 0f;
            return (float)_totalWinsThisSession / totalSpins;
        }

        /// <summary>
        /// Resets the jackpot to a base amount.
        /// </summary>
        public void ResetJackpot()
        {
            _currentJackpot = 100f; // Base jackpot amount
            PlayerPrefs.SetFloat(Constants.PLAYERPREFS_JACKPOT, _currentJackpot);
        }

        /// <summary>
        /// Gets detailed win information as a formatted string.
        /// </summary>
        public string GetWinDetails(WinResultType winType, float payoutAmount)
        {
            return winType switch
            {
                WinResultType.Loss => "No Match - Better Luck Next Time!",
                WinResultType.RegularWin => $"Match! Won {Utilities.CurrencyFormatter.FormatCurrencyWithSymbol(payoutAmount)}",
                WinResultType.RareSymbolWin => $"Rare Match! Won {Utilities.CurrencyFormatter.FormatCurrencyWithSymbol(payoutAmount)}",
                WinResultType.WildWin => $"Wild Match! Won {Utilities.CurrencyFormatter.FormatCurrencyWithSymbol(payoutAmount)}",
                WinResultType.JackpotWin => $"🎉 JACKPOT! Won {Utilities.CurrencyFormatter.FormatCurrencyWithSymbol(payoutAmount)}",
                _ => "Spin Complete"
            };
        }
    }
}
