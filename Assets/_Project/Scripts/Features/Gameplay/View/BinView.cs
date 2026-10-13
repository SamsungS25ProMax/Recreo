using System;
using Recreo.Common;
using Recreo.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// A labelled bin. Reports drops; does not judge them.
    public class BinView : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] WasteCategory category;
        [SerializeField] Image body;
        [SerializeField] TMP_Text label;
        [SerializeField] Image highlight;
        [SerializeField] float hoverScale = 1.08f;

        Coroutine pulse;

        public event Action<BinView> ItemDropped;

        public WasteCategory Category => category;
        public RectTransform DropPoint => (RectTransform)body.transform;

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

        public void OnDrop(PointerEventData eventData)
        {
            transform.localScale = Vector3.one;
            if (eventData.pointerDrag == null) return;

            ItemDropped?.Invoke(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.dragging && eventData.pointerDrag != null) transform.localScale = Vector3.one * hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData) => transform.localScale = Vector3.one;
    }
}
