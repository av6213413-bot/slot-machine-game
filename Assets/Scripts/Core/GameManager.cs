using UnityEngine;
using SlotMachine.Utilities;
using SlotMachine.Systems;

namespace SlotMachine.Core
{
    /// <summary>
    /// Central game manager that coordinates all game systems.
    /// Provides a single access point for game state and initialization.
    /// Uses singleton pattern for global access.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private SlotMachine slotMachine;
        [SerializeField] private AudioManager audioManager;

        private static GameManager _instance;

        /// <summary>
        /// Singleton pattern implementation.
        /// </summary>
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject managerGO = new GameObject("GameManager");
                    _instance = managerGO.AddComponent<GameManager>();
                    DontDestroyOnLoad(managerGO);
                }
                return _instance;
            }
        }

        private void Awake()
        {
            // Enforce singleton pattern
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            if (Constants.DEBUG_ENABLED)
            {
                Debug.Log("GameManager initialized");
            }
        }

        private void Start()
        {
            ValidateReferences();
        }

        /// <summary>
        /// Validates that all required systems are properly referenced.
        /// </summary>
        private void ValidateReferences()
        {
            if (slotMachine == null)
            {
                Debug.LogError("SlotMachine reference not set in GameManager!");
            }

            if (audioManager == null)
            {
                audioManager = FindObjectOfType<AudioManager>();
                if (audioManager == null)
                {
                    Debug.LogWarning("AudioManager not found in scene");
                }
            }

            if (Constants.DEBUG_ENABLED)
            {
                Debug.Log("GameManager references validated");
            }
        }

        // ===== SLOT MACHINE DELEGATION =====

        /// <summary>
        /// Attempts to spin the reels.
        /// </summary>
        public bool TrySpin()
        {
            return slotMachine.TrySpinReels();
        }

        /// <summary>
        /// Sets the bet amount.
        /// </summary>
        public bool SetBet(float amount)
        {
            return slotMachine.SetBet(amount);
        }

        /// <summary>
        /// Increases the bet.
        /// </summary>
        public void IncreaseBet()
        {
            slotMachine.IncreaseBet();
        }

        /// <summary>
        /// Decreases the bet.
        /// </summary>
        public void DecreaseBet()
        {
            slotMachine.DecreaseBet();
        }

        /// <summary>
        /// Sets bet to maximum.
        /// </summary>
        public void SetMaxBet()
        {
            slotMachine.SetMaxBet();
        }

        /// <summary>
        /// Sets bet to minimum.
        /// </summary>
        public void SetMinBet()
        {
            slotMachine.SetMinBet();
        }

        /// <summary>
        /// Resets the entire game.
        /// </summary>
        public void ResetGame()
        {
            slotMachine.ResetGame();
        }

        // ===== GETTERS =====

        public float GetBalance() => slotMachine.GetPlayerBalance();
        public float GetCurrentBet() => slotMachine.GetCurrentBet();
        public int GetTotalSpins() => slotMachine.GetTotalSpins();
        public GameState GetGameState() => slotMachine.GetGameState();
        public bool IsGameActive() => slotMachine.IsGameActive();
        public int GetTotalWins() => slotMachine.GetTotalWins();
        public float GetJackpot() => slotMachine.GetJackpotAmount();
        public float GetSessionPayouts() => slotMachine.GetSessionPayouts();
        public float GetWinRate() => slotMachine.GetWinRate();

        // ===== EVENTS =====

        public event System.Action<GameState> OnGameStateChanged
        {
            add { slotMachine.OnGameStateChanged += value; }
            remove { slotMachine.OnGameStateChanged -= value; }
        }

        public event System.Action<int[]> OnSpinResults
        {
            add { slotMachine.OnSpinResults += value; }
            remove { slotMachine.OnSpinResults -= value; }
        }

        public event System.Action<float> OnPayoutOccurred
        {
            add { slotMachine.OnPayoutOccurred += value; }
            remove { slotMachine.OnPayoutOccurred -= value; }
        }

        public event System.Action<WinResultType, float> OnWinDetected
        {
            add { slotMachine.OnWinDetected += value; }
            remove { slotMachine.OnWinDetected -= value; }
        }

        // ===== AUDIO DELEGATION =====

        /// <summary>
        /// Plays a sound effect.
        /// </summary>
        public void PlaySFX(AudioClipType clipType, float volume = 1f)
        {
            if (audioManager != null)
            {
                audioManager.PlaySFX(clipType, volume);
            }
        }

        /// <summary>
        /// Plays background music.
        /// </summary>
        public void PlayMusic(AudioClipType clipType, float volume = 1f)
        {
            if (audioManager != null)
            {
                audioManager.PlayMusic(clipType, volume);
            }
        }

        /// <summary>
        /// Stops background music.
        /// </summary>
        public void StopMusic()
        {
            if (audioManager != null)
            {
                audioManager.StopMusic();
            }
        }

        /// <summary>
        /// Sets master volume.
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            if (audioManager != null)
            {
                audioManager.SetMasterVolume(volume);
            }
        }

        /// <summary>
        /// Mutes all audio.
        /// </summary>
        public void MuteAll()
        {
            if (audioManager != null)
            {
                audioManager.MuteAll();
            }
        }

        /// <summary>
        /// Unmutes all audio.
        /// </summary>
        public void UnmuteAll()
        {
            if (audioManager != null)
            {
                audioManager.UnmuteAll();
            }
        }

        // ===== DEBUG =====

        /// <summary>
        /// Prints current game state to console.
        /// </summary>
        public void PrintGameState()
        {
            if (Constants.DEBUG_ENABLED)
            {
                Debug.Log("=== GAME STATE ===");
                Debug.Log($"Balance: ${GetBalance()}");
                Debug.Log($"Bet: ${GetCurrentBet()}");
                Debug.Log($"Total Spins: {GetTotalSpins()}");
                Debug.Log($"Total Wins: {GetTotalWins()}");
                Debug.Log($"Win Rate: {CurrencyFormatter.FormatPercentage(GetWinRate() * 100f)}");
                Debug.Log($"Session Payouts: ${GetSessionPayouts()}");
                Debug.Log($"Jackpot: ${GetJackpot()}");
                Debug.Log($"Game State: {GetGameState()}");
            }
        }
    }
}
