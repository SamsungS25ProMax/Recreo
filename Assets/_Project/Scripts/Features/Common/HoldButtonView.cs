using System;
using PrimeTween;
using Recreo.Cursors;
using Recreo.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// A button that acts only when it is pressed and held (D90, 6 Dec 2026: the tutorial's Skip, after beta testers
    /// pressed the old Skip without thinking, F7). While the mouse button or finger stays down on it, a ring fills
    /// (an Image set to Filled, Radial 360, like a full bin's hold ring, D64); let go or slide off early and the ring
    /// drains back. When it is full, Held is raised once. Passive: the controller listens to Held and decides what
    /// happens. Uses unscaled time, so it works while the game is slowed or paused. Made in the Editor by Recreo →
    /// Tools → Tutorial → Rebuild Skip (open scene).
    public class HoldButtonView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, ICursorHint
    {
        [Tooltip("The ring that fills while held (Image Type Filled, Radial 360).")]
        [SerializeField] Image fill;
        [Tooltip("Fades the button in when it appears. Optional.")]
        [SerializeField] CanvasGroup group;
        [Tooltip("Seconds of holding before it acts (the controller may set it from its config).")]
        [SerializeField, Range(0.3f, 3f)] float holdSeconds = 1f;
        [Tooltip("Seconds a full ring takes to drain after letting go early.")]
        [SerializeField, Range(0f, 1f)] float drainSeconds = 0.3f;
        [Tooltip("Seconds the button takes to fade in when it appears (instant with Reduce animations).")]
        [SerializeField, Range(0f, 2f)] float fadeInSeconds = 0.4f;

        public event Action Held;

        HoldProgress progress;
        bool pressed;
        Tween fade;

        HoldProgress Progress => progress ??= new HoldProgress(holdSeconds, drainSeconds);

        public float HoldSeconds => Progress.HoldSeconds;

        public void SetHoldSeconds(float seconds) => Progress.SetHoldSeconds(seconds);

        /// Shows or hides the button; it fades in when it appears.
        public void SetVisible(bool on)
        {
            if (on == gameObject.activeSelf) return;
            gameObject.SetActive(on);
            if (!on || group == null) return;
            if (fade.isAlive) fade.Stop();
            if (UiTween.Reduced || fadeInSeconds <= 0f)
            {
                group.alpha = 1f;
                return;
            }
            group.alpha = 0f;
            fade = Tween.Alpha(group, 1f, fadeInSeconds, useUnscaledTime: true);
        }

        public void OnPointerDown(PointerEventData eventData) => pressed = true;
        public void OnPointerUp(PointerEventData eventData) => pressed = false;
        public void OnPointerExit(PointerEventData eventData) => pressed = false;

        // Over it: the hand (a button); while held: the usual pressed cursor.
        public CursorKind? HoverCursor => CursorKind.Hover;
        public CursorKind? HeldCursor => null;

        void Update()
        {
            var done = Progress.Tick(Time.unscaledDeltaTime, pressed);
            if (fill != null) fill.fillAmount = Progress.Value;
            if (!done) return;
            pressed = false;
            Held?.Invoke();
        }

        void OnDisable()
        {
            pressed = false;
            Progress.Reset();
            if (fill != null) fill.fillAmount = 0f;
            if (fade.isAlive) fade.Stop();
            if (group != null) group.alpha = 1f;
        }
    }
}
