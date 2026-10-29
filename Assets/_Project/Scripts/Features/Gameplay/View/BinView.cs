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
    /// with a shake, or "Terlepas" for a missed item flying in. Since v1.4 a small meter on the can shows this bin's
    /// own contamination rate during play (D39); it stays hidden until the first drop into the bin.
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

        [Header("Contamination meter (D39)")]
        [Tooltip("The meter's root (hidden until the first drop). Leave empty for no meter.")]
        [SerializeField] CanvasGroup meter;
        [Tooltip("The coloured bar inside the meter's track; its width shows the rate.")]
        [SerializeField] RectTransform meterFill;
        [SerializeField] Image meterFillImage;
        [SerializeField] TMP_Text meterLabel;
        [SerializeField] Color meterCleanColor = new(0.25f, 0.64f, 0.30f);
        [SerializeField] Color meterDirtyColor = new(0.86f, 0.26f, 0.21f);
        [SerializeField, Min(0f)] float meterSeconds = 0.2f;

        Coroutine pulse;
        Coroutine floating;
        Coroutine bodyMotion;
        Coroutine meterMotion;
        Vector2 floatStart;
        float meterRate;
        float meterTrackWidth;

        public event Action<BinView, DraggableItemView> ItemDropped;

        public WasteCategory Category => category;
        public RectTransform DropPoint => (RectTransform)body.transform;

        void Awake()
        {
            if (meter != null)
            {
                meterTrackWidth = ((RectTransform)meterFill.parent).rect.width;
                HideMeter();
            }

            if (floatLabel == null) return;
            floatStart = floatLabel.rectTransform.anchoredPosition;
            floatLabel.alpha = 0f;
        }

        public void Setup(string displayName, Color color)
        {
            label.text = displayName;
            body.color = color;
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

        /// Shows this bin's contamination rate (0–1) and its text (e.g. "33%"). The bar slides to the new value over
        /// meterSeconds of game time, so it moves together with the bounce or shake and freezes on pause.
        public void ShowContamination(float rate, string text)
        {
            if (meter == null) return;

            meterLabel.text = text;
            var from = meter.alpha > 0f ? meterRate : 0f;
            meterRate = Mathf.Clamp01(rate);
            meter.alpha = 1f;

            if (meterMotion != null) StopCoroutine(meterMotion);
            meterMotion = null;
            if (!isActiveAndEnabled)
            {
                SetMeterFill(meterRate);
                return;
            }
            var to = meterRate;
            meterMotion = StartCoroutine(UiTween.Run(meterSeconds, false, Ease.OutCubic,
                k => SetMeterFill(Mathf.Lerp(from, to, k))));
        }

        /// Hides the meter and empties it (start of a level, a retry or a Challenge run).
        public void HideMeter()
        {
            if (meter == null) return;

            if (meterMotion != null) StopCoroutine(meterMotion);
            meterMotion = null;
            meterRate = 0f;
            meter.alpha = 0f;
            SetMeterFill(0f);
        }

        void SetMeterFill(float rate)
        {
            meterFill.sizeDelta = new Vector2(meterTrackWidth * rate, meterFill.sizeDelta.y);
            meterFillImage.color = Color.Lerp(meterCleanColor, meterDirtyColor, rate);
        }

        public void OnDrop(PointerEventData eventData)
        {
            transform.localScale = Vector3.one;
            var item = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<DraggableItemView>() : null;
            if (item == null) return;

            ItemDropped?.Invoke(this, item);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.dragging && eventData.pointerDrag != null) transform.localScale = Vector3.one * hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData) => transform.localScale = Vector3.one;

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
