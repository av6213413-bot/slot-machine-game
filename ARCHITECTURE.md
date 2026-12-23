# Slot Machine Game - Architecture Documentation

## 🏗️ System Architecture Overview

This document outlines the technical architecture of the professional slot machine game, explaining the design patterns, systems, and interactions.

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    GameManager (Singleton)              │
│                  - Central coordinator                  │
│                  - Provides game access                 │
└──────────────┬──────────────────────────────────────────┘
               │
        ┌──────┴─────────┬──────────────┬────────────────┐
        │                │              │                │
   ┌────v────┐      ┌───v────┐   ┌────v─────┐     ┌──v──────┐
   │SlotMachine  │  │  RNG    │   │  Payout  │     │ Audio   │
   │ Core Logic  │  │ System  │   │ System   │     │Manager  │
   └────┬────┘  └────────┘   └────────────┘     └─────────┘
        │
   ┌────┴────────────┬──────────────┬──────────────┐
   │                 │              │              │
   v                 v              v              v
┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐
│  Reel 1  │  │  Reel 2  │  │  Reel 3  │  │Animation │
│Controller│  │Controller│  │Controller│  │ System   │
└──────────┘  └──────────┘  └──────────┘  └──────────┘
```

## 📦 Core Systems

### 1. **GameManager** (Singleton Pattern)
- **Purpose**: Central coordinator for all game systems
- **Responsibilities**:
  - Provides single access point to game functionality
  - Delegates to appropriate systems
  - Maintains singleton instance
- **Key Methods**:
  - `TrySpin()` - Attempts a spin
  - `SetBet()` - Sets current bet
  - `ResetGame()` - Resets game state

### 2. **SlotMachine** (Core Game Logic)
- **Purpose**: Orchestrates the slot machine logic
- **Responsibilities**:
  - Manages game state transitions
  - Coordinates reel spinning and stopping
  - Handles bet management
  - Triggers win evaluation
  - Manages player balance
- **Key Methods**:
  - `TrySpinReels()` - Main spin entry point
  - `CheckWin()` - Evaluates winning combinations
  - `CalculatePayout()` - Computes payouts

### 3. **RNGSystem** (Fair Random Number Generation)
- **Purpose**: Provides fair and unpredictable randomness
- **Responsibilities**:
  - Generates random symbols with weighted probability
  - Maintains seed for consistency
  - Supports dynamic difficulty adjustment
  - Calculates Return-to-Player (RTP)
- **Probability Distribution**:
  - Cherry: 1.0x weight (Common)
  - Lemon: 1.0x weight (Common)
  - Orange: 0.8x weight (Uncommon)
  - Bell: 0.6x weight (Rare)
  - Seven: 0.4x weight (Very Rare)
  - Wild: 0.2x weight (Extremely Rare)

### 4. **PayoutSystem** (Win Detection & Calculation)
- **Purpose**: Determines wins and calculates payouts
- **Responsibilities**:
  - Checks for winning combinations
  - Calculates payout amounts based on symbols
  - Manages progressive jackpot
  - Tracks win statistics
  - Applies bonus multipliers
- **Win Detection Logic**:
  - All 3 symbols match → Regular Win
  - Rare symbols (Bell/Seven) match → Rare Win (+50% bonus)
  - Wild symbol present → Wild Win (+10% bonus)
  - Random trigger → Jackpot Win

### 5. **AnimationSystem** (Smooth Visual Feedback)
- **Purpose**: Provides reusable animation methods
- **Responsibilities**:
  - Reel spinning and stopping animations
  - UI panel transitions
  - Win celebration effects
  - Text value animations
- **Easing Functions**:
  - EaseOutCubic - Natural deceleration
  - EaseOutElastic - Springy effect
  - EaseInOutCubic - Smooth in and out

### 6. **AudioManager** (Sound Effects & Music)
- **Purpose**: Manages all audio playback
- **Responsibilities**:
  - Plays sound effects and music
  - Manages audio source pool
  - Handles volume controls
  - Supports muting/unmuting
- **Audio Pool**: 10 concurrent audio sources for SFX

### 7. **ReelController** (Individual Reel Management)
- **Purpose**: Controls a single reel's behavior
- **Responsibilities**:
  - Manages symbol display
  - Handles spinning animation
  - Performs stop animation
  - Tracks reel state
  - Displays final symbol

## 🔄 Game Flow Sequence

### Typical Spin Sequence

```
1. User clicks SPIN button
   └─> GameManager.TrySpin()
       └─> SlotMachine.TrySpinReels()

2. Validation checks:
   └─> Game state must be IDLE
   └─> Balance must be >= bet amount

3. Bet deduction:
   └─> Balance -= bet
   └─> Jackpot += bet * accumulation rate

4. Set game state to SPINNING
   └─> All UI buttons disabled

5. Start reel spinning:
   └─> ReelController.StartSpinning() for each reel
   └─> Reels scroll symbols at high speed
   └─> Duration: 0.8 seconds

6. Generate random final symbols:
   └─> RNGSystem.GenerateRandomSymbol() × 3
   └─> Symbols selected with weighted probability

7. Stop reels sequentially:
   └─> Reel 1 animates to final symbol
   └─> Wait 0.2 seconds
   └─> Reel 2 animates to final symbol
   └─> Wait 0.2 seconds
   └─> Reel 3 animates to final symbol
   └─> Total animation: 0.9 seconds

