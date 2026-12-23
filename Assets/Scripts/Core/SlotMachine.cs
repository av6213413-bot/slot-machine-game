using UnityEngine;
using SlotMachine.Systems;
using SlotMachine.Utilities;
using System.Collections;
using System.Collections.Generic;

namespace SlotMachine.Core
{
    /// <summary>
    /// Main orchestrator for the slot machine game logic.
    /// Coordinates reel spinning, win checking, and payout calculation.
    /// Acts as the central controller that manages game flow.
    /// </summary>
    public class SlotMachine : MonoBehaviour
    {
        [SerializeField] private ReelController[] reels = new ReelController[Constants.REEL_COUNT];

        private RNGSystem _rngSystem;
        private PayoutSystem _payoutSystem;
        private GameState _gameState = GameState.Idle;
        
        private float _currentBet = Constants.MINIMUM_BET;
        private float _playerBalance = Constants.STARTING_BALANCE;
        private int _totalSpins = 0;

        // Events for UI communication
        public event System.Action<GameState> OnGameStateChanged;
        public event System.Action<int[]> OnSpinResults;
        public event System.Action<float> OnPayoutOccurred;
        public event System.Action<WinResultType, float> OnWinDetected;

        private void Start()
        {
            InitializeGame();
            LoadPlayerData();
        }

        /// <summary>
        /// Initializes all game systems and reels.
        /// </summary>
        private void InitializeGame()
        {
            // Create and initialize systems
            _rngSystem = new RNGSystem();
            _payoutSystem = new PayoutSystem();

            // Initialize all reels
            foreach (ReelController reel in reels)
            {
                if (reel != null)
                {
                    reel.Initialize(_rngSystem);
                }
            }

            SetGameState(GameState.Idle);

            if (Constants.DEBUG_ENABLED)
            {
                Debug.Log("SlotMachine initialized successfully");
                Debug.Log($"Starting balance: ${_playerBalance}");
            }
        }

        /// <summary>
        /// Attempts to start a spin if the game is in a valid state.
        /// </summary>
        public bool TrySpinReels()
        {
            // Validate spin conditions
            if (_gameState != GameState.Idle)
            {
                if (Constants.DEBUG_ENABLED)
                    Debug.LogWarning("Cannot spin - game not in idle state");
                return false;
            }

            if (_playerBalance < _currentBet)
            {
                if (Constants.DEBUG_ENABLED)
                    Debug.LogWarning("Cannot spin - insufficient balance");
                SetGameState(GameState.GameOver);
                return false;
            }

            // Deduct bet from balance
            _playerBalance -= _currentBet;
            _totalSpins++;

            // Update jackpot
            _payoutSystem.AddToJackpot(_currentBet * Constants.JACKPOT_ACCUMULATION_RATE);

            // Start spinning
            StartCoroutine(SpinReelsCoroutine());
            return true;
        }

        /// <summary>
        /// Coroutine that orchestrates the entire spin sequence.
        /// </summary>
        private IEnumerator SpinReelsCoroutine()
        {
            SetGameState(GameState.Spinning);

            // Start all reels spinning simultaneously
            foreach (ReelController reel in reels)
            {
                if (reel != null)
                {
                    reel.StartSpinning();
                }
            }

            // Wait for spin duration
            yield return new WaitForSeconds(Constants.REEL_SPIN_DURATION);

            // Generate random final symbols for each reel
            int[] finalSymbols = new int[Constants.REEL_COUNT];
            for (int i = 0; i < Constants.REEL_COUNT; i++)
            {
                finalSymbols[i] = _rngSystem.GenerateRandomSymbol();
            }

            // Stop reels with staggered animation
            SetGameState(GameState.Stopping);
            yield return StartCoroutine(StopReelsSequentially(finalSymbols));

            // Check for win
            yield return StartCoroutine(EvaluateSpinResults(finalSymbols));

            // Return to idle
            SetGameState(GameState.Idle);
        }

        /// <summary>
        /// Stops reels one at a time with animation.
        /// </summary>
        private IEnumerator StopReelsSequentially(int[] finalSymbols)
        {
            for (int i = 0; i < Constants.REEL_COUNT; i++)
            {
                if (reels[i] != null)
                {
                    reels[i].StopSpinning(finalSymbols[i]);
                }

                // Add delay between reel stops for dramatic effect
                yield return new WaitForSeconds(Constants.REEL_STOP_DELAY);
            }
        }

