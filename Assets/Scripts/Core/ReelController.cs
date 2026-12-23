using UnityEngine;
using SlotMachine.Systems;
using SlotMachine.Utilities;
using System.Collections;
using System.Collections.Generic;

namespace SlotMachine.Core
{
    /// <summary>
    /// Controls an individual reel in the slot machine.
    /// Handles symbol display, spinning animation, and position management.
    /// Each ReelController manages a column of symbols that can spin and stop.
    /// </summary>
    public class ReelController : MonoBehaviour
    {
        [SerializeField] private int reelIndex;
        [SerializeField] private Transform symbolContainer;
        [SerializeField] private Sprite[] symbolSprites = new Sprite[6];

        private List<GameObject> _symbols = new List<GameObject>();
        private RNGSystem _rngSystem;
        private ReelState _currentState = ReelState.Idle;
        private int _currentSymbolIndex = 0;
        private Coroutine _spinCoroutine;

        /// <summary>
        /// Initializes the reel with RNG system reference and creates initial symbols.
        /// </summary>
        /// <param name="rngSystem">Reference to the RNG system</param>
        public void Initialize(RNGSystem rngSystem)
        {
            _rngSystem = rngSystem;
            CreateSymbols();
            RandomizeInitialSymbols();
        }

        /// <summary>
        /// Creates the initial symbols for this reel.
        /// Symbols are pooled and arranged vertically.
        /// </summary>
        private void CreateSymbols()
        {
            // Create a column of symbols
            for (int i = 0; i < Constants.SYMBOL_COUNT_PER_REEL; i++)
            {
                GameObject symbolGO = CreateSymbolObject(0, i);
                _symbols.Add(symbolGO);
            }
        }

        /// <summary>
        /// Creates a single symbol GameObject at the specified position.
        /// </summary>
        private GameObject CreateSymbolObject(int symbolType, int positionIndex)
        {
            GameObject symbolGO = new GameObject($"Symbol_{symbolType}_Pos{positionIndex}");
            symbolGO.transform.SetParent(symbolContainer);
            symbolGO.transform.localPosition = new Vector3(0, positionIndex * Constants.SYMBOL_SIZE, 0);

            SpriteRenderer spriteRenderer = symbolGO.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = symbolSprites[symbolType];
            spriteRenderer.sortingOrder = -positionIndex;

            RectTransform rectTransform = symbolGO.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(Constants.SYMBOL_SIZE, Constants.SYMBOL_SIZE);

            return symbolGO;
        }

        /// <summary>
        /// Sets all symbols to random types initially.
        /// </summary>
        private void RandomizeInitialSymbols()
        {
            for (int i = 0; i < _symbols.Count; i++)
            {
                int randomSymbol = _rngSystem.GenerateRandomSymbol();
                UpdateSymbolVisual(_symbols[i], randomSymbol);
            }
        }

        /// <summary>
        /// Updates a symbol's visual appearance.
        /// </summary>
        private void UpdateSymbolVisual(GameObject symbolGO, int symbolType)
        {
            SpriteRenderer spriteRenderer = symbolGO.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && symbolType >= 0 && symbolType < symbolSprites.Length)
            {
                spriteRenderer.sprite = symbolSprites[symbolType];
            }
        }

        /// <summary>
        /// Starts the reel spinning with animated motion.
        /// </summary>
        public void StartSpinning()
        {
            if (_currentState == ReelState.Spinning)
                return;

            if (_spinCoroutine != null)
                StopCoroutine(_spinCoroutine);

            _spinCoroutine = StartCoroutine(SpinningCoroutine());
        }

        /// <summary>
        /// Coroutine that handles the spinning animation.
        /// </summary>
        private IEnumerator SpinningCoroutine()
        {
            _currentState = ReelState.Spinning;
            float elapsedTime = 0f;
            float spinDuration = Constants.REEL_SPIN_DURATION;

            while (elapsedTime < spinDuration)
            {
                elapsedTime += Time.deltaTime;
                float scrollDistance = (Constants.SPIN_SPEED * elapsedTime) % (Constants.SYMBOL_COUNT_PER_REEL * Constants.SYMBOL_SIZE);
                
                // Update symbol positions based on scroll
                UpdateSymbolPositions(scrollDistance);

                yield return null;
            }

            _currentState = ReelState.Idle;
        }

