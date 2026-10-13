using System.Collections;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The waste item card the player drags. It only moves; whether a drop is
    /// correct is decided elsewhere, which then calls ReturnHome or AcceptInto.
    [RequireComponent(typeof(CanvasGroup))]
    public class DraggableItemView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] Image icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] float dragScale = 1.1f;
        [SerializeField] float returnSeconds = 0.2f;
        [SerializeField] float acceptSeconds = 0.25f;

        RectTransform rect;
        CanvasGroup group;
        Canvas canvas;
        Sprite placeholderIcon;
        Vector2 homePosition;
        bool interactable = true;
        bool dragging;
        bool dropHandled;
        Coroutine motion;

        void Awake()
        {
            rect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            placeholderIcon = icon.sprite;
            homePosition = rect.anchoredPosition;
        }

        public void Show(string displayName, Sprite sprite)
        {
            gameObject.SetActive(true);
            StopMotion();
            nameLabel.text = displayName;
            icon.sprite = sprite != null ? sprite : placeholderIcon;
            rect.anchoredPosition = homePosition;
            motion = StartCoroutine(UiTween.Scale(rect, 0.6f, 1f, 0.2f));
        }

        public void SetInteractable(bool value)
        {
            interactable = value;
            group.blocksRaycasts = value && !dragging;
        }

        /// Wrong bin, or a drop that missed every bin: glide back to the start.
        public void ReturnHome()
        {
            dropHandled = true;
            StopMotion();
            rect.localScale = Vector3.one;
            motion = StartCoroutine(UiTween.Move(rect, rect.anchoredPosition, homePosition, returnSeconds));
        }

        /// Correct bin: shrink into the bin, then hide.
        public void AcceptInto(RectTransform bin)
        {
            dropHandled = true;
            StopMotion();
            motion = StartCoroutine(AcceptRoutine(bin));
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!interactable) return;

            StopMotion();
            dragging = true;
            dropHandled = false;
            group.blocksRaycasts = false; // let the bins underneath receive the drop
            rect.localScale = Vector3.one * dragScale;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            dragging = false;
            group.blocksRaycasts = interactable;
            if (!dropHandled) ReturnHome();
        }

        IEnumerator AcceptRoutine(RectTransform bin)
        {
            var parent = (RectTransform)rect.parent;
            Vector2 target = parent.InverseTransformPoint(bin.position);
            yield return UiTween.MoveAndScale(rect, target, 0.3f, acceptSeconds);
            motion = null;
            gameObject.SetActive(false);
        }

        void StopMotion()
        {
            if (motion != null) StopCoroutine(motion);
            motion = null;
        }
    }
}
