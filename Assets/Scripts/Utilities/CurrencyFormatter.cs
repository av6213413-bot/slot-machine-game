using UnityEngine;

namespace SlotMachine.Utilities
{
    /// <summary>
    /// Utility class for formatting currency values.
    /// Provides consistent formatting across all UI elements.
    /// </summary>
    public static class CurrencyFormatter
    {
        /// <summary>
        /// Formats a float value as currency with appropriate precision.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <returns>Formatted currency string</returns>
        public static string FormatCurrency(float amount)
        {
            // Ensure non-negative
            amount = Mathf.Max(0, amount);

            if (amount >= 1000000f)
            {
                return (amount / 1000000f).ToString("F2") + "M";
            }
            else if (amount >= 1000f)
            {
                return (amount / 1000f).ToString("F2") + "K";
            }
            else
            {
                return amount.ToString("F0");
            }
        }

        /// <summary>
        /// Formats a float value with currency symbol.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <param name="symbol">Currency symbol (default: $)</param>
        /// <returns>Formatted currency string with symbol</returns>
        public static string FormatCurrencyWithSymbol(float amount, string symbol = "$")
        {
            return symbol + FormatCurrency(amount);
        }

        /// <summary>
        /// Formats a float value as currency for detailed display.
        /// Shows full decimal places.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <returns>Detailed formatted currency string</returns>
        public static string FormatCurrencyDetailed(float amount)
        {
            amount = Mathf.Max(0, amount);
            return amount.ToString("F2");
        }

        /// <summary>
        /// Formats a float value as currency for payout display.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <returns>Formatted payout string</returns>
        public static string FormatPayoutAmount(float amount)
        {
            return "+" + FormatCurrencyWithSymbol(amount);
        }

        /// <summary>
        /// Formats a float value as currency for loss display.
        /// </summary>
        /// <param name="amount">The amount to format</param>
        /// <returns>Formatted loss string</returns>
        public static string FormatLossAmount(float amount)
        {
            return "-" + FormatCurrencyWithSymbol(Mathf.Abs(amount));
        }

        /// <summary>
        /// Formats bet multiplier as text.
        /// </summary>
        /// <param name="multiplier">The multiplier value</param>
        /// <returns>Formatted multiplier string</returns>
        public static string FormatMultiplier(float multiplier)
        {
            return multiplier.ToString("F1") + "x";
        }

        /// <summary>
        /// Formats win percentage.
        /// </summary>
        /// <param name="percentage">The percentage value (0-100)</param>
        /// <returns>Formatted percentage string</returns>
        public static string FormatPercentage(float percentage)
        {
            return percentage.ToString("F1") + "%";
        }
    }
}
