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
    public class BinView : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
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
        [Tooltip("Shows the 3D bin's render texture, inside the body. Its size, and the lid's angle and timing, come from the stage's PlayFieldConfig.")]
        [SerializeField] RawImage model;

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

        public event Action<BinView, DraggableItemView> ItemDropped;

        public WasteCategory Category => category;
        public RectTransform DropPoint => (RectTransform)body.transform;

        void Awake()
        {
            if (model != null) model.gameObject.SetActive(false);
            if (floatLabel == null) return;
            floatStart = floatLabel.rectTransform.anchoredPosition;
            floatLabel.alpha = 0f;
        }

        /// binModel: the 3D bin for this category (CategoryCatalog); picture: its still picture. Without a stage or a
        /// model the body shows the picture, or without one the flat sprite in the bin's colour.
        public void Setup(string displayName, Color color, GameObject binModel = null, Sprite picture = null)
        {
            label.text = displayName;
            var in3D = stage != null && binModel != null && model != null;
            if (in3D && slot == null)
            {
                slot = stage.RentBin(binModel);
                model.texture = slot.Texture;
                model.rectTransform.sizeDelta = stage.Config.BinSize;
                lidHinge = slot.FindPart("LidHinge");
                if (lidHinge != null) lidClosed = lidHinge.localRotation;
            }
            if (model != null) model.gameObject.SetActive(in3D);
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

            highlight.gameObject.SetActive(on);
            if (on && isActiveAndEnabled) pulse = StartCoroutine(UiTween.PulseAlpha(highlight, 0.3f, 1f, 0.8f));
        }

        public void ShowFeedback(string text, BinFeedback kind)
        {
            if (!isActiveAndEnabled) return;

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
