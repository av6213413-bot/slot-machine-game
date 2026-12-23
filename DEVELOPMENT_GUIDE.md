# Slot Machine Game - Development Guide

## 🎯 Development Standards

This guide outlines the coding standards, conventions, and best practices used throughout this project.

### Code Quality Standards

#### 1. **Naming Conventions**

**Classes**: PascalCase, descriptive, single responsibility
```csharp
✅ GOOD:    public class ReelController
❌ WRONG:   public class RC
```

**Methods**: PascalCase, action verb, clear purpose
```csharp
✅ GOOD:    public void StartSpinning()
❌ WRONG:   public void spin()
```

**Variables**: camelCase, meaningful names, avoid abbreviations
```csharp
✅ GOOD:    private float playerBalance;
❌ WRONG:   private float pb;
```

**Constants**: UPPER_CASE_WITH_UNDERSCORES
```csharp
✅ GOOD:    public const float SPIN_DURATION = 0.8f;
❌ WRONG:   public const float spinDuration = 0.8f;
```

**Private Fields**: _camelCase with leading underscore
```csharp
✅ GOOD:    private RNGSystem _rngSystem;
❌ WRONG:   private RNGSystem rngSystem;
```

#### 2. **Code Organization**

```csharp
namespace SlotMachine.Core
{
    /// <summary>
    /// Brief description of class purpose.
    /// </summary>
    public class ClassName
    {
        // 1. Constants (at top)
        private const float DEFAULT_VALUE = 1f;

        // 2. SerializeFields (for Unity inspection)
        [SerializeField] private int reelIndex;
        [SerializeField] private Sprite[] symbolSprites;

        // 3. Private fields
        private RNGSystem _rngSystem;
        private ReelState _currentState;

        // 4. Properties
        public int ReelIndex => reelIndex;
        public ReelState CurrentState => _currentState;

        // 5. Lifecycle methods (Awake, Start, Update)
        private void Awake() { }
        private void Start() { }
        private void Update() { }

        // 6. Public methods (interface)
        public void Initialize(RNGSystem rngSystem) { }
        public void StartSpinning() { }

        // 7. Event handlers
        private void OnGameStateChanged(GameState newState) { }

        // 8. Private methods (implementation)
        private void UpdateSymbolVisual(GameObject symbolGO, int symbolType) { }
        private void CreateSymbols() { }

        // 9. Coroutines
        private IEnumerator SpinningCoroutine() { }

        // 10. Static utility methods (if any)
        private static float EaseOutCubic(float t) { }
    }
}
```

#### 3. **Comment Style**

**XML Documentation** (for public methods):
```csharp
/// <summary>
/// Checks if the player has won based on the three reel results.
/// </summary>
/// <param name="reel1Symbol">Symbol on first reel</param>
/// <param name="reel2Symbol">Symbol on second reel</param>
/// <param name="reel3Symbol">Symbol on third reel</param>
/// <returns>True if all symbols match or contain wild</returns>
public bool CheckWin(int reel1Symbol, int reel2Symbol, int reel3Symbol)
{
    // Implementation
}
```

**Inline Comments** (for complex logic):
```csharp
// Win probability (3 symbols matching out of 3 reels)
// This is roughly (average symbol count per symbol)^-2 for three matching
float winProbability = 0.35f;
```

**Section Comments** (for logical grouping):
```csharp
// ===== RNG CALCULATION =====
float randomValue = (float)_random.NextDouble();
float cumulativeProbability = 0f;

// ===== SYMBOL DISTRIBUTION =====
for (int i = 0; i < _symbolWeights.Length; i++)
{
    // Implementation
}
```

#### 4. **Error Handling**

Always validate input and handle edge cases:
```csharp
public void SetBet(float amount)
{
    if (amount < Constants.MINIMUM_BET || amount > Constants.MAXIMUM_BET)
    {
        Debug.LogWarning($"Bet amount {amount} outside valid range");
        amount = Mathf.Clamp(amount, Constants.MINIMUM_BET, Constants.MAXIMUM_BET);
    }
    _currentBet = amount;
}
```

#### 5. **Performance Considerations**

**Avoid GC Allocation in Loops**:
```csharp
// ❌ WRONG - Creates new Vector3 each iteration
for (int i = 0; i < _symbols.Count; i++)
{
    _symbols[i].transform.localPosition = new Vector3(0, i * size, 0);
}

// ✅ GOOD - Reuses Vector3
Vector3 position = Vector3.zero;
for (int i = 0; i < _symbols.Count; i++)
{
    position.y = i * size;
    _symbols[i].transform.localPosition = position;
}
```

**Use Object Pooling**:
```csharp
// Pool reusable objects to reduce allocations
private List<AudioSource> _sfxPool = new List<AudioSource>();

private AudioSource GetAvailableAudioSource()
{
    foreach (AudioSource source in _sfxPool)
    {
        if (!source.isPlaying)
        {
            return source;
        }
    }
    return _sfxPool.Count > 0 ? _sfxPool[0] : null;
}
```

#### 6. **Event System**

Use events for loose coupling:
```csharp
// Define events at system level
public event System.Action<GameState> OnGameStateChanged;
public event System.Action<float> OnPayoutOccurred;

// Subscribe in listeners
_gameManager.OnGameStateChanged += OnGameStateChanged;

// Publish when needed
OnGameStateChanged?.Invoke(newState);

// Unsubscribe in OnDestroy
_gameManager.OnGameStateChanged -= OnGameStateChanged;
```

