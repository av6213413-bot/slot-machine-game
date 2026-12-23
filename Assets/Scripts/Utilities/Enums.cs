namespace SlotMachine.Utilities
{
    /// <summary>
    /// Enumeration for different symbol types in the slot machine.
    /// </summary>
    public enum SymbolType
    {
        Cherry = 0,
        Lemon = 1,
        Orange = 2,
        Bell = 3,
        Seven = 4,
        Wild = 5
    }

    /// <summary>
    /// Enumeration for game states.
    /// Ensures only valid state transitions occur.
    /// </summary>
    public enum GameState
    {
        Idle,           // Game is ready for input
        Spinning,       // Reels are currently spinning
        Stopping,       // Reels are stopping (animated stop sequence)
        ResultDisplay,  // Showing win/loss result
        GameOver        // Game has ended (no balance)
    }

    /// <summary>
    /// Enumeration for reel animation states.
    /// </summary>
    public enum ReelState
    {
        Idle,      // Not spinning
        Spinning,  // Currently spinning
        Stopping   // Animating to final position
    }

    /// <summary>
    /// Enumeration for win result types.
    /// Affects payout calculation and animation selection.
    /// </summary>
    public enum WinResultType
    {
        Loss,              // No matching symbols
        RegularWin,        // Three matching symbols
        RareSymbolWin,     // Three matching rare symbols (bonus applied)
        WildWin,           // Win with wild symbol
        JackpotWin,        // Rare jackpot trigger
        ProgressiveWin     // Multiple wins in sequence
    }

    /// <summary>
    /// Enumeration for UI panel types.
    /// Allows easy switching between different UI states.
    /// </summary>
    public enum UIPanelType
    {
        MainGame,
        BettingPanel,
        ResultPanel,
        GameOverPanel,
        SettingsPanel
    }

    /// <summary>
    /// Enumeration for button types.
    /// Different buttons have different interactions.
    /// </summary>
    public enum ButtonType
    {
        Spin,
        BetIncrease,
        BetDecrease,
        MaxBet,
        MinBet,
        Settings,
        Exit
    }

    /// <summary>
    /// Enumeration for audio clip types.
    /// </summary>
    public enum AudioClipType
    {
        SpinStart,
        SpinStop,
        WinJingle,
        LoseSound,
        ButtonClick,
        JackpotWin,
        BackgroundMusic,
        AmbientLoop
    }

    /// <summary>
    /// Enumeration for particle effect types.
    /// </summary>
    public enum ParticleEffectType
    {
        WinExplosion,
        JackpotExplosion,
        CoinRain,
        StarBurst,
        CelebrationConfetti
    }
}
