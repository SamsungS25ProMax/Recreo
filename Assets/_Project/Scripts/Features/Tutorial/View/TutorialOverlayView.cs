using System;
using PrimeTween;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Recreo.Tutorial
{
    /// The tutorial's screen pieces in the Gameplay scene (D81), saved under GameplayCanvas/Tutorial (switched off in the
    /// levels): the speech bubble (lesson title, text, step count, Next), the hold-to-skip button at the top left of the
    /// screen (D90, 6 Dec 2026; it was a kraft Skip button in the bubble until the beta, F7), the pointer (a cardboard
    /// cursor, designed in Figma on 1 Dec 2026, replacing the first pointing hand) with its tap ring, and the door hotspot
    /// over the practice room's door. Passive: TutorialController tells it what to show and listens to its buttons. The
    /// cursor follows its target every frame (a bin, an item, the score...) and taps it, the ring pulsing at its tip, or
    /// demonstrates a drag from an item to a bin; with Reduce animations it stays still and the ring stays faint.
    public class TutorialOverlayView : MonoBehaviour
    {
        [Header("Bubble")]
        [SerializeField] RectTransform bubble;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text bodyLabel;
        [SerializeField] TMP_Text stepLabel;
        [SerializeField] Button nextButton;

        [Header("Skip (D90)")]
        [Tooltip("Hold to skip the tutorial: top left of the screen (under the score in the practice room). Saved switched off; the controller shows it.")]
        [SerializeField] HoldButtonView skipHold;

        [Header("Pointer (cursor)")]
        [Tooltip("The cursor picture (Px_Cursor, drawn pointing up-left).")]
        [FormerlySerializedAs("hand")]
        [SerializeField] RectTransform pointer;
        [Tooltip("Where the cursor's tip is, from the picture's pivot, in canvas pixels.")]
        [SerializeField] Vector2 fingertip = new(-27f, 37.5f);
        [Tooltip("A ring that pulses at the tip on each tap (Px_TapRing); never catches a tap itself.")]
        [SerializeField] RectTransform tapRing;
        [Tooltip("How far the cursor backs off (down-right) between taps, in canvas pixels.")]
        [SerializeField, Range(0f, 60f)] float bobPixels = 14f;
        [Tooltip("Seconds between taps.")]
        [SerializeField, Range(0.2f, 3f)] float bobSeconds = 0.9f;
        [Tooltip("Seconds one demonstrated drag takes, from the item to the bin.")]
        [SerializeField, Range(0.3f, 3f)] float dragSeconds = 1.3f;

        [Header("Door")]
        [Tooltip("An invisible button laid over the practice room's door at the end; tapping it goes to the town.")]
        [SerializeField] Button doorButton;
        [Tooltip("The label on the door's sign (Ke Bandar / To Town).")]
        [SerializeField] RectTransform doorLabel;

        public event Action NextClicked;
        /// Skip was held until its ring filled (D90).
        public event Action SkipHeld;
        public event Action DoorClicked;

        RectTransform target;
        RectTransform dragTo;
        Vector2 targetOffset;
        float clock;
        Tween bubblePop;

        void Awake()
        {
            if (nextButton != null)
                nextButton.onClick.AddListener(() =>
                {
                    nextButton.gameObject.SetActive(false);
                    NextClicked?.Invoke();
                });
            if (skipHold != null) skipHold.Held += () => SkipHeld?.Invoke();
            if (doorButton != null) doorButton.onClick.AddListener(() => DoorClicked?.Invoke());
        }

        public void SetVisible(bool on) => gameObject.SetActive(on);

        /// A lesson's bubble: its title, text, "3 / 12" and the Next button when the lesson waits for it.
        public void ShowLesson(string title, string body, string step, bool showNext)
        {
            bubble.gameObject.SetActive(true);
            titleLabel.text = title;
            bodyLabel.text = body;
            if (stepLabel != null) stepLabel.text = step;
            if (nextButton != null) nextButton.gameObject.SetActive(showNext);
            if (bubblePop.isAlive) bubblePop.Stop();
            bubble.localScale = Vector3.one;
            if (!UiTween.Reduced)
                bubblePop = Tween.PunchScale(bubble, new Vector3(0.06f, 0.06f, 0f), 0.35f, useUnscaledTime: true);
        }

        /// D90: shows or hides the hold-to-skip button (it fades in when it appears).
        public void SetSkipVisible(bool on)
        {
            if (skipHold != null) skipHold.SetVisible(on);
        }

        /// D90: how long Skip must be held (TutorialConfig → Skip Hold Seconds).
        public void SetSkipHoldSeconds(float seconds)
        {
            if (skipHold != null) skipHold.SetHoldSeconds(seconds);
        }

        public bool SkipVisible => skipHold != null && skipHold.gameObject.activeSelf;

        /// Only the bubble's text changes (e.g. the lesson starts again).
        public void ShowBody(string body) => bodyLabel.text = body;

        /// The cursor points at target (its centre plus offset, canvas pixels) and taps it.
        public void PointAt(RectTransform newTarget, Vector2 offset = default)
        {
            target = newTarget;
            dragTo = null;
            targetOffset = offset;
            clock = 0f;
            ShowPointer(target != null);
            Follow();
        }

        /// The cursor shows a drag: from the item to the bin, again and again.
        public void PointDrag(RectTransform from, RectTransform to)
        {
            target = from;
            dragTo = to;
            targetOffset = Vector2.zero;
            clock = 0f;
            ShowPointer(from != null);
            Follow();
        }

        public void HidePointer()
        {
            target = null;
            dragTo = null;
            ShowPointer(false);
        }

        void ShowPointer(bool on)
        {
            pointer.gameObject.SetActive(on);
            if (tapRing != null) tapRing.gameObject.SetActive(on);
        }

        /// The door's hotspot over rect (in this view's own space), with its sign; null hides it.
        public void ShowDoor(Rect? rect)
        {
            if (doorButton == null) return;
            doorButton.gameObject.SetActive(rect.HasValue);
            if (!rect.HasValue) return;

            var button = (RectTransform)doorButton.transform;
            button.anchorMin = button.anchorMax = new Vector2(0.5f, 0.5f);
            button.anchoredPosition = rect.Value.center;
            button.sizeDelta = rect.Value.size;
        }

        /// The hotspot's rectangle for a moment the door can't be projected (dioramas switched off): where it was saved.
        public RectTransform DoorButtonRect => doorButton != null ? (RectTransform)doorButton.transform : null;
        public RectTransform DoorLabel => doorLabel;
        public RectTransform Space => (RectTransform)transform;
        /// The speech bubble's rectangle (items are kept clear of it).
        public RectTransform Bubble => bubble;

        void Update()
        {
            if (target == null) return;
            if (!target.gameObject.activeInHierarchy)
            {
                ShowPointer(false);
                return;
            }
            ShowPointer(true);
            clock += Time.unscaledDeltaTime;
            Follow();
        }

        // Worked out in this view's own space (canvas units), so it holds on any canvas: the practice room's overlay
        // canvas and the sky island's camera-drawn canvas (D86), whose world units are not screen pixels.
        void Follow()
        {
            if (target == null) return;
            var space = (RectTransform)transform;
            Vector2 start = CentreOf(target, space) + targetOffset;
            Vector2 point = start;
            var ring = 0f; // the tap ring's pulse, 0 (none) to 1 (just pressed)
            if (UiTween.Reduced)
                ring = 0.35f;
            else if (dragTo != null && dragTo.gameObject.activeInHierarchy)
            {
                // Press on the item (the ring), glide to the bin, let go there (the ring), then start again.
                var cycle = dragSeconds + 0.9f;
                var t = Mathf.Repeat(clock, cycle);
                var k = Mathf.Clamp01((t - 0.45f) / dragSeconds);
                k = k * k * (3f - 2f * k);
                point = Vector2.Lerp(start, CentreOf(dragTo, space), k);
                if (t < 0.45f) ring = 1f - t / 0.45f;
                else if (t > 0.45f + dragSeconds) ring = 1f - (t - 0.45f - dragSeconds) / 0.45f;
            }
            else
            {
                // A tap: the cursor backs off down-right, comes in to the point, and the ring pulses there.
                var phase = Mathf.Repeat(clock, bobSeconds) / bobSeconds;
                var away = 0.5f - 0.5f * Mathf.Cos(phase * Mathf.PI * 2f);
                point += new Vector2(0.7f, -0.7f) * (away * bobPixels);
                ring = 1f - phase;
            }
            // The tip, not the picture's pivot, touches the point.
            pointer.position = space.TransformPoint(point - fingertip);
            if (tapRing == null) return;
            tapRing.position = space.TransformPoint(point);
            var size = Mathf.Lerp(1.15f, 0.55f, ring);
            tapRing.localScale = Vector3.one * size;
            var image = tapRing.GetComponent<Graphic>();
            if (image != null)
            {
                var c = image.color;
                c.a = Mathf.Clamp01(ring * 1.2f);
                image.color = c;
            }
        }

        // A rect's centre in `space`'s local units.
        static Vector2 CentreOf(RectTransform rect, RectTransform space) =>
            space.InverseTransformPoint(rect.TransformPoint(rect.rect.center));

        void OnDisable()
        {
            if (bubblePop.isAlive) bubblePop.Stop();
        }
    }
}
