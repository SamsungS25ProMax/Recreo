using System;
using System.Collections;
using Recreo.Common;
using Recreo.Core;
using Recreo.Cursors;
using Recreo.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// A waste item the player drags. It only moves and shows itself; whether a drop is correct is decided elsewhere,
    /// which then calls ReturnHome, AcceptInto or VanishInto.
    /// Since v1.5 (D48) it shows the item's 3D model, spinning slowly, from the scene's ModelStage, with a timer
    /// outline that hugs the item's shape: it starts white, drains clockwise from 12 o'clock as the item's time runs
    /// out and turns yellow, orange and red near the end (no card frame, no blink). Without a stage (How to Play) it
    /// shows the item's picture instead. Pointing at it (or tapping it) makes it grow a little and fades in its name
    /// (D31). In Challenge mode an item can be golden (D40): a soft glow that pulses and a short sparkle. Its size and
    /// outline style come from PlayFieldConfig through the presenter (SetSize, SetOutlineStyle, SetTimeLeft).
    /// With a mouse (D85, CursorService) it shows the open hand while it can be picked up, the closed hand while it is
    /// held or carried, and the green arrow while it is a missed item that a click can still rescue (D54).
    [RequireComponent(typeof(CanvasGroup))]
    public class DraggableItemView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, ICursorHint
    {
        [Header("Parts")]
        [Tooltip("The item's picture area. Grows on hover.")]
        [SerializeField] RectTransform body;
        [Tooltip("Shows the 3D model's render texture, with the timer outline (D48).")]
        [SerializeField] RawImage model;
        [Tooltip("The flat picture, used when there is no model stage (How to Play) or no model.")]
        [SerializeField] Image icon;
        [Tooltip("The outline shader's material (Recreo/UI/ItemOutline). Each card makes its own copy.")]
        [SerializeField] Material outlineMaterial;
        [Tooltip("The soft shadow behind the 3D model (Body/Shadow, D58). Optional.")]
        [SerializeField] ModelShadowView shadow;
        [Tooltip("The name bubble above the item.")]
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
        [SerializeField] float tapBubbleSeconds = 2.2f;
        [Tooltip("D110: horizontal drag tilt sensitivity (degrees per UI-unit/s) and maximum lean angle.")]
        [SerializeField, Min(0f)] float dragTiltSensitivity = 0.012f;
        [SerializeField, Range(0f, 30f)] float dragTiltMaxDegrees = 16f;
        [Tooltip("D110: urgent shiver angle (degrees) and speed (Hz) during an item's final warning seconds.")]
        [SerializeField, Range(0f, 15f)] float urgentWiggleDegrees = 5.5f;
        [SerializeField, Range(0f, 12f)] float urgentWiggleHz = 5.5f;

        [Header("Golden item (D40)")]
        [Tooltip("Optional glow behind the item, shown and pulsing while the item is golden.")]
        [SerializeField] Image glow;
        [Tooltip("Optional small stars that burst out once when a golden item appears.")]
        [SerializeField] RectTransform[] sparkles;
        [SerializeField, Min(0f)] float sparkleSeconds = 0.5f;

        static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
        static readonly int FillId = Shader.PropertyToID("_Fill");
        static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
        static readonly int EdgeAlphaId = Shader.PropertyToID("_EdgeAlpha");
        static readonly int EdgeWidthId = Shader.PropertyToID("_EdgeWidth");
        static readonly int SilhouetteId = Shader.PropertyToID("_Silhouette");
        static readonly int SilhouetteColorId = Shader.PropertyToID("_SilhouetteColor");

        RectTransform rect;
        CanvasGroup group;
        Canvas canvas;
        Sprite placeholderIcon;
        Vector2 homePosition;
        bool interactable = true;
        bool dragging;
        bool dropHandled;
        bool hovered;
        bool forceBubble;
        float tapUntil;
        float bodyScale = 1f;
        float bodyTilt;
        float dragVelocityX;
        bool urgent;
        float urgentPhase;
        float shownFill = -1f;
        Color shownColour;
        float baseSize;
        string displayName;
        bool mystery;
        float revealSeconds;
        Color silhouetteColour;
        Action rescueAction;
        Coroutine motion;
        Coroutine glowPulse;
        Vector2[] sparkleHomes;
        ModelStage stage;
        ModelSlot slot;
        Material outline;
        float outlineWidth = -1f;
        float edgeStrength;
        float edgeWidth;

        public event Action<DraggableItemView> DragStarted;
        public event Action<DraggableItemView> DragEnded;

        public Vector2 Home => homePosition;
        /// Really being dragged: false for a press on a card that can't be moved (missed, stolen or thrown).
        public bool Dragging => dragging;

        void Awake()
        {
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            placeholderIcon = icon.sprite;
            homePosition = rect.anchoredPosition;
            baseSize = rect.rect.width;
            bubble.alpha = 0f;
            if (model != null) model.gameObject.SetActive(false);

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

            var reduced = UiTween.Reduced;
            var wiggling = urgent && !dragging && interactable && !reduced;
            if (wiggling) urgentPhase += Time.deltaTime;
            else urgentPhase = 0f;

            var targetScale = hovered && !dragging && interactable ? hoverScale : 1f;
            if (wiggling) targetScale *= TactileMotion.UrgentPulseScale(urgentPhase, 0.035f, urgentWiggleHz);
            bodyScale = Mathf.MoveTowards(bodyScale, targetScale, (hoverScale - 1f) / 0.1f * dt + (wiggling ? 1.5f * dt : 0f));
            body.localScale = Vector3.one * bodyScale;

            var targetTilt = 0f;
            if (!reduced)
            {
                if (dragging) targetTilt = TactileMotion.DragTiltAngle(dragVelocityX, dragTiltSensitivity, dragTiltMaxDegrees);
                else if (wiggling) targetTilt = TactileMotion.UrgentWiggleAngle(urgentPhase, urgentWiggleDegrees, urgentWiggleHz);
            }
            var damp = 1f - Mathf.Exp(-16f * dt);
            bodyTilt = reduced ? 0f : Mathf.Lerp(bodyTilt, targetTilt, damp);
            if (Mathf.Abs(bodyTilt) < 0.02f && targetTilt == 0f) bodyTilt = 0f;
            body.localEulerAngles = new Vector3(0f, 0f, bodyTilt);
            // Decay horizontal drag velocity smoothly so holding still settles the item upright.
            dragVelocityX = Mathf.Lerp(dragVelocityX, 0f, 1f - Mathf.Exp(-14f * dt));

            var showName = forceBubble || (!dragging && (hovered || Time.unscaledTime < tapUntil));
            bubble.alpha = Mathf.MoveTowards(bubble.alpha, showName ? 1f : 0f, dt / bubbleFadeSeconds);

            // The model stops turning while it's held, so the player can see what they're carrying.
            if (slot != null) slot.Spinning = !dragging;
        }

        /// The scene's model stage (set by ItemLayerView). Without one the item shows its flat picture.
        public void UseStage(ModelStage modelStage)
        {
            stage = modelStage;
            if (shadow != null) shadow.UseStage(modelStage);
        }

        public void SetHome(Vector2 anchoredPosition)
        {
            homePosition = anchoredPosition;
            rect.anchoredPosition = anchoredPosition;
        }

        /// modelPrefab: the item's 3D model (shown spinning if this scene has a model stage); picture: its flat
        /// render, used otherwise.
        public void Show(string displayName, GameObject modelPrefab, Sprite picture)
        {
            gameObject.SetActive(true);
            StopMotion();
            this.displayName = displayName;
            nameLabel.text = displayName;
            rect.anchoredPosition = homePosition;
            forceBubble = false;
            mystery = false;
            rescueAction = null;
            urgent = false;
            urgentPhase = 0f;
            dragVelocityX = 0f;
            bodyTilt = 0f;
            if (body != null) body.localEulerAngles = Vector3.zero;

            ReleaseSlot();
            var in3D = stage != null && modelPrefab != null && model != null;
            if (in3D)
            {
                slot = stage.RentItem(modelPrefab);
                model.texture = slot.Texture;
                if (outline == null && outlineMaterial != null) outline = new Material(outlineMaterial);
                if (outline != null) outline.SetFloat(SilhouetteId, 0f);
                model.material = outline;
                ApplyOutlineStyle();
                shownFill = -1f;
                SetTimeLeft(1f, Color.white);
            }
            else icon.sprite = picture != null ? picture : placeholderIcon;
            if (model != null) model.gameObject.SetActive(in3D);
            icon.gameObject.SetActive(!in3D);

            motion = StartCoroutine(UiTween.Scale(rect, 0.6f, 1f, 0.2f));
        }

        /// The item's size on screen (PlayFieldConfig): the card is size × size, the 3D picture reaches overhang
        /// pixels past it on each side (room for the outline), and the golden glow, sparkle and flat picture grow with it.
        public void SetSize(float size, float overhang)
        {
            rect.sizeDelta = new Vector2(size, size);
            if (model != null)
            {
                model.rectTransform.offsetMin = new Vector2(-overhang, -overhang);
                model.rectTransform.offsetMax = new Vector2(overhang, overhang);
            }
            var scale = Vector3.one * (baseSize > 0f ? size / baseSize : 1f);
            icon.rectTransform.localScale = scale;
            if (glow != null) glow.rectTransform.localScale = scale;
            if (sparkles != null && sparkles.Length > 0 && sparkles[0] != null) sparkles[0].parent.localScale = scale;
        }

        /// The timer outline's thickness and its dark edge (PlayFieldConfig). Does nothing for a flat picture.
        public void SetOutlineStyle(float width, float edgeStrength, float edgeWidth)
        {
            outlineWidth = width;
            this.edgeStrength = edgeStrength;
            this.edgeWidth = edgeWidth;
            ApplyOutlineStyle();
        }

        // The widths are in texels of a normal-size picture; a picture drawn bigger (Sharper pictures, D58) has more
        // texels, so they are multiplied by its scale and the outline looks the same on screen.
        void ApplyOutlineStyle()
        {
            if (outline == null || outlineWidth < 0f) return;

            var scale = slot != null ? slot.PixelScale : 1f;
            outline.SetFloat(OutlineWidthId, outlineWidth * scale);
            outline.SetFloat(EdgeAlphaId, edgeStrength);
            outline.SetFloat(EdgeWidthId, edgeWidth * scale);
        }

        /// The timer outline (D48): fractionLeft is the item's time left ÷ its lifetime; the outline empties
        /// clockwise from 12 o'clock. colour: from LifetimeColour, warming from white to red as it runs out.
        public void SetTimeLeft(float fractionLeft, Color colour)
        {
            if (outline == null) return;

            var f = Mathf.Clamp01(fractionLeft);
            if (Mathf.Approximately(f, shownFill) && colour == shownColour) return;
            shownFill = f;
            shownColour = colour;
            outline.SetFloat(FillId, f);
            outline.SetColor(OutlineColorId, colour);
        }

        /// D110: marks whether the item is in its final warning seconds (about to vanish) so it shivers subtly.
        public void SetUrgent(bool on)
        {
            if (urgent == on) return;
            urgent = on;
            if (!on) urgentPhase = 0f;
        }

        // D85: the cursor over this item and while the mouse button pressed on it is held (CursorService).
        public CursorKind? HoverCursor =>
            interactable ? CursorKind.Grab : rescueAction != null ? CursorKind.Hover : (CursorKind?)null;
        public CursorKind? HeldCursor =>
            isActiveAndEnabled && (dragging || interactable) ? CursorKind.Drag : (CursorKind?)null;

        public void SetInteractable(bool value)
        {
            interactable = value;
            group.blocksRaycasts = value && !dragging;
        }

        /// A mystery item (D52): a dark silhouette and "???" until it is pointed at or picked up, then its colours fade
        /// in over revealSeconds (game time).
        public void SetMystery(bool on, Color silhouette, float revealSeconds)
        {
            mystery = on;
            this.revealSeconds = revealSeconds;
            silhouetteColour = silhouette;
            nameLabel.text = on ? "???" : displayName;
            ApplySilhouette(on ? 1f : 0f);
        }

        /// Shows a mystery item's colours and name (D52). Does nothing for an ordinary item.
        public void Reveal(bool instantly = false)
        {
            if (!mystery) return;

            mystery = false;
            if (!forceBubble) nameLabel.text = displayName;
            if (instantly || !isActiveAndEnabled)
            {
                ApplySilhouette(0f);
                return;
            }
            StartCoroutine(UiTween.Run(revealSeconds, false, Ease.OutCubic, k => ApplySilhouette(1f - k)));
        }

        void ApplySilhouette(float amount)
        {
            if (outline != null)
            {
                outline.SetColor(SilhouetteColorId, silhouetteColour);
                outline.SetFloat(SilhouetteId, amount);
            }
            else icon.color = Color.Lerp(Color.white, silhouetteColour, amount);
        }

        /// A golden item (Challenge mode, D40). The glow pulses and the sparkle plays on game time, so they freeze
        /// while paused.
        public void SetGolden(bool on)
        {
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

        /// The stray cat has it in his mouth (D116): a little smaller, out of the player's reach, where he is. ReturnHome
        /// and SetInteractable give it back.
        public void CarryTo(Vector2 position)
        {
            if (interactable)
            {
                SetInteractable(false);
                StopMotion();
                transform.SetAsLastSibling();
            }
            rect.localScale = Vector3.one * 0.7f;
            rect.anchoredPosition = position;
        }

        /// Thrown at the screen by the passer-by (D120): from their hand it grows towards the player, hits the screen flat
        /// (hit), slides down a little and drops back to its own place, where it can be picked up (landed).
        public void ThrowAtScreen(float size, Action hit, Action landed)
        {
            StopMotion();
            motion = StartCoroutine(FlyAtScreen(size, hit, landed));
        }

        IEnumerator FlyAtScreen(float size, Action hit, Action landed)
        {
            var (from, start) = (rect.anchoredPosition, rect.localScale.x);
            var glass = homePosition * 0.65f + Vector2.up * 50f; // towards the middle, so the big picture stays on screen
            yield return UiTween.Run(0.34f, false, t => t * t, k =>
            {
                rect.anchoredPosition = Vector2.Lerp(from, glass, k) + Vector2.up * (70f * Mathf.Sin(k * Mathf.PI));
                rect.localScale = Vector3.one * Mathf.Lerp(start, size, k);
                rect.localEulerAngles = Vector3.forward * (300f * (1f - k));
            });
            hit?.Invoke();
            var down = glass + Vector2.down * 60f;
            yield return UiTween.Run(0.34f, false, null, k =>
            {
                var press = 0.28f * Mathf.Cos(k * Mathf.PI * 2.5f) * (1f - k);
                rect.localScale = new Vector3(size * (1f + press), size * (1f - press), 1f);
                rect.anchoredPosition = Vector2.Lerp(glass, down, k * k);
            });
            yield return UiTween.MoveAndScale(rect, homePosition, 1f, 0.26f);
            rect.localEulerAngles = Vector3.zero;
            SetInteractable(true);
            landed?.Invoke();
        }

        /// Correct bin: shrink into the bin, then hide and call done.
        public void AcceptInto(RectTransform bin, Action done = null)
        {
            dropHandled = true;
            urgent = false;
            dragVelocityX = 0f;
            SetInteractable(false);
            StopMotion();
            Reveal(true);
            motion = StartCoroutine(ShrinkInto(bin, acceptSeconds, done));
        }

        /// Missed item: show a note in the bubble (e.g. "Belongs in: Paper") at full size for a moment, then fly
        /// into its correct bin, then hide and call done (D32). With rescued (D54), a tap on it while it holds or
        /// flies calls rescued; it then holds long enough for rescueWindowSeconds to pass even with Reduce animations.
        public void VanishInto(RectTransform bin, string note, Action done = null, Action rescued = null,
            float rescueWindowSeconds = 0f)
        {
            urgent = false;
            dragVelocityX = 0f;
            SetInteractable(false);
            StopMotion();
            Reveal(true);
            SetTimeLeft(0f, Color.clear);
            nameLabel.text = note;
            forceBubble = true;
            rescueAction = rescued;
            var hold = missedHoldSeconds;
            if (rescued != null)
            {
                group.blocksRaycasts = true; // a tap must reach it, though it can't be dragged
                hold = Mathf.Max(missedHoldSeconds, rescueWindowSeconds - (UiTween.Reduced ? 0f : vanishSeconds));
            }
            motion = StartCoroutine(HoldThenShrinkInto(bin, hold, done));
        }

        /// A rescued item (D54): back to full size at its spot, its name shown again, and draggable.
        public void Rescue()
        {
            StopMotion();
            urgent = false;
            urgentPhase = 0f;
            rescueAction = null;
            forceBubble = false;
            nameLabel.text = displayName;
            rect.localScale = Vector3.one;
            shownFill = -1f;
            SetInteractable(true);
            motion = StartCoroutine(UiTween.Move(rect, rect.anchoredPosition, homePosition, returnSeconds));
        }

        /// End of a run: shrink away where it is.
        public void FadeOut(Action done = null)
        {
            urgent = false;
            dragVelocityX = 0f;
            SetInteractable(false);
            StopMotion();
            motion = StartCoroutine(ShrinkAway(done));
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            if (interactable) Reveal();
        }

        public void OnPointerExit(PointerEventData eventData) => hovered = false;

        // A tap without a drag shows the name for a moment (touch screens have no hover); on a missed item that can
        // still be caught, it rescues it (D54).
        public void OnPointerClick(PointerEventData eventData)
        {
            if (rescueAction != null)
            {
                var rescue = rescueAction;
                rescueAction = null;
                rescue();
                return;
            }
            if (interactable) Reveal();
            tapUntil = Time.unscaledTime + tapBubbleSeconds;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!interactable) return;

            Reveal();
            StopMotion();
            dragging = true;
            tapUntil = 0f;
            dropHandled = false;
            group.blocksRaycasts = false; // let the bins underneath receive the drop
            rect.localScale = Vector3.one * dragScale;
            transform.SetAsLastSibling(); // drawn above the other items while dragged
            DragStarted?.Invoke(this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            var delta = eventData.delta / canvas.scaleFactor;
            rect.anchoredPosition += delta;
            var dt = Mathf.Max(0.004f, Time.unscaledDeltaTime);
            var instantVelX = delta.x / dt;
            dragVelocityX = Mathf.Lerp(dragVelocityX, instantVelX, 0.55f);
        }

        // Unity calls the bin's OnDrop before this, so a handled drop has already set dropHandled.
        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            dragging = false;
            dragVelocityX = 0f;
            group.blocksRaycasts = interactable;
            if (!dropHandled) ReturnHome();
            DragEnded?.Invoke(this);
        }

        void OnDestroy()
        {
            ReleaseSlot();
            if (outline != null) Destroy(outline);
        }

        void ReleaseSlot()
        {
            if (slot == null) return;
            if (stage != null) stage.Return(slot);
            slot = null;
            shownFill = -1f;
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

        IEnumerator HoldThenShrinkInto(RectTransform bin, float holdSeconds, Action done)
        {
            for (var t = 0f; t < holdSeconds; t += Time.deltaTime) yield return null;
            forceBubble = false; // the note fades out while the item flies
            yield return ShrinkInto(bin, vanishSeconds, () =>
            {
                rescueAction = null;
                done?.Invoke();
            });
        }

        IEnumerator ShrinkAway(Action done)
        {
            yield return UiTween.MoveAndScale(rect, rect.anchoredPosition, 0f, 0.2f);
            motion = null;
            gameObject.SetActive(false);
            done?.Invoke();
        }

        // The stars grow out from the item and fade, once.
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
