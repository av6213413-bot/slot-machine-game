using UnityEngine;

namespace SlotMachine.Utilities
{
    /// <summary>
    /// Central repository for all game constants.
    /// Maintains consistency across the codebase and simplifies balance adjustments.
    /// </summary>
    public static class Constants
    {
        // ===== GAME SETTINGS =====
        public const float STARTING_BALANCE = 1000f;
        public const float MINIMUM_BET = 10f;
        public const float MAXIMUM_BET = 500f;
        public const float BET_INCREMENT = 10f;

        // ===== REEL SETTINGS =====
        public const int REEL_COUNT = 3;
        public const int SYMBOL_COUNT_PER_REEL = 6;
        public const float REEL_SPIN_DURATION = 0.8f;
        public const float REEL_STOP_DELAY = 0.2f; // Delay between each reel stopping
        public const float SYMBOL_SIZE = 150f;
        public const float SPIN_SPEED = 1500f; // Units per second

        // ===== SYMBOL INDICES =====
        public const int SYMBOL_CHERRY = 0;
        public const int SYMBOL_LEMON = 1;
        public const int SYMBOL_ORANGE = 2;
        public const int SYMBOL_BELL = 3;
        public const int SYMBOL_SEVEN = 4;
        public const int SYMBOL_WILD = 5;

        // ===== PAYOUT MULTIPLIERS =====
        public const float CHERRY_MULTIPLIER = 2f;
        public const float LEMON_MULTIPLIER = 3f;
        public const float ORANGE_MULTIPLIER = 4f;
        public const float BELL_MULTIPLIER = 5f;
        public const float SEVEN_MULTIPLIER = 10f;
        public const float WILD_MULTIPLIER = 2f;
        public const float WILD_BONUS_MULTIPLIER = 1.1f; // 10% bonus when wild is in combination

        // ===== RARE SYMBOL BONUSES =====
        public const float RARE_SYMBOL_BONUS = 1.5f; // 50% bonus for three rare symbols
        public const float JACKPOT_ACCUMULATION_RATE = 0.02f; // 2% of each bet goes to jackpot

        // ===== UI SETTINGS =====
        public const float UI_TRANSITION_DURATION = 0.3f;
        public const float TEXT_TRANSITION_DURATION = 0.5f;

        // ===== ANIMATION SETTINGS =====
        public const float PARTICLE_EFFECT_DURATION = 2f;
        public const float WIN_ANIMATION_SCALE = 1.2f;
        public const float WIN_ANIMATION_DURATION = 0.5f;

        // ===== AUDIO SETTINGS =====
        public const float MASTER_VOLUME = 1f;
        public const float MUSIC_VOLUME = 0.5f;
        public const float SFX_VOLUME = 0.8f;
        public const float SPIN_SOUND_PITCH = 1f;

        // ===== GAMEPLAY BALANCE =====
        public const bool DYNAMIC_DIFFICULTY_ENABLED = false;
        public const float WIN_RATE_TARGET = 0.35f; // Target 35% win rate
        public const float WIN_RATE_ADJUSTMENT_THRESHOLD = 0.1f; // Adjust if off by 10%

        // ===== STORAGE KEYS =====
        public const string PLAYERPREFS_BALANCE = "PlayerBalance";
        public const string PLAYERPREFS_TOTAL_SPINS = "TotalSpins";
        public const string PLAYERPREFS_TOTAL_WINS = "TotalWins";
        public const string PLAYERPREFS_JACKPOT = "JackpotAmount";
        public const string PLAYERPREFS_LAST_RESET = "LastResetDate";

        // ===== DEBUG SETTINGS =====
        public const bool DEBUG_ENABLED = true;
        public const bool LOG_RNG_RESULTS = false;
        public const bool LOG_PAYOUT_CALCULATIONS = false;
    }
}
