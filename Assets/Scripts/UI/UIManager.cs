using UnityEngine;
using UnityEngine.UI;
using SlotMachine.Core;
using SlotMachine.Utilities;
using System.Collections;

namespace SlotMachine.UI
{
    /// <summary>
    /// Manages all UI elements and their interactions.
    /// Updates displays based on game state and events.
    /// Handles player input through UI buttons.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text winText;
        [SerializeField] private Text spinButtonText;
        [SerializeField] private Text jackpotText;
        [SerializeField] private Text statisticsText;

        [SerializeField] private Button spinButton;
        [SerializeField] private Button increaseBetButton;
        [SerializeField] private Button decreaseBetButton;
        [SerializeField] private Button maxBetButton;
        [SerializeField] private Button minBetButton;
        [SerializeField] private Button resetButton;

        [SerializeField] private CanvasGroup resultPanel;
        [SerializeField] private Text resultText;
        [SerializeField] private Image resultIcon;

        private GameManager _gameManager;
        private bool _isTransitioning = false;

        private void Start()
        {
            _gameManager = GameManager.Instance;
            InitializeUI();
            SubscribeToEvents();
        }

        /// <summary>
        /// Initializes all UI elements and button callbacks.
        /// </summary>
        private void InitializeUI()
        {
            // Button callbacks
            spinButton.onClick.AddListener(OnSpinButtonClicked);
            increaseBetButton.onClick.AddListener(OnIncreaseBetClicked);
            decreaseBetButton.onClick.AddListener(OnDecreaseBetClicked);
            maxBetButton.onClick.AddListener(OnMaxBetClicked);
            minBetButton.onClick.AddListener(OnMinBetClicked);
            resetButton.onClick.AddListener(OnResetButtonClicked);

            // Hide result panel initially
            if (resultPanel != null)
            {
                resultPanel.alpha = 0;
            }

            UpdateAllUI();
        }

        /// <summary>
        /// Subscribes to game events for UI updates.
        /// </summary>
        private void SubscribeToEvents()
        {
            _gameManager.OnGameStateChanged += OnGameStateChanged;
            _gameManager.OnPayoutOccurred += OnPayoutOccurred;
            _gameManager.OnWinDetected += OnWinDetected;
        }

        /// <summary>
        /// Updates all UI elements with current game state.
        /// </summary>
        private void UpdateAllUI()
        {
            UpdateBalanceDisplay();
            UpdateBetDisplay();
            UpdateStatisticsDisplay();
            UpdateButtonStates();
        }

        /// <summary>
        /// Updates the balance display.
        /// </summary>
        private void UpdateBalanceDisplay()
        {
            if (balanceText != null)
            {
                float balance = _gameManager.GetBalance();
                balanceText.text = $"Balance: {CurrencyFormatter.FormatCurrencyWithSymbol(balance)}";
                
                // Change color based on balance status
                if (balance < _gameManager.GetCurrentBet())
                {
                    balanceText.color = new Color(1f, 0.3f, 0.3f); // Red warning
                }
                else if (balance > Constants.STARTING_BALANCE * 2)
                {
                    balanceText.color = new Color(0.3f, 1f, 0.3f); // Green success
                }
                else
                {
                    balanceText.color = Color.white; // Normal
                }
            }
        }

        /// <summary>
        /// Updates the bet display.
        /// </summary>
        private void UpdateBetDisplay()
        {
            if (betText != null)
            {
                float bet = _gameManager.GetCurrentBet();
                betText.text = $"Bet: {CurrencyFormatter.FormatCurrencyWithSymbol(bet)}";
            }
        }

        /// <summary>
        /// Updates statistics display.
        /// </summary>
        private void UpdateStatisticsDisplay()
        {
            if (statisticsText != null)
            {
                int spins = _gameManager.GetTotalSpins();
                int wins = _gameManager.GetTotalWins();
                float winRate = _gameManager.GetWinRate();

                statisticsText.text = $"Spins: {spins} | Wins: {wins} | Win Rate: {CurrencyFormatter.FormatPercentage(winRate * 100f)}";
            }

            if (jackpotText != null)
            {
                float jackpot = _gameManager.GetJackpot();
                jackpotText.text = $"Jackpot: {CurrencyFormatter.FormatCurrencyWithSymbol(jackpot)}";
            }
        }

        /// <summary>
        /// Updates button enabled/disabled states based on game state.
        /// </summary>
        private void UpdateButtonStates()
        {
            bool canSpin = _gameManager.IsGameActive() && _gameManager.GetGameState() == GameState.Idle;
            spinButton.interactable = canSpin;

            bool canChangeBet = canSpin;
            increaseBetButton.interactable = canChangeBet;
            decreaseBetButton.interactable = canChangeBet;
            maxBetButton.interactable = canChangeBet;
            minBetButton.interactable = canChangeBet;

            // Update spin button text
            if (spinButtonText != null)
            {
                if (_gameManager.GetBalance() < _gameManager.GetCurrentBet())
                {
                    spinButtonText.text = "GAME OVER";
                    spinButton.colors = GetButtonColors(Color.red);
                }
                else
                {
                    spinButtonText.text = "SPIN";
                    spinButton.colors = GetButtonColors(Color.green);
                }
            }
        }

        /// <summary>
        /// Gets button colors for different states.
        /// </summary>
        private ColorBlock GetButtonColors(Color normalColor)
        {
            ColorBlock colors = spinButton.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = normalColor * 1.2f;
            return colors;
        }

        /// <summary>
        /// Called when spin button is clicked.
        /// </summary>
        private void OnSpinButtonClicked()
        {
            if (_gameManager.TrySpin())
            {
                UpdateAllUI();
            }
        }