        /// <summary>
        /// Evaluates the spin results and determines if there's a win.
        /// </summary>
        private IEnumerator EvaluateSpinResults(int[] finalSymbols)
        {
            // Set the final symbols on reels
            for (int i = 0; i < Constants.REEL_COUNT; i++)
            {
                if (reels[i] != null)
                {
                    reels[i].SetFinalSymbol(finalSymbols[i]);
                }
            }

            yield return new WaitForSeconds(0.5f); // Pause to show final result

            // Check for win
            if (_payoutSystem.CheckWin(finalSymbols[0], finalSymbols[1], finalSymbols[2]))
            {
                // Calculate payout
                float payout = _payoutSystem.CalculatePayout(finalSymbols[0], finalSymbols[1], finalSymbols[2], _currentBet);
                
                // Check for jackpot
                float jackpot = _payoutSystem.CheckJackpotTrigger(_rngSystem, _currentBet);
                if (jackpot > 0)
                {
                    payout += jackpot;
                    OnWinDetected?.Invoke(WinResultType.JackpotWin, payout);
                }
                else
                {
                    WinResultType winType = _payoutSystem.DetermineWinType(finalSymbols[0], finalSymbols[1], finalSymbols[2]);
                    OnWinDetected?.Invoke(winType, payout);
                }

                // Add payout to balance
                _playerBalance += payout;
                _payoutSystem.RecordWin(payout);
                OnPayoutOccurred?.Invoke(payout);

                if (Constants.DEBUG_ENABLED)
                {
                    Debug.Log($"WIN! Symbols: {finalSymbols[0]},{finalSymbols[1]},{finalSymbols[2]} | Payout: ${payout}");
                }
            }
            else
            {
                OnWinDetected?.Invoke(WinResultType.Loss, 0);

                if (Constants.DEBUG_ENABLED)
                {
                    Debug.Log($"LOSS. Symbols: {finalSymbols[0]},{finalSymbols[1]},{finalSymbols[2]}");
                }
            }

            // Notify UI of spin results
            OnSpinResults?.Invoke(finalSymbols);

            // Save player progress
            SavePlayerData();
        }

        /// <summary>
        /// Sets the current bet amount.
        /// </summary>
        public bool SetBet(float amount)
        {
            amount = Mathf.Clamp(amount, Constants.MINIMUM_BET, Constants.MAXIMUM_BET);
            _currentBet = amount;
            return true;
        }

        /// <summary>
        /// Increases the current bet by increment.
        /// </summary>
        public void IncreaseBet()
        {
            SetBet(_currentBet + Constants.BET_INCREMENT);
        }

        /// <summary>
        /// Decreases the current bet by increment.
        /// </summary>
        public void DecreaseBet()
        {
            SetBet(_currentBet - Constants.BET_INCREMENT);
        }

        /// <summary>
        /// Sets bet to maximum allowed.
        /// </summary>
        public void SetMaxBet()
        {
            SetBet(Constants.MAXIMUM_BET);
        }

        /// <summary>
        /// Sets bet to minimum allowed.
        /// </summary>
        public void SetMinBet()
        {
            SetBet(Constants.MINIMUM_BET);
        }

        /// <summary>
        /// Changes the game state.
        /// </summary>
        private void SetGameState(GameState newState)
        {
            if (_gameState != newState)
            {
                _gameState = newState;
                OnGameStateChanged?.Invoke(newState);

                if (Constants.DEBUG_ENABLED)
                {
                    Debug.Log($"Game State: {newState}");
                }
            }
        }

        /// <summary>
        /// Saves player data to persistent storage.
        /// </summary>
        private void SavePlayerData()
        {
            PlayerPrefs.SetFloat(Constants.PLAYERPREFS_BALANCE, _playerBalance);
            PlayerPrefs.SetInt(Constants.PLAYERPREFS_TOTAL_SPINS, _totalSpins);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Loads player data from persistent storage.
        /// </summary>
        private void LoadPlayerData()
        {
            _playerBalance = PlayerPrefs.GetFloat(Constants.PLAYERPREFS_BALANCE, Constants.STARTING_BALANCE);
            _totalSpins = PlayerPrefs.GetInt(Constants.PLAYERPREFS_TOTAL_SPINS, 0);
        }

        /// <summary>
        /// Resets the game to initial state with starting balance.
        /// </summary>
        public void ResetGame()
        {
            _playerBalance = Constants.STARTING_BALANCE;
            _totalSpins = 0;
            _currentBet = Constants.MINIMUM_BET;
            PlayerPrefs.DeleteAll();
            SavePlayerData();

            foreach (ReelController reel in reels)
            {
                if (reel != null)
                {
                    reel.Reset();
                }
            }

            SetGameState(GameState.Idle);
        }

        // ===== GETTERS =====

        public float GetPlayerBalance() => _playerBalance;
        public float GetCurrentBet() => _currentBet;
        public int GetTotalSpins() => _totalSpins;
        public GameState GetGameState() => _gameState;
        public bool IsGameActive() => _gameState != GameState.GameOver;
        public int GetTotalWins() => _payoutSystem.GetSessionWins();
        public float GetJackpotAmount() => _payoutSystem.GetCurrentJackpot();
        public float GetSessionPayouts() => _payoutSystem.GetSessionPayouts();

        public float GetWinRate()
        {
            if (_totalSpins == 0) return 0f;
            return (float)GetTotalWins() / _totalSpins;
        }
    }
}
