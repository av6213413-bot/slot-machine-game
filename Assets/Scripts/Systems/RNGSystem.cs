using UnityEngine;
using SlotMachine.Utilities;

namespace SlotMachine.Systems
{
    /// <summary>
    /// Fair and unpredictable random number generation system.
    /// Ensures game outcomes are truly random while maintaining game balance.
    /// Uses weighted probability distribution for symbol generation.
    /// </summary>
    public class RNGSystem
    {
        private System.Random _random;
        
        // Weight distribution for each symbol type (affects probability)
        private float[] _symbolWeights;

        /// <summary>
        /// Initializes the RNG system with time-based seeding.
        /// Different seed each time ensures varied gameplay.
        /// </summary>
        public RNGSystem()
        {
            // Use system time as seed for true randomness
            int seed = System.DateTime.Now.Millisecond + System.DateTime.Now.Second * 1000;
            _random = new System.Random(seed);
            
            // Initialize symbol weight distribution
            // Higher weight = more common symbol
            InitializeSymbolWeights();
        }

        /// <summary>
        /// Initializes the probability weights for each symbol.
        /// Weights determine how often each symbol appears.
        /// </summary>
        private void InitializeSymbolWeights()
        {
            _symbolWeights = new float[6]
            {
                1.0f,  // Cherry: Common (high probability)
                1.0f,  // Lemon: Common
                0.8f,  // Orange: Uncommon
                0.6f,  // Bell: Rare
                0.4f,  // Seven: Very Rare
                0.2f   // Wild: Extremely Rare
            };

            // Normalize weights (optional, makes calculation easier)
            NormalizeWeights();
        }

        /// <summary>
        /// Normalizes the symbol weights so they sum to 1.0.
        /// This makes probability calculation more intuitive.
        /// </summary>
        private void NormalizeWeights()
        {
            float totalWeight = 0f;
            foreach (float weight in _symbolWeights)
            {
                totalWeight += weight;
            }

            if (totalWeight > 0)
            {
                for (int i = 0; i < _symbolWeights.Length; i++)
                {
                    _symbolWeights[i] /= totalWeight;
                }
            }
        }

        /// <summary>
        /// Generates a random symbol index based on weighted probability.
        /// Uses cumulative distribution function for fair selection.
        /// </summary>
        /// <returns>A random symbol index (0-5)</returns>
        public int GenerateRandomSymbol()
        {
            float randomValue = (float)_random.NextDouble();
            float cumulativeProbability = 0f;

            for (int i = 0; i < _symbolWeights.Length; i++)
            {
                cumulativeProbability += _symbolWeights[i];
                if (randomValue <= cumulativeProbability)
                {
                    if (Constants.LOG_RNG_RESULTS)
                    {
                        Debug.Log($"RNG: Generated symbol {i} with random value {randomValue:F3}");
                    }
                    return i;
                }
            }

            // Fallback (should rarely happen)
            return 0;
        }

        /// <summary>
        /// Generates an array of random symbols for a reel.
        /// </summary>
        /// <param name="count">Number of symbols to generate</param>
        /// <returns>Array of random symbol indices</returns>
        public int[] GenerateRandomSymbols(int count)
        {
            int[] symbols = new int[count];
            for (int i = 0; i < count; i++)
            {
                symbols[i] = GenerateRandomSymbol();
            }
            return symbols;
        }

        /// <summary>
        /// Generates a random integer within a range.
        /// </summary>
        /// <param name="min">Minimum value (inclusive)</param>
        /// <param name="max">Maximum value (exclusive)</param>
        /// <returns>Random integer</returns>
        public int GenerateRandomInt(int min, int max)
        {
            return _random.Next(min, max);
        }

        /// <summary>
        /// Generates a random float between 0 and 1.
        /// </summary>
        /// <returns>Random float</returns>
        public float GenerateRandomFloat()
        {
            return (float)_random.NextDouble();
        }

        /// <summary>
        /// Generates a random float within a range.
        /// </summary>
        /// <param name="min">Minimum value</param>
        /// <param name="max">Maximum value</param>
        /// <returns>Random float</returns>
        public float GenerateRandomFloat(float min, float max)
        {
            return Mathf.Lerp(min, max, (float)_random.NextDouble());
        }