8. Evaluate results:
   └─> PayoutSystem.CheckWin()
   └─> Calculate payout if win

9. Update UI and play audio:
   └─> Display result
   └─> Play win/loss sound
   └─> Update statistics

10. Return to IDLE state
    └─> Enable UI buttons for next spin
```

## 🎲 Payout Calculation Formula

```
Base Payout = Bet Amount × Symbol Multiplier

Symbol Multipliers:
- Cherry (Common):    2x
- Lemon (Common):     3x
- Orange (Uncommon):  4x
- Bell (Rare):        5x
- Seven (Very Rare):  10x
- Wild (Extreme):     2x

Bonus Multipliers Applied:
- Rare Symbol Bonus (Bell/Seven):  +50% (1.5x)
- Wild Symbol Bonus:                +10% (1.1x)
- Jackpot Accumulation:             +accumulated amount

Final Payout = Base Payout × (Rare Bonus?) × (Wild Bonus?)
```

## 📊 State Machine

### Game States

```
IDLE ←──────────────────────────────────────────────┐
 │                                                   │
 ├─→ SPINNING (reel animation) ─→ STOPPING ─→ IDLE │
 │                                           │      │
 └────────────────────────────────────────────┘    │
                                                    │
GameOver (insufficient balance) ─────────────────→ IDLE
                                     (Reset)
```

### Reel States

```
IDLE ─→ SPINNING ─→ STOPPING ─→ IDLE
         (scroll)   (animate)    (final)
```

## 🔐 Key Design Patterns

### 1. **Singleton Pattern**
- **Used for**: GameManager, AudioManager
- **Benefit**: Global access, single instance
- **Implementation**: Awake() checks and enforces uniqueness

### 2. **Model-View-Controller (MVC)**
- **Model**: SlotMachine, PayoutSystem (game logic)
- **View**: UIManager, ReelController (visual display)
- **Controller**: GameManager (coordinates)
- **Benefit**: Separation of concerns, easy testing

### 3. **Event System**
- **Purpose**: Loose coupling between systems
- **Events**: OnGameStateChanged, OnSpinResults, OnPayoutOccurred, OnWinDetected
- **Benefit**: Systems don't need direct references

### 4. **Object Pool Pattern**
- **Used for**: Audio sources, symbols
- **Benefit**: Reduces memory allocations during gameplay

### 5. **Strategy Pattern**
- **Used for**: Easing functions in AnimationSystem
- **Benefit**: Different animation feel with same interface

## 🧮 Random Number Generation Details

### Weighted Probability System

Each spin generates random symbols using a cumulative distribution function:

```
1. Generate random float (0-1)
2. Create cumulative probabilities:
   Cherry:   0.0 → 0.333
   Lemon:    0.333 → 0.666
   Orange:   0.666 → 0.826
   Bell:     0.826 → 0.919
   Seven:    0.919 → 0.971
   Wild:     0.971 → 1.0

3. If random ≤ cumulative, select that symbol
4. Result: Fair, weighted distribution
```

### Fairness Guarantees
- Uses system time-based seeding
- Different seed each spin
- Equal chance per symbol per reel (before weighting)
- Configurable probability weights
- Dynamic difficulty system (optional)

## 💾 Data Persistence

### PlayerPrefs Storage
- **PlayerBalance**: Current player balance
- **TotalSpins**: Lifetime spin count
- **TotalWins**: Lifetime win count
- **JackpotAmount**: Current jackpot pool

### Automatic Saving
- Saves after each spin
- Saves on balance change
- Can be reset via ResetGame()

## ⚡ Performance Optimizations

1. **Object Pooling**: Reuses audio sources and symbols
2. **Coroutine-based Animation**: Non-blocking smooth animations
3. **Sprite Reuse**: Symbols use same sprites, different instances
4. **Event System**: Only interested parties get notifications
5. **Conditional Logging**: Debug logs only when DEBUG_ENABLED = true

## 🧪 Testability Features

The architecture is designed to be unit-testable:

```csharp
// Example: Testing payout calculation
PayoutSystem payoutSystem = new PayoutSystem();
float payout = payoutSystem.CalculatePayout(0, 0, 0, 100f);
// Cherry × 3: 100 * 2 = 200

// Example: Testing win detection
bool isWin = payoutSystem.CheckWin(5, 5, 5);
// Wild × 3: true
```

## 🔄 Extension Points

### Easy to Add Features

1. **New Symbol Type**: Add to Constants, PayoutSystem, sprite array
2. **New Reel Count**: Change Constants.REEL_COUNT
3. **New Audio**: Register with AudioManager.RegisterAudioClip()
4. **New Animation**: Add to AnimationSystem
5. **New Win Type**: Add to WinResultType enum
6. **Dynamic Difficulty**: Enable in Constants.DYNAMIC_DIFFICULTY_ENABLED

## 📈 Scalability Considerations

- **Multi-line Payouts**: PayoutSystem can be extended
- **Multiple Reels**: Reel array easily extensible
- **Progressive Features**: PayoutSystem jackpot system ready
- **Mobile Support**: Touch-based input can be added to UIManager
- **Network Multiplayer**: GameManager can delegate to network layer

---

**Architecture Version**: 1.0  
**Last Updated**: 2026-12-23  
**Status**: Production Ready