        /// <summary>
        /// Updates all symbol positions during spinning.
        /// </summary>
        private void UpdateSymbolPositions(float scrollOffset)
        {
            for (int i = 0; i < _symbols.Count; i++)
            {
                float yPosition = (i * Constants.SYMBOL_SIZE) - scrollOffset;
                _symbols[i].transform.localPosition = new Vector3(0, yPosition, 0);
            }
        }

        /// <summary>
        /// Stops the reel spinning and animates to final position.
        /// </summary>
        /// <param name="finalSymbolIndex">The symbol index to stop at</param>
        public void StopSpinning(int finalSymbolIndex)
        {
            if (_spinCoroutine != null)
            {
                StopCoroutine(_spinCoroutine);
            }

            _spinCoroutine = StartCoroutine(StopSpinningCoroutine(finalSymbolIndex));
        }

        /// <summary>
        /// Coroutine that handles the stopping animation.
        /// </summary>
        private IEnumerator StopSpinningCoroutine(int finalSymbolIndex)
        {
            _currentState = ReelState.Stopping;
            _currentSymbolIndex = finalSymbolIndex;

            // Calculate target position for the final symbol
            float targetPosition = -(finalSymbolIndex * Constants.SYMBOL_SIZE);

            // Animate to final position with ease-out effect
            float elapsedTime = 0f;
            float stopDuration = 0.3f;
            Vector3 startPosition = symbolContainer.localPosition;
            Vector3 targetPos = new Vector3(0, targetPosition, startPosition.z);

            while (elapsedTime < stopDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / stopDuration;
                
                // Use ease-out cubic for natural deceleration
                float easeT = EaseOutCubic(t);
                symbolContainer.localPosition = Vector3.Lerp(startPosition, targetPos, easeT);

                yield return null;
            }

            symbolContainer.localPosition = targetPos;
            _currentState = ReelState.Idle;
        }

        /// <summary>
        /// Gets the currently visible symbol at the center position.
        /// This is the symbol that counts for win checking.
        /// </summary>
        /// <returns>The symbol type index</returns>
        public int GetCurrentSymbol()
        {
            if (_symbols.Count > 0)
            {
                // The middle symbol is the one that counts
                int middleIndex = Constants.SYMBOL_COUNT_PER_REEL / 2;
                SpriteRenderer renderer = _symbols[middleIndex].GetComponent<SpriteRenderer>();
                
                // Find which symbol type this is by comparing sprites
                for (int i = 0; i < symbolSprites.Length; i++)
                {
                    if (renderer.sprite == symbolSprites[i])
                    {
                        return i;
                    }
                }
            }

            return 0; // Default to first symbol if not found
        }

        /// <summary>
        /// Sets up the final display of symbols on the reel.
        /// </summary>
        /// <param name="symbolIndex">The symbol type to display</param>
        public void SetFinalSymbol(int symbolIndex)
        {
            _currentSymbolIndex = symbolIndex;
            
            // Update the middle symbol (the one that counts)
            int middleIndex = Constants.SYMBOL_COUNT_PER_REEL / 2;
            if (middleIndex < _symbols.Count)
            {
                UpdateSymbolVisual(_symbols[middleIndex], symbolIndex);
            }

            // Update surrounding symbols for visual continuity
            if (middleIndex > 0)
            {
                UpdateSymbolVisual(_symbols[middleIndex - 1], _rngSystem.GenerateRandomSymbol());
            }
            if (middleIndex < _symbols.Count - 1)
            {
                UpdateSymbolVisual(_symbols[middleIndex + 1], _rngSystem.GenerateRandomSymbol());
            }
        }

        /// <summary>
        /// Gets the current state of the reel.
        /// </summary>
        public ReelState GetState()
        {
            return _currentState;
        }

        /// <summary>
        /// Checks if the reel is currently spinning.
        /// </summary>
        public bool IsSpinning()
        {
            return _currentState == ReelState.Spinning;
        }

        /// <summary>
        /// Checks if the reel is currently stopping.
        /// </summary>
        public bool IsStopping()
        {
            return _currentState == ReelState.Stopping;
        }

        /// <summary>
        /// Resets the reel to initial idle state.
        /// </summary>
        public void Reset()
        {
            if (_spinCoroutine != null)
            {
                StopCoroutine(_spinCoroutine);
            }

            _currentState = ReelState.Idle;
            RandomizeInitialSymbols();
            symbolContainer.localPosition = Vector3.zero;
        }

        // Easing function for smooth stop animation
        private float EaseOutCubic(float t)
        {
            float f = t - 1f;
            return f * f * f + 1f;
        }

        public int GetReelIndex()
        {
            return reelIndex;
        }
    }
}
