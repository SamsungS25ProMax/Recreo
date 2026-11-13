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
    public enum BinFeedback { Correct, Wrong, Missed, Bonus, Golden }

    /// A labelled bin. Reports which item was dropped on it; does not judge the drop. Shows small feedback
    /// above itself instead of a full-screen popup, so play never stops (D30): "+10" with a bounce, "Salah"
    /// with a shake, or "Terlepas" for a missed item flying in. Since v1.5 (D48) it shows the developer's 3D bin
    /// from the scene's ModelStage, under the game's own name tag, and its lid opens while an item is dragged over it
    /// and closes when the item is dragged away or has gone in. Without a stage it shows the flat coloured sprite.
    public class BinView : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerUpHandler
    {
        [SerializeField] WasteCategory category;
        [SerializeField] Image body;
        [SerializeField] TMP_Text label;
        [SerializeField] Image highlight;
        [SerializeField] float hoverScale = 1.08f;

        [Header("Feedback above the bin (D30)")]
        [SerializeField] TMP_Text floatLabel;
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

        [Header("Full bins (D64)")]
        [Tooltip("\"Full! Hold to empty\" above the bin while it is full. Optional.")]
        [SerializeField] TMP_Text fullTag;
        [Tooltip("A ring that fills while the player holds a full bin (an Image set to Filled, Radial 360). Optional.")]
        [SerializeField] Image holdRing;
        [Tooltip("A sparkle burst when the bin is emptied (a ParticleSystem under a UIParticle). Optional.")]
        [SerializeField] ParticleSystem emptiedBurst;

        [Header("Logo and name (D67)")]
        [Tooltip("The bin's picture logo, a big sticker on its front (Body/Logo). Its picture comes from the CategoryCatalog (Bin Logo); its size and place from the stage's PlayFieldConfig → Bin logo and name. Optional.")]
        [SerializeField] Image logo;
        [Tooltip("The white tag with the bin's name (NameTag). Shown only with PlayFieldConfig → Bin Name Tags on. Optional.")]
        [SerializeField] RectTransform nameTag;

        Transform modelLogo;
        Coroutine pulse;
        Coroutine floating;
        Coroutine bodyMotion;
        Coroutine lidMotion;
        Vector2 floatStart;
        ModelSlot slot;
        Transform lidHinge;
        Quaternion lidClosed;
        float lidOpenAmount;
        bool receiving;
        bool full;
        bool holding;
        float holdTime;
        float holdSeconds = 0.5f;
        float tagTime;
        GameObject cleanModel;
        GameObject dirtyModel;
        GameObject fullModel;
        GameObject shownModel;

        public event Action<BinView, DraggableItemView> ItemDropped;
        /// The player held this full bin long enough to start emptying it (D64).
        public event Action<BinView> HoldCompleted;

        public WasteCategory Category => category;
        public RectTransform DropPoint => (RectTransform)body.transform;

        void Awake()
        {
            if (model != null) model.gameObject.SetActive(false);
            if (fullTag != null) fullTag.gameObject.SetActive(false);
            if (holdRing != null) holdRing.gameObject.SetActive(false);
            if (floatLabel == null) return;
            floatStart = floatLabel.rectTransform.anchoredPosition;
            floatLabel.alpha = 0f;
        }

        /// binModel: the 3D bin for this category (CategoryCatalog); picture: its still picture. Without a stage or a
        /// model the body shows the picture, or without one the flat sprite in the bin's colour. With a rig (8 Nov 2026)
        /// the stage adopts the scene's saved rig, whose model is already this bin's; otherwise it makes a slot.
        /// logoSprite (D67): the bin's picture logo for the sticker on its front; without one, or without 3D, no sticker.
        public void Setup(string displayName, Color color, GameObject binModel = null, Sprite picture = null, Sprite logoSprite = null)
        {
            label.text = displayName;
            if (logo != null && logoSprite != null) logo.sprite = logoSprite;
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
                modelLogo = FindModelLabel();
            }
            if (model != null) model.gameObject.SetActive(in3D);
            ApplyLogoLayout();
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
                    BinFeedback.Wrong => wrongColor,
                    BinFeedback.Missed => missedColor,
                    BinFeedback.Golden => goldenColor,
                    _ => correctColor
                };
                var big = kind == BinFeedback.Bonus || kind == BinFeedback.Golden;
                floatLabel.rectTransform.localScale = Vector3.one * (big ? bonusTextScale : 1f);
                floating = StartCoroutine(Float());
            }

            if (bodyMotion != null) StopCoroutine(bodyMotion);
            DropPoint.localScale = Vector3.one;
            if (kind == BinFeedback.Correct || kind == BinFeedback.Bonus || kind == BinFeedback.Golden)
                bodyMotion = StartCoroutine(UiTween.Scale(DropPoint, 1.15f, 1f, 0.3f));
            else if (kind == BinFeedback.Wrong) bodyMotion = StartCoroutine(UiTween.Shake(DropPoint, 14f, 0.3f));
        }

        public void OnDrop(PointerEventData eventData)
        {
            transform.localScale = Vector3.one;
            var item = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<DraggableItemView>() : null;
            if (item == null) return;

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

        // D64: holding a full bin (mouse button or finger down on it) starts emptying it.
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!full || eventData.dragging) return;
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

        // The part of the 3D bin that the sticker replaces: the whole label (<NAME>_Label: the panel, with its frame and
        // its small logo as children), so the sticker sits on the plain front of the bin. A model without a label
        // object gives its small logo instead.
        Transform FindModelLabel()
        {
            if (slot == null) return null;
            var part = slot.FindPart("Label");
            if (part == null) part = slot.FindPart("Logo");
            return part;
        }

        // D67: the logo sticker follows PlayFieldConfig → Bin logo and name. Called every frame, so a change in the
        // Sandbox shows at once; it only writes when something differs. The sticker is a white card with the bin's
        // picture and a coloured band (designed in Figma, 13 Nov 2026); the name tag is a child of the sticker, anchored
        // over that band, so it moves and grows with it. With the sticker on, the label on the 3D model is hidden, so
        // the card sits on the plain front of the bin. Without a stage (a flat bin) the prefab's own layout is kept.
        void ApplyLogoLayout()
        {
            var config = stage != null ? stage.Config : null;
            var sticker = (config == null || config.BinLogoSticker) && logo != null && logo.sprite != null;
            if (logo != null)
            {
                if (logo.gameObject.activeSelf != sticker) logo.gameObject.SetActive(sticker);
                if (sticker && config != null)
                {
                    var size = Vector2.one * config.BinLogoSize;
                    var rt = logo.rectTransform;
                    if (rt.sizeDelta != size) rt.sizeDelta = size;
                    if (rt.anchoredPosition != config.BinLogoOffset) rt.anchoredPosition = config.BinLogoOffset;
                }
            }
            if (modelLogo != null && modelLogo.gameObject.activeSelf == sticker) modelLogo.gameObject.SetActive(!sticker);
            if (nameTag != null)
            {
                var named = config == null || config.BinNameTags;
                if (nameTag.gameObject.activeSelf != named) nameTag.gameObject.SetActive(named);
            }
        }

        void Update()
        {
            ApplyLogoLayout();
            if (fullTag != null && full)
            {
                tagTime += Time.unscaledDeltaTime;
                var k = UiTween.Reduced ? 0f : Mathf.Sin(tagTime * Mathf.PI * 2f / 0.8f);
                fullTag.rectTransform.localScale = Vector3.one * (1f + 0.06f * k);
            }
            if (!holding) return;
            if (!full || Time.timeScale <= 0f)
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
            holdSeconds = look.EmptyHoldSeconds;
            if (!full) StopHold();

            if (fullTag != null)
            {
                fullTag.text = tagText;
                fullTag.gameObject.SetActive(full);
                if (!full) fullTag.rectTransform.localScale = Vector3.one;
            }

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
                modelLogo = FindModelLabel(); // the new model has its own label (D67)
                ApplyLogoLayout();
            }
            var hasArt = shownModel != null && shownModel != cleanModel;
            if (model != null)
                model.color = hasArt ? Color.white : Color.Lerp(Color.white, look.DirtColor, Mathf.Clamp01(fullness) * look.MaxDirt);
        }

        /// The bin was emptied (D64): a sparkle and a bounce.
        public void PlayEmptied()
        {
            if (!isActiveAndEnabled) return;
            if (emptiedBurst != null && !UiTween.Reduced) emptiedBurst.Play();
            if (bodyMotion != null) StopCoroutine(bodyMotion);
            DropPoint.localScale = Vector3.one;
            bodyMotion = StartCoroutine(UiTween.Scale(DropPoint, 1.12f, 1f, 0.35f));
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

        IEnumerator Float()
        {
            var rt = floatLabel.rectTransform;
            for (var t = 0f; t < floatSeconds; t += Time.deltaTime)
            {
                var k = t / floatSeconds;
                // With Reduce animations the text stays put and only fades (D37).
                rt.anchoredPosition = floatStart + new Vector2(0f, UiTween.Reduced ? 0f : floatRise * k);
                floatLabel.alpha = k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;
                yield return null;
            }
            floatLabel.alpha = 0f;
            rt.anchoredPosition = floatStart;
            floating = null;
        }
    }
}
