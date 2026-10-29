using System;
using System.Collections;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// Small coroutine tweens for UI feedback. Every tween goes through Run, which moves a progress value from 0 to 1
    /// over a duration and shapes it with an easing curve (Recreo.Core.Ease). Tweens use scaled (game) time, so
    /// pausing freezes them, unless they take unscaled: true or say otherwise. Gameplay animations use game time;
    /// menus, pop-up panels and overlays use unscaled (real) time so they still move while the game is paused.
    /// With Reduce animations on (D37), every tween jumps straight to its end and the pulses stay still.
    public static class UiTween
    {
        /// The player's Reduce animations setting. UiTween is the one display helper that reads it from Services
        /// (like LocalizedText reads the language), so views don't each need it passed in.
        public static bool Reduced => MotionPreference.Reduced;

        /// The general tween: calls apply with the eased progress (0 → 1) every frame for duration seconds, and
        /// always finishes with apply(1). A duration of 0 or less, or Reduce animations, jumps straight to the end.
        public static IEnumerator Run(float duration, bool unscaled, Func<float, float> ease, Action<float> apply)
        {
            if (duration <= 0f || Reduced)
            {
                apply(1f);
                yield break;
            }

            ease ??= Ease.Linear;
            for (var t = 0f; t < duration; t += unscaled ? Time.unscaledDeltaTime : Time.deltaTime)
            {
                apply(ease(t / duration));
                yield return null;
            }
            apply(1f);
        }

        /// Fades a whole UI branch from its current alpha to the given one.
        public static IEnumerator Fade(CanvasGroup group, float to, float duration, bool unscaled,
            Func<float, float> ease = null)
        {
            var from = group.alpha;
            return Run(duration, unscaled, ease ?? Ease.OutCubic, k => group.alpha = Mathf.LerpUnclamped(from, to, k));
        }

        /// Scales from the current size to the given one.
        public static IEnumerator ScaleTo(Transform target, float to, float duration, bool unscaled,
            Func<float, float> ease = null)
        {
            var from = target.localScale.x;
            return Run(duration, unscaled, ease ?? Ease.OutCubic,
                k => target.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, k));
        }

        /// Counts a number up (or down) in a label, e.g. "Skor: 40" → "Skor: 50". format has one {0}.
        public static IEnumerator CountUp(TMP_Text label, string format, int from, int to, float duration,
            bool unscaled) =>
            Run(duration, unscaled, Ease.OutCubic,
                k => label.text = string.Format(format, Mathf.RoundToInt(Mathf.Lerp(from, to, k))));

        /// Real-time move, for overlays (such as the achievement toast) that must animate while paused.
        public static IEnumerator MoveUnscaled(RectTransform target, Vector2 from, Vector2 to, float duration) =>
            Run(duration, true, Ease.OutQuad, k => target.anchoredPosition = Vector2.LerpUnclamped(from, to, k));

        /// Scales with a little overshoot ("pop").
        public static IEnumerator Scale(Transform target, float from, float to, float duration) =>
            Run(duration, false, Ease.OutBack, k => target.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, k));

        public static IEnumerator Move(RectTransform target, Vector2 from, Vector2 to, float duration) =>
            Run(duration, false, Ease.OutQuad, k => target.anchoredPosition = Vector2.LerpUnclamped(from, to, k));

        public static IEnumerator MoveAndScale(RectTransform target, Vector2 toPosition, float toScale, float duration)
        {
            var fromPosition = target.anchoredPosition;
            var fromScale = target.localScale.x;
            return Run(duration, false, Ease.OutQuad, k =>
            {
                target.anchoredPosition = Vector2.LerpUnclamped(fromPosition, toPosition, k);
                target.localScale = Vector3.one * Mathf.LerpUnclamped(fromScale, toScale, k);
            });
        }

        /// Side-to-side shake that dies down, ending where it started.
        public static IEnumerator Shake(RectTransform target, float strength, float duration)
        {
            var origin = target.anchoredPosition;
            return Run(duration, false, Ease.Linear, k =>
            {
                var t = k * duration;
                target.anchoredPosition = k >= 1f
                    ? origin
                    : origin + new Vector2(Mathf.Sin(t * 60f) * strength * (1f - k), 0f);
            });
        }

        /// Loops until the coroutine is stopped. With Reduce animations on it holds the brightest value instead.
        public static IEnumerator PulseAlpha(Graphic target, float min, float max, float period)
        {
            var color = target.color;
            if (Reduced)
            {
                color.a = max;
                target.color = color;
                yield break;
            }

            for (var t = 0f; ; t += Time.deltaTime)
            {
                color.a = Mathf.Lerp(min, max, 0.5f + 0.5f * Mathf.Sin(t / period * Mathf.PI * 2f));
                target.color = color;
                yield return null;
            }
        }
    }
}