        /// <summary>
        /// Called when increase bet button is clicked.
        /// </summary>
        private void OnIncreaseBetClicked()
        {
            _gameManager.IncreaseBet();
            UpdateBetDisplay();
            UpdateButtonStates();
        }

        /// <summary>
        /// Called when decrease bet button is clicked.
        /// </summary>
        private void OnDecreaseBetClicked()
        {
            _gameManager.DecreaseBet();
            UpdateBetDisplay();
            UpdateButtonStates();
        }

        /// <summary>
        /// Called when max bet button is clicked.
        /// </summary>
        private void OnMaxBetClicked()
        {
            _gameManager.SetMaxBet();
            UpdateBetDisplay();
            UpdateButtonStates();
        }

        /// <summary>
        /// Called when min bet button is clicked.
        /// </summary>
        private void OnMinBetClicked()
        {
            _gameManager.SetMinBet();
            UpdateBetDisplay();
            UpdateButtonStates();
        }

        /// <summary>
        /// Called when reset button is clicked.
        /// </summary>
        private void OnResetButtonClicked()
        {
            if (Constants.DEBUG_ENABLED)
                Debug.Log("Resetting game...");

            _gameManager.ResetGame();
            UpdateAllUI();
        }

        /// <summary>
        /// Handles game state changes.
        /// </summary>
        private void OnGameStateChanged(GameState newState)
        {
            UpdateButtonStates();

            switch (newState)
            {
                case GameState.Spinning:
                    HideResultPanel();
                    break;
                case GameState.Idle:
                    // Result panel will show if there was a win
                    break;
                case GameState.GameOver:
                    ShowGameOverMessage();
                    break;
            }
        }

        /// <summary>
        /// Handles payout display.
        /// </summary>
        private void OnPayoutOccurred(float payoutAmount)
        {
            StartCoroutine(AnimatePayoutText(payoutAmount));
        }

        /// <summary>
        /// Handles win detection.
        /// </summary>
        private void OnWinDetected(WinResultType winType, float payoutAmount)
        {
            if (winType == WinResultType.Loss)
            {
                ShowResultPanel("No Match!", Color.gray, 2f);
            }
            else
            {
                string resultMessage = _gameManager.GetBalance() > Constants.STARTING_BALANCE 
                    ? $"WIN! +{CurrencyFormatter.FormatCurrencyWithSymbol(payoutAmount)}" 
                    : "Loss";
                
                Color resultColor = winType == WinResultType.JackpotWin ? Color.yellow : new Color(0.3f, 1f, 0.3f);
                
                ShowResultPanel(resultMessage, resultColor, 3f);
            }

            UpdateAllUI();
        }

        /// <summary>
        /// Shows the result panel with animation.
        /// </summary>
        private void ShowResultPanel(string message, Color color, float displayDuration)
        {
            if (resultPanel == null || resultText == null)
                return;

            resultText.text = message;
            resultText.color = color;

            StartCoroutine(ShowResultPanelCoroutine(displayDuration));
        }

        /// <summary>
        /// Coroutine to show and hide result panel.
        /// </summary>
        private IEnumerator ShowResultPanelCoroutine(float displayDuration)
        {
            if (_isTransitioning)
                yield break;

            _isTransitioning = true;

            // Fade in
            float elapsedTime = 0f;
            while (elapsedTime < Constants.UI_TRANSITION_DURATION)
            {
                elapsedTime += Time.deltaTime;
                resultPanel.alpha = elapsedTime / Constants.UI_TRANSITION_DURATION;
                yield return null;
            }
            resultPanel.alpha = 1f;

            // Display
            yield return new WaitForSeconds(displayDuration);

            // Fade out
            elapsedTime = 0f;
            while (elapsedTime < Constants.UI_TRANSITION_DURATION)
            {
                elapsedTime += Time.deltaTime;
                resultPanel.alpha = 1f - (elapsedTime / Constants.UI_TRANSITION_DURATION);
                yield return null;
            }
            resultPanel.alpha = 0f;

            _isTransitioning = false;
        }

        /// <summary>
        /// Hides the result panel.
        /// </summary>
        private void HideResultPanel()
        {
            if (resultPanel != null)
            {
                resultPanel.alpha = 0;
            }
        }

        /// <summary>
        /// Shows game over message.
        /// </summary>
        private void ShowGameOverMessage()
        {
            ShowResultPanel("GAME OVER\nNo Balance", Color.red, 5f);
        }

        /// <summary>
        /// Animates the payout text.
        /// </summary>
        private IEnumerator AnimatePayoutText(float payoutAmount)
        {
            if (winText != null)
            {
                winText.text = $"+{CurrencyFormatter.FormatCurrencyWithSymbol(payoutAmount)}";
                winText.color = new Color(0.3f, 1f, 0.3f);
                winText.transform.localScale = Vector3.one;

                float elapsedTime = 0f;
                while (elapsedTime < Constants.TEXT_TRANSITION_DURATION)
                {
                    elapsedTime += Time.deltaTime;
                    float t = elapsedTime / Constants.TEXT_TRANSITION_DURATION;
                    winText.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 0.5f, t);
                    winText.color = Color.Lerp(winText.color, Color.clear, t);
                    yield return null;
                }

                winText.text = "";
            }
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
            {
                _gameManager.OnGameStateChanged -= OnGameStateChanged;
                _gameManager.OnPayoutOccurred -= OnPayoutOccurred;
                _gameManager.OnWinDetected -= OnWinDetected;
            }
        }
    }
}
