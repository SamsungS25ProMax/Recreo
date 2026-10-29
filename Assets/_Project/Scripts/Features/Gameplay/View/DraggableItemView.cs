using System;
using System.Collections;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// A waste item the player drags (a picture on a small card). It only moves and shows itself; whether a drop
    /// is correct is decided elsewhere, which then calls ReturnHome, AcceptInto or VanishInto.
    /// Pointing at it (or tapping it) makes it grow a little and fades in its name in a small bubble (D31).
    /// While its time is nearly up it blinks and its frame turns red (D27). In Challenge mode an item can be golden
    /// (D40): a gold frame, a soft glow that pulses, and a short sparkle when it appears.
    [RequireComponent(typeof(CanvasGroup))]
    public class DraggableItemView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Parts")]
        [Tooltip("The card (frame + picture). Grows on hover and blinks when time is nearly up.")]
        [SerializeField] RectTransform body;
        [SerializeField] CanvasGroup bodyGroup;
        [SerializeField] Image frame;
        [SerializeField] Image icon;
        [Tooltip("The name bubble above the card.")]
        [SerializeField] CanvasGroup bubble;
        [SerializeField] TMP_Text nameLabel;

        [Header("Feel")]
        [SerializeField] float dragScale = 1.1f;
        [SerializeField] float hoverScale = 1.08f;
        [SerializeField] float returnSeconds = 0.2f;
        [SerializeField] float acceptSeconds = 0.25f;
        [Tooltip("A missed item first stays put this long so its note can be read, then flies to its bin.")]
        [SerializeField] float missedHoldSeconds = 0.6f;
        [SerializeField] float vanishSeconds = 0.5f;
        [SerializeField] float bubbleFadeSeconds = 0.15f;
        [Tooltip("How long the name stays after a tap (touch screens have no hover).")]
        [SerializeField] float tapBubbleSeconds = 1.5f;
        [SerializeField] Color frameColor = new(0.23f, 0.35f, 0.42f);
        [SerializeField] Color warningFrameColor = new(0.86f, 0.26f, 0.21f);

        [Header("Golden item (D40)")]
        [Tooltip("Optional glow behind the card, shown and pulsing while the item is golden.")]
        [SerializeField] Image glow;
        [Tooltip("Optional small stars that burst out once when a golden item appears.")]
        [SerializeField] RectTransform[] sparkles;
        [SerializeField] Color goldenFrameColor = new(0.96f, 0.72f, 0.08f);
        [SerializeField, Min(0f)] float sparkleSeconds = 0.5f;

        RectTransform rect;
        CanvasGroup group;
        Canvas canvas;
        Sprite placeholderIcon;
        Vector2 homePosition;
        bool interactable = true;
        bool dragging;
        bool dropHandled;
        bool hovered;
        bool warning;
        bool forceBubble;
        bool golden;
        float tapUntil;
        float bodyScale = 1f;
        Coroutine motion;
        Coroutine glowPulse;
        Vector2[] sparkleHomes;

        public event Action<DraggableItemView> DragStarted;
        public event Action<DraggableItemView> DragEnded;

        public Vector2 Home => homePosition;

        void Awake()
        {
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            placeholderIcon = icon.sprite;
            homePosition = rect.anchoredPosition;
            bubble.alpha = 0f;

            if (glow != null) glow.gameObject.SetActive(false);
            if (sparkles == null) return;
            sparkleHomes = new Vector2[sparkles.Length];
            for (var i = 0; i < sparkles.Length; i++)
            {
                sparkleHomes[i] = sparkles[i].anchoredPosition;
                sparkles[i].gameObject.SetActive(false);
            }
        }

        void Update()
        {
            var dt = Time.unscaledDeltaTime;

            var targetScale = hovered && !dragging && interactable ? hoverScale : 1f;
            bodyScale = Mathf.MoveTowards(bodyScale, targetScale, (hoverScale - 1f) / 0.1f * dt);
            body.localScale = Vector3.one * bodyScale;

            var showName = forceBubble || hovered || dragging || Time.unscaledTime < tapUntil;
            bubble.alpha = Mathf.MoveTowards(bubble.alpha, showName ? 1f : 0f, dt / bubbleFadeSeconds);

            // Blinks with the game's clock, so it freezes while paused.
            bodyGroup.alpha = warning ? 0.4f + 0.6f * (0.5f + 0.5f * Mathf.Cos(Time.time * 12f)) : 1f;
            frame.color = warning ? warningFrameColor : golden ? goldenFrameColor : frameColor;
        }

        public void SetHome(Vector2 anchoredPosition)
        {
            homePosition = anchoredPosition;
            rect.anchoredPosition = anchoredPosition;
        }

        public void Show(string displayName, Sprite sprite)
        {
            gameObject.SetActive(true);
            StopMotion();
            nameLabel.text = displayName;
            icon.sprite = sprite != null ? sprite : placeholderIcon;
            rect.anchoredPosition = homePosition;
            warning = false;
            forceBubble = false;
            motion = StartCoroutine(UiTween.Scale(rect, 0.6f, 1f, 0.2f));
        }

        public void SetInteractable(bool value)
        {
            interactable = value;
            group.blocksRaycasts = value && !dragging;
        }

        /// The last seconds before the item disappears.
        public void SetWarning(bool on) => warning = on;

        /// A golden item (Challenge mode, D40). The glow pulses and the sparkle plays on game time, so they freeze while
        /// paused. The red warning frame still wins in the last seconds.
        public void SetGolden(bool on)
        {
            golden = on;
            if (glow != null)
            {
                if (glowPulse != null) StopCoroutine(glowPulse);
                glowPulse = null;
                glow.gameObject.SetActive(on);
                if (on && isActiveAndEnabled) glowPulse = StartCoroutine(UiTween.PulseAlpha(glow, 0.55f, 1f, 0.9f));
            }
            if (on && sparkles != null && sparkles.Length > 0 && isActiveAndEnabled) StartCoroutine(Sparkle());
        }

        /// Wrong bin, or a drop that missed every bin: glide back to where it appeared.
        public void ReturnHome()
        {
            dropHandled = true;
            StopMotion();
            rect.localScale = Vector3.one;
            motion = StartCoroutine(UiTween.Move(rect, rect.anchoredPosition, homePosition, returnSeconds));
        }

        /// Correct bin: shrink into the bin, then hide and call done.
        public void AcceptInto(RectTransform bin, Action done = null)
        {
            dropHandled = true;
            SetInteractable(false);
            StopMotion();
            motion = StartCoroutine(ShrinkInto(bin, acceptSeconds, done));
        }

        /// Missed item: show a note in the bubble (e.g. "Belongs in: Paper") at full size for a moment, then fly
        /// into its correct bin, then hide and call done (D32).
        public void VanishInto(RectTransform bin, string note, Action done = null)
        {
            SetInteractable(false);
            StopMotion();
            warning = false;
            nameLabel.text = note;
            forceBubble = true;
            motion = StartCoroutine(HoldThenShrinkInto(bin, done));
        }

        /// End of a run: shrink away where it is.
        public void FadeOut(Action done = null)
        {
            SetInteractable(false);
            StopMotion();
            motion = StartCoroutine(ShrinkAway(done));
        }

        public void OnPointerEnter(PointerEventData eventData) => hovered = true;
        public void OnPointerExit(PointerEventData eventData) => hovered = false;

        // A tap without a drag shows the name for a moment (touch screens have no hover).
        public void OnPointerClick(PointerEventData eventData) => tapUntil = Time.unscaledTime + tapBubbleSeconds;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!interactable) return;

            StopMotion();
            dragging = true;
            dropHandled = false;
            group.blocksRaycasts = false; // let the bins underneath receive the drop
            rect.localScale = Vector3.one * dragScale;
            transform.SetAsLastSibling(); // drawn above the other items while dragged
            DragStarted?.Invoke(this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }

        // Unity calls the bin's OnDrop before this, so a handled drop has already set dropHandled.
        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            dragging = false;
            group.blocksRaycasts = interactable;
            if (!dropHandled) ReturnHome();
            DragEnded?.Invoke(this);
        }

        IEnumerator ShrinkInto(RectTransform bin, float seconds, Action done)
        {
            var parent = (RectTransform)rect.parent;
            Vector2 target = parent.InverseTransformPoint(bin.position);
            yield return UiTween.MoveAndScale(rect, target, 0.3f, seconds);
            motion = null;
            gameObject.SetActive(false);
            done?.Invoke();
        }

        IEnumerator HoldThenShrinkInto(RectTransform bin, Action done)
        {
            for (var t = 0f; t < missedHoldSeconds; t += Time.deltaTime) yield return null;
            forceBubble = false; // the note fades out while the card flies
            yield return ShrinkInto(bin, vanishSeconds, done);
        }

        IEnumerator ShrinkAway(Action done)
        {
            yield return UiTween.MoveAndScale(rect, rect.anchoredPosition, 0f, 0.2f);
            motion = null;
            gameObject.SetActive(false);
            done?.Invoke();
        }

        // The stars grow out from the card and fade, once.
        IEnumerator Sparkle()
        {
            foreach (var star in sparkles) star.gameObject.SetActive(true);
            yield return UiTween.Run(sparkleSeconds, false, Ease.OutCubic, k =>
            {
                var size = k < 0.4f ? k / 0.4f * 1.2f : 1.2f * (1f - (k - 0.4f) / 0.6f);
                for (var i = 0; i < sparkles.Length; i++)
                {
                    sparkles[i].localScale = Vector3.one * size;
                    sparkles[i].anchoredPosition = sparkleHomes[i] * (1f + 0.35f * k);
                }
            });
            foreach (var star in sparkles) star.gameObject.SetActive(false);
        }

        void StopMotion()
        {
            if (motion != null) StopCoroutine(motion);
            motion = null;
        }
    }
}
