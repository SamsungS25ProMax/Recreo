using System;
using Recreo.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// Published on the EventBus when the pointer moves onto a button (for the hover sound).
    public readonly struct UiHovered { }

    /// Grows a button a little while the pointer is over it (on touch screens: while a finger presses it),
    /// so players can see what is interactive. Can also show a small label, such as an icon button's name.
    /// Since v1.4 (D37) a press squashes the button to 95 % and the release springs it back, and Pulse() gives it a
    /// short "breath" (the Play button's idle pulse), so one component owns the button's size.
    /// Uses unscaled time, so it still animates in the pause menu, where the game's time is frozen.
    /// With Reduce animations on, the button keeps its size; the tooltip still shows.
    public class HoverFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerUpHandler
    {
        [SerializeField, Range(1f, 1.3f)] float hoverScale = 1.08f;
        [SerializeField, Range(0.8f, 1f)] float pressScale = 0.95f;
        [Tooltip("Seconds to grow on hover or squash on press.")]
        [SerializeField, Min(0.01f)] float seconds = 0.1f;
        [Tooltip("Seconds to spring back after a press (with a small overshoot).")]
        [SerializeField, Min(0.01f)] float releaseSeconds = 0.22f;
        [Tooltip("Optional. Shown only while the pointer is over the button, e.g. the name of an icon button.")]
        [SerializeField] GameObject tooltip;

        [Header("Pulse (called by MenuIdleMotion)")]
        [SerializeField, Range(0f, 0.2f)] float pulseAmount = 0.06f;
        [SerializeField, Min(0.01f)] float pulseSeconds = 0.6f;

        Selectable selectable;
        Vector3 baseScale;
        bool hovered;
        bool pressed;
        float current = 1f;
        float from = 1f;
        float to = 1f;
        float progress = 1f;
        float duration;
        Func<float, float> ease = Ease.OutCubic;
        float pulseProgress = 1f;

        void Awake()
        {
            selectable = GetComponent<Selectable>();
            baseScale = transform.localScale;
            if (tooltip != null) tooltip.SetActive(false);
        }

        /// One short grow-and-settle, e.g. to draw the eye to the Play button. Ignored while hovered or pressed.
        public void Pulse()
        {
            if (hovered || pressed) return;
            pulseProgress = 0f;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (selectable != null && !selectable.IsInteractable()) return;

            hovered = true;
            if (tooltip != null) tooltip.SetActive(true);
            Retarget();
            EventBus<UiHovered>.Publish(new UiHovered());
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            if (tooltip != null) tooltip.SetActive(false);
            Retarget();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (selectable != null && !selectable.IsInteractable()) return;

            pressed = true;
            Retarget();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!pressed) return;

            pressed = false;
            Retarget(release: true);
        }

        // A button can be hidden while hovered (e.g. a panel closes); it must come back at normal size.
        void OnDisable()
        {
            hovered = false;
            pressed = false;
            current = from = to = 1f;
            progress = 1f;
            pulseProgress = 1f;
            transform.localScale = baseScale;
            if (tooltip != null) tooltip.SetActive(false);
        }

        void Update()
        {
            if (UiTween.Reduced)
            {
                if (transform.localScale != baseScale) transform.localScale = baseScale;
                return;
            }

            var moving = progress < 1f;
            if (moving)
            {
                progress = Mathf.Min(1f, progress + Time.unscaledDeltaTime / duration);
                current = Mathf.LerpUnclamped(from, to, ease(progress));
            }

            var pulse = 1f;
            if (pulseProgress < 1f)
            {
                pulseProgress = Mathf.Min(1f, pulseProgress + Time.unscaledDeltaTime / pulseSeconds);
                pulse = 1f + pulseAmount * Mathf.Sin(pulseProgress * Mathf.PI);
                moving = true;
            }

            if (moving) transform.localScale = baseScale * (current * pulse);
        }

        // Starts a short tween from the current size to the one for the new state. Growing back after a press springs
        // (OutBack); shrinking or growing on hover eases out.
        void Retarget(bool release = false)
        {
            from = current;
            to = pressed ? pressScale : hovered ? hoverScale : 1f;
            ease = release ? Ease.OutBack : Ease.OutCubic;
            duration = release ? releaseSeconds : seconds;
            progress = 0f;
        }
    }
}