## 🧪 Testing Guide

### Unit Testing Pattern

```csharp
// Example: Testing payout calculation
public class PayoutSystemTests
{
    [Test]
    public void CheckWin_AllSymbolsMatch_ReturnsTrue()
    {
        // Arrange
        PayoutSystem payoutSystem = new PayoutSystem();
        int symbol = 0;

        // Act
        bool result = payoutSystem.CheckWin(symbol, symbol, symbol);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void CalculatePayout_CherryTriple_Returns2xBet()
    {
        // Arrange
        PayoutSystem payoutSystem = new PayoutSystem();
        float bet = 100f;

        // Act
        float payout = payoutSystem.CalculatePayout(0, 0, 0, bet);

        // Assert
        Assert.AreEqual(200f, payout);
    }
}
```

### Manual Testing Checklist

- [ ] Spin button activates correctly
- [ ] Reels spin smoothly
- [ ] Final symbols display correctly
- [ ] Win detection works for all combinations
- [ ] Payouts calculate correctly
- [ ] Balance updates after each spin
- [ ] UI updates reflect game state
- [ ] Audio plays at correct times
- [ ] Game over occurs at zero balance
- [ ] Reset button clears all data

## 🔍 Debugging Tips

### Enable Debug Logging

Set in Constants.cs:
```csharp
public const bool DEBUG_ENABLED = true;
public const bool LOG_RNG_RESULTS = false;
public const bool LOG_PAYOUT_CALCULATIONS = false;
```

### Common Issues

**Problem**: Reels not stopping at correct symbol
- Check ReelController.SetFinalSymbol() is called
- Verify symbol positions are correct
- Check animation duration matches expected timing

**Problem**: Wins not detected correctly
- Enable LOG_PAYOUT_CALCULATIONS
- Check PayoutSystem.CheckWin() logic
- Verify symbol indices match between reels

**Problem**: Balance not persisting
- Check PlayerPrefs keys in Constants
- Verify SavePlayerData() is called
- Check no deletion of PlayerPrefs accidentally

## 🚀 Building for Different Platforms

### WebGL Build Steps

```
1. File > Build Settings
2. Select WebGL Platform
3. Player Settings > WebGL
4. Configure: Width: 1920, Height: 1080
5. Build and Run
```

### Desktop Build Steps

```
1. File > Build Settings
2. Select PC, Mac & Linux Standalone
3. Configure platform-specific settings
4. Build
```

## 📝 Git Workflow

### Commit Message Format

```
<type>: <subject>

<body>

<footer>
```

**Types**:
- `feat`: New feature
- `fix`: Bug fix
- `refactor`: Code refactoring
- `test`: Test additions/changes
- `docs`: Documentation
- `style`: Code style (formatting)
- `perf`: Performance improvement

**Examples**:
```
feat: Add wild symbol support
Systems: Implement fair RNG with weighted probability
fix: Correct payout calculation for rare symbols
docs: Add architecture documentation
```

### Branch Strategy

- `main` - Production ready code
- `develop` - Integration branch
- `feature/xyz` - Feature branches
- `bugfix/xyz` - Bug fix branches

### Pull Request Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] New feature
- [ ] Bug fix
- [ ] Performance improvement

## Testing
Describe how this was tested

## Checklist
- [ ] Code follows style guidelines
- [ ] Comments added for complex logic
- [ ] No new warnings generated
- [ ] Tests pass
```

## 📊 Code Metrics

### Maintainability Index

Target: 70+
- Use SonarQube or similar tools
- Avoid methods > 50 lines
- Target cyclomatic complexity < 10

### Code Coverage

Target: 80%+
- Write unit tests for critical paths
- Test edge cases
- Test error scenarios

## 🎓 Learning Resources

### Essential Concepts

1. **Game Loops**: Understanding Update() and coroutines
2. **State Machines**: Managing complex game states
3. **Event Systems**: Decoupling components
4. **Object Pooling**: Performance optimization
5. **RNG**: Fairness and predictability

### Recommended Reading

- "Game Programming Patterns" - Robert Nystrom
- "Clean Code" - Robert C. Martin
- Unity Documentation on:
  - Coroutines
  - Events and Delegates
  - Animation System
  - Audio System

## 🐛 Debugging Strategy

### Step 1: Understand the Problem
- Reproduce the issue consistently
- Note conditions when it occurs
- Check error messages in console

### Step 2: Isolate the System
- Disable other systems temporarily
- Test the problem in isolation
- Use Debug.Log to trace execution

### Step 3: Check Data
- Print variable values at key points
- Verify data types are correct
- Check ranges and boundaries

### Step 4: Fix and Test
- Make minimal change to fix
- Test the fix thoroughly
- Verify no new issues introduced

## 📚 Documentation Standards

### Method Documentation

Every public method should have:
- Summary of what it does
- Parameter descriptions
- Return value description
- Example usage (if complex)

### Complex Logic Documentation

Explain the "why", not just the "what":
```csharp
/// <summary>
/// Calculates expected return using cumulative distribution.
/// This ensures statistically fair probability across spins.
/// </summary>
private void NormalizeWeights()
{
    // ... implementation
}
```

---

**Last Updated**: 2026-12-23  
**Version**: 1.0