        /// <summary>
        /// Determines if a random event occurs with given probability.
        /// Used for triggering jackpot and special events.
        /// </summary>
        /// <param name="probability">Probability of event (0-1)</param>
        /// <returns>True if event occurs</returns>
        public bool CheckRandomEvent(float probability)
        {
            return GenerateRandomFloat() < probability;
        }

        /// <summary>
        /// Adjusts symbol weights for dynamic difficulty.
        /// Allows increasing win frequency for struggling players.
        /// </summary>
        /// <param name="winRate">Current win rate (0-1)</param>
        public void AdjustDifficultyWeights(float winRate)
        {
            if (!Constants.DYNAMIC_DIFFICULTY_ENABLED)
                return;

            // If win rate is too low, increase rare symbol probability
            if (winRate < Constants.WIN_RATE_TARGET - Constants.WIN_RATE_ADJUSTMENT_THRESHOLD)
            {
                _symbolWeights[Constants.SYMBOL_SEVEN] *= 1.1f;    // Increase rare symbols
                _symbolWeights[Constants.SYMBOL_WILD] *= 1.15f;    // Increase wild
                _symbolWeights[Constants.SYMBOL_CHERRY] *= 0.95f;  // Slightly decrease common
            }
            // If win rate is too high, decrease rare symbol probability
            else if (winRate > Constants.WIN_RATE_TARGET + Constants.WIN_RATE_ADJUSTMENT_THRESHOLD)
            {
                _symbolWeights[Constants.SYMBOL_SEVEN] *= 0.9f;    // Decrease rare symbols
                _symbolWeights[Constants.SYMBOL_WILD] *= 0.85f;    // Decrease wild
                _symbolWeights[Constants.SYMBOL_CHERRY] *= 1.05f;  // Slightly increase common
            }

            // Renormalize after adjustments
            NormalizeWeights();

            if (Constants.DEBUG_ENABLED)
            {
                Debug.Log($"Difficulty adjusted for win rate: {winRate:F2}");
            }
        }

        /// <summary>
        /// Sets a custom seed for reproducible results (useful for testing).
        /// </summary>
        /// <param name="seed">The seed value</param>
        public void SetSeed(int seed)
        {
            _random = new System.Random(seed);
        }

        /// <summary>
        /// Gets the current probability of a specific symbol.
        /// </summary>
        /// <param name="symbolIndex">The symbol index</param>
        /// <returns>Probability value (0-1)</returns>
        public float GetSymbolProbability(int symbolIndex)
        {
            if (symbolIndex >= 0 && symbolIndex < _symbolWeights.Length)
            {
                return _symbolWeights[symbolIndex];
            }
            return 0f;
        }

        /// <summary>
        /// Calculates the expected return on investment (RTP) based on current weights.
        /// RTP is calculated by considering payout multipliers and probabilities.
        /// </summary>
        /// <returns>Return-to-Player percentage (0-100)</returns>
        public float CalculateRTP()
        {
            // Simplified RTP calculation
            // In a real slot machine, this would be more complex
            float avgMultiplier = 0f;
            
            avgMultiplier += _symbolWeights[Constants.SYMBOL_CHERRY] * Constants.CHERRY_MULTIPLIER;
            avgMultiplier += _symbolWeights[Constants.SYMBOL_LEMON] * Constants.LEMON_MULTIPLIER;
            avgMultiplier += _symbolWeights[Constants.SYMBOL_ORANGE] * Constants.ORANGE_MULTIPLIER;
            avgMultiplier += _symbolWeights[Constants.SYMBOL_BELL] * Constants.BELL_MULTIPLIER;
            avgMultiplier += _symbolWeights[Constants.SYMBOL_SEVEN] * Constants.SEVEN_MULTIPLIER;
            avgMultiplier += _symbolWeights[Constants.SYMBOL_WILD] * Constants.WILD_MULTIPLIER;

            // Win probability (3 symbols matching out of 3 reels)
            // This is roughly (average symbol count per symbol)^-2 for three matching
            float winProbability = 0.35f; // Approximate based on symbol distribution
            
            return (avgMultiplier * winProbability) * 100f;
        }
    }
}
