using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// Small coroutine tweens for UI feedback. They use scaled time, so pausing freezes them,
    /// except where a method says otherwise.
    public static class UiTween
    {
        /// Real-time move, for overlays (such as the achievement toast) that must animate while paused.
        public static IEnumerator MoveUnscaled(RectTransform target, Vector2 from, Vector2 to, float duration)
        {
            for (var t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                target.anchoredPosition = Vector2.LerpUnclamped(from, to, EaseOutQuad(t / duration));
                yield return null;
            }
            target.anchoredPosition = to;
        }

        public static IEnumerator Scale(Transform target, float from, float to, float duration)
        {
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                target.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, EaseOutBack(t / duration));
                yield return null;
            }
            target.localScale = Vector3.one * to;
        }

        public static IEnumerator Move(RectTransform target, Vector2 from, Vector2 to, float duration)
        {
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                target.anchoredPosition = Vector2.LerpUnclamped(from, to, EaseOutQuad(t / duration));
                yield return null;
            }
            target.anchoredPosition = to;
        }

        public static IEnumerator MoveAndScale(RectTransform target, Vector2 toPosition, float toScale, float duration)
        {
            var fromPosition = target.anchoredPosition;
            var fromScale = target.localScale.x;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                var k = EaseOutQuad(t / duration);
                target.anchoredPosition = Vector2.LerpUnclamped(fromPosition, toPosition, k);
                target.localScale = Vector3.one * Mathf.LerpUnclamped(fromScale, toScale, k);
                yield return null;
            }
            target.anchoredPosition = toPosition;
            target.localScale = Vector3.one * toScale;
        }

        public static IEnumerator Shake(RectTransform target, float strength, float duration)
        {
            var origin = target.anchoredPosition;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                var falloff = 1f - t / duration;
                target.anchoredPosition = origin + new Vector2(Mathf.Sin(t * 60f) * strength * falloff, 0f);
                yield return null;
            }
            target.anchoredPosition = origin;
        }

        /// Loops until the coroutine is stopped.
        public static IEnumerator PulseAlpha(Graphic target, float min, float max, float period)
        {
            var color = target.color;
            for (var t = 0f; ; t += Time.deltaTime)
            {
                color.a = Mathf.Lerp(min, max, 0.5f + 0.5f * Mathf.Sin(t / period * Mathf.PI * 2f));
                target.color = color;
                yield return null;
            }
        }

        static float EaseOutQuad(float x) => 1f - (1f - x) * (1f - x);

        static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}
