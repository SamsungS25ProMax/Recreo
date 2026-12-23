using System;
using System.Collections;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// Correct, Wrong and Missed since v1.3 (D30); Bonus (combo points, bigger) and Golden (a golden item, gold and
    /// bigger) for Challenge mode since v1.4 (D40).
    /// Lost (D89): the points a cleaned contaminated bin's batch cost ("−30"), in red, without the shake or the red flash.
    public enum BinFeedback { Correct, Wrong, Missed, Bonus, Golden, Lost }

    /// A labelled bin. Reports which item was dropped on it; does not judge the drop. Shows small feedback
    /// above itself instead of a full-screen popup, so play never stops (D30): "+10" with a bounce, "Salah"
    /// with a shake, or "Terlepas" for a missed item flying in. Since v1.5 (D48) it shows the developer's 3D bin
    /// from the scene's ModelStage, and its lid opens while an item is dragged over it and closes when the item is
    /// dragged away or has gone in. Without a stage it shows the flat coloured sprite. Since D88 (2 Dec 2026) the
    /// bin's name and picture are on the label printed on the 3D bin's front: this view picks which of the two label
    /// pictures that face shows (PlayFieldConfig → Bin Label Style). Since D92 (10 Dec 2026, beta feedback F5: the
    /// printed name was too small to read, above all on phones) the bin's name in the game's language is also written
    /// on a paper strip stuck just under the lid (Body/Model/NameChip), which this view fills in and hides when the
    /// player turns Bin names off in Settings.
    public class BinView : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerUpHandler
    {
        [SerializeField] WasteCategory category;
        [SerializeField] Image body;
        [SerializeField] Image highlight;
        [SerializeField] float hoverScale = 1.08f;

        [Header("Feedback above the bin (D30)")]
        [SerializeField] TMP_Text floatLabel;
        [Tooltip("D98: optional dark pill container behind Float so feedback and sorting reasons stay readable over any diorama.")]
        [SerializeField] CanvasGroup floatGroup;
        [SerializeField] float floatSeconds = 0.9f;
        [SerializeField] float floatRise = 90f;
        [SerializeField] Color correctColor = new(0.18f, 0.55f, 0.2f);
        [SerializeField] Color wrongColor = new(0.86f, 0.26f, 0.21f);
        [SerializeField] Color missedColor = new(0.4f, 0.44f, 0.48f);
        [SerializeField] Color goldenColor = new(0.85f, 0.6f, 0f);
        [Tooltip("How much bigger the points text is for combo and golden points (D40).")]
        [SerializeField, Min(1f)] float bonusTextScale = 1.35f;

        [Header("3D bin (D48)")]
        [Tooltip("The scene's model stage. Empty = the flat coloured bin.")]
        [SerializeField] ModelStage stage;
        [Tooltip("This bin's permanent 3D rig under the stage (ModelStage/BinRigs, 8 Nov 2026), so the 3D bin shows in Edit Mode too. Made by Recreo → Tools → Rebuild play field bin rigs. Empty = a slot is made in Play instead.")]
        [SerializeField] ModelRig rig;
        [Tooltip("Shows the 3D bin's render texture, inside the body. Its size, and the lid's angle and timing, come from the stage's PlayFieldConfig.")]
        [SerializeField] RawImage model;
        [Tooltip("The soft shadow behind the 3D bin (Body/Shadow, D58). Optional.")]
        [SerializeField] ModelShadowView shadow;
        [Tooltip("The coloured glow behind the 3D bin (Body/Glow, D63): red after a wrong drop, green for the guide's hint. Optional; without it (or without 3D) the old highlight shows.")]
        [SerializeField] ModelGlowView glow;

        [Header("Name chip (D92)")]
        [Tooltip("The bin's name on the paper strip under the lid (Body/Model/NameChip/Name, F5), set to the game's language by Setup; the strip hides when Settings → Bin names is off. Made by Recreo → Tools → Build bin name chips. Optional.")]
        [SerializeField] TMP_Text nameChip;

        [Header("Full bins (D64)")]
        [Tooltip("\"Full! Hold to empty\" above the bin while it is full. Optional.")]
        [SerializeField] TMP_Text fullTag;
        [Tooltip("High-contrast dark pill behind FullTag so full/contaminated alerts stay readable over any diorama.")]
        [SerializeField] RectTransform fullTagChip;
        [SerializeField] Image fullTagChipImage;
        [Tooltip("A ring that fills while the player holds a full bin (an Image set to Filled, Radial 360). Optional.")]
        [SerializeField] Image holdRing;
        [Tooltip("A sparkle burst when the bin is emptied (a ParticleSystem under a UIParticle). Optional.")]
        [SerializeField] ParticleSystem emptiedBurst;

        // D88: the two label pictures (CategoryCatalog) and the style the model's label face shows now.
        Texture2D markerLabel;
        Texture2D stencilLabel;
        BinLabelStyle? labelApplied;
        int labelToonApplied = -1;
        bool? labelCrispApplied;
        MaterialPropertyBlock labelBlock;
        Coroutine pulse;
        Coroutine floating;
        Coroutine bodyMotion;
        Coroutine lidMotion;
        Vector2 floatStart;
        Vector2 bodyOrigin;
        ParticleSystem.MinMaxGradient defaultBurstColor;
        ParticleSystem.MinMaxCurve defaultBurstCount;
        bool hasBurstDefaults;
        ModelSlot slot;
        Transform lidHinge;
        Quaternion lidClosed;
        float lidOpenAmount;
        bool receiving;
        bool full;
        // D89: batch contamination: how dirty the bin is (0 to 1) and whether it is contaminated.
        bool contaminated;
        float dirt;
        string fullTagText;
        string contaminatedTagText;
        Color fillTint = Color.white;
        PlayFieldConfig tintLook;
        bool holding;
        bool promptsSuppressed;
        float holdTime;
        float holdSeconds = 0.5f;
        float tagTime;
        GameObject cleanModel;
        GameObject dirtyModel;
        GameObject fullModel;
        GameObject shownModel;

        public event Action<BinView, DraggableItemView> ItemDropped;
        /// The player held this full (D64) or contaminated (D89) bin long enough to start emptying or cleaning it.
        public event Action<BinView> HoldCompleted;

        public WasteCategory Category => category;
        /// The bin's name in the current language (set by Setup).
        public string DisplayName { get; private set; }
        /// The bin's colour (CategoryCatalog, set by Setup); the results' mistakes list writes its name in it (D89).
        public Color Color { get; private set; } = Color.white;
        public RectTransform DropPoint => (RectTransform)body.transform;

        void Awake()
        {
            if (body != null) bodyOrigin = DropPoint.anchoredPosition;
            if (emptiedBurst != null)
            {
                defaultBurstColor = emptiedBurst.main.startColor;
                var emission = emptiedBurst.emission;
                defaultBurstCount = emission.burstCount > 0 ? emission.GetBurst(0).count : new ParticleSystem.MinMaxCurve(16f);
                hasBurstDefaults = true;
            }
            if (model != null) model.gameObject.SetActive(false);
            if (fullTagChip != null) fullTagChip.gameObject.SetActive(false);
            if (fullTag != null) fullTag.gameObject.SetActive(false);
            if (holdRing != null) holdRing.gameObject.SetActive(false);
            if (floatLabel == null) return;
            var floatRt = floatGroup != null ? (RectTransform)floatGroup.transform : floatLabel.rectTransform;
            floatStart = floatRt.anchoredPosition;
            if (floatGroup != null) floatGroup.alpha = 0f;
            else floatLabel.alpha = 0f;
        }

        /// binModel: the 3D bin for this category (CategoryCatalog); picture: its still picture. Without a stage or a
        /// model the body shows the picture, or without one the flat sprite in the bin's colour. With a rig (8 Nov 2026)
        /// the stage adopts the scene's saved rig, whose model is already this bin's; otherwise it makes a slot.
        /// markerLabel and stencilLabel (D88): the two pictures for the label on the 3D bin's front; the model's own
        /// (Marker) shows when one is missing. displayName: the bin's name in the current language. The label prints it
        /// in English, as on real Malaysian bins (D88); the name chip under the lid shows this one (D92).
        public void Setup(string displayName, Color color, GameObject binModel = null, Sprite picture = null,
            Texture2D markerLabel = null, Texture2D stencilLabel = null)
        {
            DisplayName = displayName;
            if (nameChip != null)
            {
                nameChip.text = displayName;
                nameChip.transform.parent.gameObject.SetActive(BinNamesSetting.On); // the paper strip, with its name
            }
            Color = color;
            this.markerLabel = markerLabel;
            this.stencilLabel = stencilLabel;
            var in3D = stage != null && binModel != null && model != null;
            if (in3D && slot == null)
            {
                // The scene's saved rig (editor-first, 8 Nov 2026); a slot made in Play only if the rig is missing.
                if (rig != null) slot = stage.AdoptRig(rig);
                if (slot == null) slot = stage.RentBin(binModel);
                cleanModel = binModel;
                shownModel = binModel;
                model.texture = slot.Texture;
                model.rectTransform.sizeDelta = stage.Config.BinSize;
                lidHinge = slot.FindPart("LidHinge");
                if (lidHinge != null) lidClosed = lidHinge.localRotation;
                if (shadow != null) shadow.UseStage(stage);
                if (glow != null) glow.UseStage(stage);
            }
            if (model != null) model.gameObject.SetActive(in3D);
            ApplyLabel(true);
            // The body stays as the drop target (an invisible image still catches the drop); the 3D bin is drawn on it.
            if (in3D) body.color = new Color(1f, 1f, 1f, 0f);
            else if (picture != null)
            {
                body.sprite = picture;
                body.preserveAspect = true;
                body.color = Color.white;
            }
            else body.color = color;
        }

        /// Opens or closes the lid (game time; at once with Reduce animations). Does nothing for a flat bin.
        public void SetLidOpen(bool open)
        {
            if (lidHinge == null) return;

            if (lidMotion != null) StopCoroutine(lidMotion);
            lidMotion = null;
            var target = open ? 1f : 0f;
            if (!isActiveAndEnabled)
            {
                ApplyLid(target);
                return;
            }
            var from = lidOpenAmount;
            lidMotion = StartCoroutine(UiTween.Run(stage.Config.LidSeconds, false, Ease.OutCubic,
                k => ApplyLid(Mathf.Lerp(from, target, k))));
        }

        /// Closes the lid unless an item is going in right now (called when a drag ends anywhere).
        public void CloseLidIfIdle()
        {
            if (!receiving) SetLidOpen(false);
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        public void SetHighlighted(bool on)
        {
            if (pulse != null) StopCoroutine(pulse);
            pulse = null;

            // D63: with the 3D bin, the guide's hint is a soft green glow around the bin's own shape, not the rectangle.
            if (glow != null && slot != null)
            {
                glow.SetHint(on);
                highlight.gameObject.SetActive(false);
                return;
            }

            highlight.gameObject.SetActive(on);
            if (on && isActiveAndEnabled) pulse = StartCoroutine(UiTween.PulseAlpha(highlight, 0.3f, 1f, 0.8f));
        }

        public void ShowFeedback(string text, BinFeedback kind)
        {
            if (!isActiveAndEnabled) return;
            if (kind == BinFeedback.Wrong && glow != null && slot != null) glow.FlashWrong(); // D63

            if (floatLabel != null)
            {
                if (floating != null) StopCoroutine(floating);
                floatLabel.text = text;
                floatLabel.color = kind switch
                {
                    BinFeedback.Wrong or BinFeedback.Lost => wrongColor,
                    BinFeedback.Missed => missedColor,
                    BinFeedback.Golden => goldenColor,
                    _ => correctColor
                };
                var big = kind == BinFeedback.Bonus || kind == BinFeedback.Golden;
                var hasReason = !string.IsNullOrEmpty(text) && text.IndexOf('\n') >= 0;
                var targetRt = floatGroup != null ? (RectTransform)floatGroup.transform : floatLabel.rectTransform;
                targetRt.localScale = Vector3.one * (big ? bonusTextScale : 1f);
                if (floatGroup != null)
                {
                    floatLabel.alpha = 1f;
                    floatLabel.textWrappingMode = hasReason ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
                    floatLabel.enableAutoSizing = !hasReason;
                    if (!hasReason)
                    {
                        floatLabel.fontSizeMin = 26f;
                        floatLabel.fontSizeMax = 40f;
                    }
                    else floatLabel.fontSize = 40f;
                    var w = hasReason ? 340f : 280f;
                    targetRt.sizeDelta = new Vector2(w, targetRt.sizeDelta.y);
                    LayoutRebuilder.ForceRebuildLayoutImmediate(targetRt);
                }
                floating = StartCoroutine(Float(hasReason ? Mathf.Max(floatSeconds, 2.2f) : floatSeconds));
            }

            if (kind == BinFeedback.Lost) return; // D89: the text only; the bin keeps its "emptied" bounce
            if (bodyMotion != null) StopCoroutine(bodyMotion);
            DropPoint.localScale = Vector3.one;
            DropPoint.anchoredPosition = bodyOrigin;
            if (kind == BinFeedback.Correct || kind == BinFeedback.Bonus || kind == BinFeedback.Golden)
            {
                var strength = kind == BinFeedback.Correct ? 1f : 1.25f;
                bodyMotion = StartCoroutine(SquashAndStretch(strength));
                EmitSortBurst(kind);
                ScoreFlyView.PlayFrom(DropPoint, kind);
            }
            else if (kind == BinFeedback.Wrong) bodyMotion = StartCoroutine(UiTween.Shake(DropPoint, 14f, 0.3f));
        }

        public void OnDrop(PointerEventData eventData)
        {
            transform.localScale = Vector3.one;
            var item = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<DraggableItemView>() : null;
            if (item == null || !item.Dragging) return; // OnDrop comes before the card's OnEndDrag

            // The lid stays open while the item goes in, then closes.
            if (lidHinge != null && isActiveAndEnabled) StartCoroutine(HoldLidOpen());
            ItemDropped?.Invoke(this, item);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!eventData.dragging || eventData.pointerDrag == null) return;

            transform.localScale = Vector3.one * hoverScale;
            SetLidOpen(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transform.localScale = Vector3.one;
            if (!receiving) SetLidOpen(false);
            StopHold();
        }

        // D64: holding a full bin (mouse button or finger down on it) starts emptying it; D89: a contaminated one, cleaning it.
        bool Holdable => full || contaminated;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!Holdable || eventData.dragging) return;
            holding = true;
            holdTime = 0f;
            if (holdRing != null)
            {
                holdRing.fillAmount = 0f;
                holdRing.gameObject.SetActive(true);
            }
        }

        public void OnPointerUp(PointerEventData eventData) => StopHold();

        void StopHold()
        {
            holding = false;
            if (holdRing != null) holdRing.gameObject.SetActive(false);
        }

        // D88: the label on the 3D bin's front (<NAME>_Logo in the FBX, a child of <NAME>_Label) shows the picture of
        // PlayFieldConfig → Bin Label Style. Called every frame, so a change in the Configuration window shows at once; it only writes
        // when the label style or the toon style differs (or after a model swap, force). The picture goes in through a MaterialPropertyBlock on
        // the label's renderer, so it survives the stage swapping the bin's materials for toon copies (D60) and no
        // material is copied. Marker Sticker is the model's own picture, so its block carries no picture. With Crisp Bin
        // Labels on (3 Dec 2026) the block also sets _RecreoCrisp, so the pixel look draws the label smoothly.
        void ApplyLabel(bool force)
        {
            if (slot == null || stage == null || stage.Config == null) return;
            var style = stage.Config.BinLabelStyle;
            // The toon style matters too: a third-party one reads the picture from its own texture slots.
            var toonIndex = stage.Effects != null ? stage.Effects.SelectedStyleIndex : 0;
            var crisp = stage.Config.CrispBinLabels;
            if (!force && labelApplied == style && labelToonApplied == toonIndex && labelCrispApplied == crisp) return;
            labelApplied = style;
            labelToonApplied = toonIndex;
            labelCrispApplied = crisp;

            var part = slot.FindPart("Logo");
            if (part == null) return;
            var picture = style == BinLabelStyle.StencilSpray ? stencilLabel : null;
            if (labelBlock == null) labelBlock = new MaterialPropertyBlock();
            labelBlock.Clear();
            // Crisp Bin Labels (3 Dec 2026): the Recreo toon shaders mark the label so the pixel look draws it smoothly.
            if (crisp) labelBlock.SetFloat(CrispId, 1f);
            if (picture != null)
            {
                labelBlock.SetTexture(BaseMapId, picture);
                labelBlock.SetTexture(MainTexId, picture);
                // A third-party toon style reads the picture from its own texture slots (D60).
                var toon = stage.Effects != null ? stage.Effects.SelectedStyle : null;
                if (toon != null)
                    foreach (var name in toon.TextureProperties) labelBlock.SetTexture(name, picture);
            }
            foreach (var r in part.GetComponentsInChildren<Renderer>(true))
                r.SetPropertyBlock(picture != null || crisp ? labelBlock : null);
        }

        static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
        static readonly int MainTexId = Shader.PropertyToID("_MainTex");
        static readonly int CrispId = Shader.PropertyToID("_RecreoCrisp");

        void Update()
        {
            ApplyLabel(false);
            if (fullTag != null && Holdable)
            {
                tagTime += Time.unscaledDeltaTime;
                var k = UiTween.Reduced ? 0f : Mathf.Sin(tagTime * Mathf.PI * 2f / 0.8f);
                var tagRt = fullTagChip != null ? fullTagChip : fullTag.rectTransform;
                tagRt.localScale = Vector3.one * (1f + 0.06f * k);
            }
            if (!holding) return;
            if (!Holdable || Time.timeScale <= 0f)
            {
                StopHold();
                return;
            }
            holdTime += Time.unscaledDeltaTime;
            if (holdRing != null) holdRing.fillAmount = Mathf.Clamp01(holdTime / Mathf.Max(0.05f, holdSeconds));
            if (holdTime < holdSeconds) return;
            StopHold();
            HoldCompleted?.Invoke(this);
        }

        /// The models this bin shows as it fills (D64): its dirty and full versions, when the art exists (null = keep the
        /// clean one). Set by Bins from the CategoryCatalog.
        public void SetVariants(GameObject dirty, GameObject fullVersion)
        {
            dirtyModel = dirty;
            fullModel = fullVersion;
        }

        /// How full the bin is (D64): 0 to 1, and whether it is full. Until the dirty and full models exist the 3D bin
        /// is tinted towards the dirt colour as it fills; when full, the tag shows and a hold empties it.
        public void ShowFill(float fullness, bool isFull, string tagText, PlayFieldConfig look)
        {
            full = isFull;
            fullTagText = tagText;
            holdSeconds = look.EmptyHoldSeconds;
            if (!Holdable) StopHold();
            UpdateTag();

            // A dirty or full model, if the art exists; otherwise the placeholder tint.
            var wanted = full && fullModel != null ? fullModel
                : fullness >= look.DirtyModelFrom && dirtyModel != null ? dirtyModel
                : cleanModel;
            if (slot != null && wanted != null && wanted != shownModel)
            {
                stage.SwapModel(slot, wanted);
                shownModel = wanted;
                lidHinge = slot.FindPart("LidHinge");
                if (lidHinge != null) lidClosed = lidHinge.localRotation;
                lidOpenAmount = 0f;
                ApplyLabel(true); // the new model has its own label face (D88)
            }
            var hasArt = shownModel != null && shownModel != cleanModel;
            fillTint = hasArt ? Color.white : Color.Lerp(Color.white, look.DirtColor, Mathf.Clamp01(fullness) * look.MaxDirt);
            tintLook = look;
            ApplyTint();
        }

        /// D89: how dirty the bin is from wrong sorts (0 to 1, a step per wrong sort) and whether it is contaminated. The
        /// dirt tints the 3D bin towards the grime colour (on top of the fill's models, which mean how full it is); a
        /// contaminated bin also glows murky and shows its tag ("Contaminated! Hold to clean", which wins over "Full!") until
        /// it is held and cleaned.
        public void ShowContamination(float dirtiness, bool isContaminated, string tagText, PlayFieldConfig look)
        {
            dirt = Mathf.Clamp01(dirtiness);
            contaminated = isContaminated;
            contaminatedTagText = tagText;
            holdSeconds = look.EmptyHoldSeconds;
            tintLook = look;
            if (!Holdable) StopHold();
            UpdateTag();
            ApplyTint();
            if (glow != null) glow.SetContaminated(contaminated);
        }

        /// Hides the full/contaminated prompt badge and any floating toast while an overlay (Empty/Clean chalkboard) is open.
        public void SetPromptsSuppressed(bool suppressed)
        {
            promptsSuppressed = suppressed;
            if (suppressed)
            {
                if (floating != null) { StopCoroutine(floating); floating = null; }
                if (floatGroup != null) floatGroup.alpha = 0f;
                else if (floatLabel != null) floatLabel.alpha = 0f;
            }
            UpdateTag();
        }

        // One tag above the bin: contaminated wins over full (D89; one hold cleans and empties it).
        void UpdateTag()
        {
            if (fullTag == null) return;
            var show = Holdable && !promptsSuppressed;
            fullTag.text = contaminated ? contaminatedTagText : fullTagText;
            if (fullTagChip != null)
            {
                fullTagChip.gameObject.SetActive(show);
                fullTag.gameObject.SetActive(show);
                if (fullTagChipImage != null)
                    fullTagChipImage.color = contaminated ? new Color(0.32f, 0.08f, 0.07f, 0.93f) : new Color(0.14f, 0.10f, 0.07f, 0.90f);
                fullTag.color = contaminated ? new Color(1f, 0.93f, 0.90f, 1f) : new Color(1f, 0.96f, 0.84f, 1f);
                if (!show) fullTagChip.localScale = Vector3.one;
                return;
            }
            fullTag.gameObject.SetActive(show);
            if (!show) fullTag.rectTransform.localScale = Vector3.one;
        }

        // The fill's placeholder tint (D64) times the grime of wrong sorts (D89).
        void ApplyTint()
        {
            if (model == null) return;
            var grime = tintLook != null ? Color.Lerp(Color.white, tintLook.GrimeColor, dirt * tintLook.MaxGrime) : Color.white;
            model.color = fillTint * grime;
        }

        /// The bin was emptied (D64): a sparkle and a bounce.
        public void PlayEmptied()
        {
            if (!isActiveAndEnabled) return;
            if (emptiedBurst != null && !UiTween.Reduced)
            {
                if (hasBurstDefaults)
                {
                    var main = emptiedBurst.main;
                    main.startColor = defaultBurstColor;
                    var emission = emptiedBurst.emission;
                    if (emission.burstCount > 0)
                    {
                        var burst = emission.GetBurst(0);
                        burst.count = defaultBurstCount;
                        emission.SetBurst(0, burst);
                    }
                }
                emptiedBurst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                emptiedBurst.Play(true);
            }
            if (bodyMotion != null) StopCoroutine(bodyMotion);
            DropPoint.localScale = Vector3.one;
            DropPoint.anchoredPosition = bodyOrigin;
            bodyMotion = StartCoroutine(SquashAndStretch(1.1f));
        }

        // D110: grounded squash-and-stretch gulp on correct sort / empty (bottom stays planted while the body squashes
        // wide then stretches up and settles). Instant rest when Reduce animations is on.
        IEnumerator SquashAndStretch(float strength)
        {
            var halfH = DropPoint.rect.height * 0.35f;
            yield return UiTween.Run(0.32f, false, Ease.Linear, k =>
            {
                var s = TactileMotion.SquashScale(k, strength);
                DropPoint.localScale = new Vector3(s.x, s.y, 1f);
                DropPoint.anchoredPosition = bodyOrigin + new Vector2(0f, (s.y - 1f) * halfH);
            });
            DropPoint.localScale = Vector3.one;
            DropPoint.anchoredPosition = bodyOrigin;
            bodyMotion = null;
        }

        // D110: colour-matched sparkle burst above the bin lid when an item is sorted right (uses Play so UIParticle renders).
        void EmitSortBurst(BinFeedback kind)
        {
            if (emptiedBurst == null || UiTween.Reduced) return;
            var count = kind == BinFeedback.Golden ? 18 : kind == BinFeedback.Bonus ? 14 : 10;
            var tint = kind == BinFeedback.Golden
                ? goldenColor
                : Color.Lerp(Color, Color.white, 0.5f);
            var main = emptiedBurst.main;
            main.startColor = new ParticleSystem.MinMaxGradient(tint);
            var emission = emptiedBurst.emission;
            if (emission.burstCount > 0)
            {
                var burst = emission.GetBurst(0);
                burst.count = count;
                emission.SetBurst(0, burst);
            }
            emptiedBurst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            emptiedBurst.Play(true);
        }

        void ApplyLid(float amount)
        {
            lidOpenAmount = amount;
            if (lidHinge == null) return;
            var config = stage.Config;
            lidHinge.localRotation = lidClosed * Quaternion.AngleAxis(config.LidOpenDegrees * amount, config.LidAxis);
        }

        IEnumerator HoldLidOpen()
        {
            receiving = true;
            SetLidOpen(true);
            for (var t = 0f; t < stage.Config.LidHoldSeconds; t += Time.deltaTime) yield return null;
            receiving = false;
            SetLidOpen(false);
        }

        IEnumerator Float(float duration)
        {
            var rt = floatGroup != null ? (RectTransform)floatGroup.transform : floatLabel.rectTransform;
            var holdRatio = duration > floatSeconds ? 0.72f : 0.6f;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                var k = t / duration;
                var origin = Holdable ? floatStart + new Vector2(0f, 155f) : floatStart;
                // With Reduce animations the text stays put and only fades (D37).
                rt.anchoredPosition = origin + new Vector2(0f, UiTween.Reduced ? 0f : floatRise * k);
                var alpha = k < holdRatio ? 1f : 1f - (k - holdRatio) / (1f - holdRatio);
                if (floatGroup != null) floatGroup.alpha = alpha;
                else floatLabel.alpha = alpha;
                yield return null;
            }
            if (floatGroup != null) floatGroup.alpha = 0f;
            else floatLabel.alpha = 0f;
            rt.anchoredPosition = floatStart;
            floating = null;
        }
    }
}
