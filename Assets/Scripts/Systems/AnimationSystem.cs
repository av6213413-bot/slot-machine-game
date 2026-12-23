using UnityEngine;
using SlotMachine.Utilities;
using System.Collections;

namespace SlotMachine.Systems
{
    /// <summary>
    /// Manages all animations in the slot machine game.
    /// Handles reel spinning, stopping, and win animations.
    /// Uses coroutines for smooth, frame-independent animations.
    /// </summary>
    public class AnimationSystem : MonoBehaviour
    {
        /// <summary>
        /// Animates a reel spinning with smooth easing.
        /// </summary>
        /// <param name="reelTransform">The reel's transform to animate</param>
        /// <param name="startPosition">Starting position</param>
        /// <param name="endPosition">Ending position</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateReelSpin(Transform reelTransform, Vector3 startPosition, Vector3 endPosition, float duration)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;

                // Use ease-out cubic for natural deceleration
                float easeT = EaseOutCubic(t);
                reelTransform.position = Vector3.Lerp(startPosition, endPosition, easeT);

                yield return null;
            }

            // Ensure final position is exactly correct
            reelTransform.position = endPosition;
        }

        /// <summary>
        /// Animates reel stopping with spring-like effect.
        /// </summary>
        /// <param name="reelTransform">The reel's transform to animate</param>
        /// <param name="finalPosition">Final resting position</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateReelStop(Transform reelTransform, Vector3 finalPosition, float duration)
        {
            Vector3 startPosition = reelTransform.position;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;

                // Use ease-out elastic for springy stop effect
                float easeT = EaseOutElastic(t);
                reelTransform.position = Vector3.Lerp(startPosition, finalPosition, easeT);

                yield return null;
            }

            reelTransform.position = finalPosition;
        }

        /// <summary>
        /// Animates win celebration with scale and rotation.
        /// </summary>
        /// <param name="symbolTransform">The symbol's transform to animate</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateWinCelebration(Transform symbolTransform, float duration)
        {
            Vector3 originalScale = symbolTransform.localScale;
            Quaternion originalRotation = symbolTransform.localRotation;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;

                // Pulse effect
                float scaleMultiplier = 1f + Mathf.Sin(t * Mathf.PI * 2f) * 0.1f;
                symbolTransform.localScale = originalScale * scaleMultiplier;

                // Rotation effect
                float rotationAmount = Mathf.Sin(t * Mathf.PI) * 15f;
                symbolTransform.localRotation = originalRotation * Quaternion.Euler(0, 0, rotationAmount);

                yield return null;
            }

            // Reset to original state
            symbolTransform.localScale = originalScale;
            symbolTransform.localRotation = originalRotation;
        }

        /// <summary>
        /// Animates UI panel fade in.
        /// </summary>
        /// <param name="canvasGroup">The CanvasGroup to fade</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator FadeIn(CanvasGroup canvasGroup, float duration)
        {
            float elapsedTime = 0f;
            canvasGroup.alpha = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                canvasGroup.alpha = EaseInCubic(t);
                yield return null;
            }

            canvasGroup.alpha = 1f;
        }

        /// <summary>
        /// Animates UI panel fade out.
        /// </summary>
        /// <param name="canvasGroup">The CanvasGroup to fade</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator FadeOut(CanvasGroup canvasGroup, float duration)
        {
            float elapsedTime = 0f;
            canvasGroup.alpha = 1f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                canvasGroup.alpha = 1f - EaseInCubic(t);
                yield return null;
            }

            canvasGroup.alpha = 0f;
        }

        /// <summary>
        /// Animates text value change with number update.
        /// </summary>
        /// <param name="startValue">Starting numeric value</param>
        /// <param name="endValue">Ending numeric value</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <param name="onUpdate">Callback for each frame with current value</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateTextValue(float startValue, float endValue, float duration, System.Action<float> onUpdate)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                float easeT = EaseOutCubic(t);
                float currentValue = Mathf.Lerp(startValue, endValue, easeT);
                onUpdate?.Invoke(currentValue);
                yield return null;
            }

            onUpdate?.Invoke(endValue);
        }

        /// <summary>
        /// Animates scale change.
        /// </summary>
        /// <param name="transform">Transform to scale</param>
        /// <param name="startScale">Starting scale</param>
        /// <param name="endScale">Ending scale</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateScale(Transform transform, Vector3 startScale, Vector3 endScale, float duration)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                float easeT = EaseOutCubic(t);
                transform.localScale = Vector3.Lerp(startScale, endScale, easeT);
                yield return null;
            }

            transform.localScale = endScale;
        }

        /// <summary>
        /// Animates color change.
        /// </summary>
        /// <param name="spriteRenderer">SpriteRenderer to change color</param>
        /// <param name="startColor">Starting color</param>
        /// <param name="endColor">Ending color</param>
        /// <param name="duration">Animation duration in seconds</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateColor(SpriteRenderer spriteRenderer, Color startColor, Color endColor, float duration)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / duration;
                float easeT = EaseInCubic(t);
                spriteRenderer.color = Color.Lerp(startColor, endColor, easeT);
                yield return null;
            }

            spriteRenderer.color = endColor;
        }

        /// <summary>
        /// Animates continuous rotation.
        /// </summary>
        /// <param name="transform">Transform to rotate</param>
        /// <param name="rotationSpeed">Rotation speed in degrees per second</param>
        /// <param name="duration">Animation duration in seconds (-1 for infinite)</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator AnimateRotation(Transform transform, float rotationSpeed, float duration = -1f)
        {
            float elapsedTime = 0f;

            while (duration < 0 || elapsedTime < duration)
            {
                transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        /// <summary>
        /// Bounce animation for button clicks.
        /// </summary>
        /// <param name="transform">Button transform</param>
        /// <param name="duration">Animation duration</param>
        /// <returns>Coroutine for the animation</returns>
        public static IEnumerator BounceAnimation(Transform transform, float duration = 0.1f)
        {
            Vector3 originalScale = transform.localScale;
            float bounceAmount = 0.9f;
            float elapsedTime = 0f;

            // Bounce down
            while (elapsedTime < duration * 0.5f)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / (duration * 0.5f);
                transform.localScale = Vector3.Lerp(originalScale, originalScale * bounceAmount, t);
                yield return null;
            }

            elapsedTime = 0f;

            // Bounce up
            while (elapsedTime < duration * 0.5f)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / (duration * 0.5f);
                transform.localScale = Vector3.Lerp(originalScale * bounceAmount, originalScale, t);
                yield return null;
            }

            transform.localScale = originalScale;
        }

        // ===== EASING FUNCTIONS =====

        private static float EaseInCubic(float t)
        {
            return t * t * t;
        }

        private static float EaseOutCubic(float t)
        {
            float f = t - 1f;
            return f * f * f + 1f;
        }

        private static float EaseInOutCubic(float t)
        {
            return t < 0.5f
                ? 4f * t * t * t
                : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
        }

        private static float EaseOutElastic(float t)
        {
            const float c4 = (2f * Mathf.PI) / 3f;
            return t == 0f
                ? 0f
                : t == 1f
                ? 1f
                : Mathf.Pow(2f, -10f * t) * Mathf.Sin((t * 10f - 0.75f) * c4) + 1f;
        }

        private static float EaseOutBounce(float t)
        {
            const float n1 = 7.5625f;
            const float d1 = 2.75f;

            if (t < 1f / d1)
            {
                return n1 * t * t;
            }
            else if (t < 2f / d1)
            {
                return n1 * (t -= 1.5f / d1) * t + 0.75f;
            }
            else if (t < 2.5f / d1)
            {
                return n1 * (t -= 2.25f / d1) * t + 0.9375f;
            }
            else
            {
                return n1 * (t -= 2.625f / d1) * t + 0.984375f;
            }
        }
    }
}
