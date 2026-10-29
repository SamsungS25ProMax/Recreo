using Recreo.Core;
using UnityEngine;

namespace Recreo.Common
{
    /// Opens and closes a pop-up panel (mode choice, pause, results, confirmation) with a short animation (D37):
    /// the dark layer fades in while the card grows from 90 % with a springy ease; closing plays the reverse,
    /// faster. Uses real time, so it also works in the pause menu. Put it on the panel's root object, next to a
    /// CanvasGroup; the card is the child that holds the content.
    [RequireComponent(typeof(CanvasGroup))]
    public class PopupPanel : MonoBehaviour
    {
        [Tooltip("The panel's content (the white card). It grows into place; the rest only fades.")]
        [SerializeField] RectTransform card;
        [SerializeField, Min(0f)] float showSeconds = 0.25f;
        [SerializeField, Min(0f)] float hideSeconds = 0.15f;
        [SerializeField, Range(0.5f, 1f)] float startScale = 0.9f;

        CanvasGroup group;
        Coroutine routine;
        bool shown;

        CanvasGroup Group
        {
            get
            {
                if (group == null) group = GetComponent<CanvasGroup>();
                return group;
            }
        }

        /// Opens or closes a panel: animated if it has a PopupPanel, otherwise simply switched on or off.
        public static void SetOpen(GameObject panel, bool open)
        {
            var popup = panel.GetComponent<PopupPanel>();
            if (popup == null) panel.SetActive(open);
            else if (open) popup.Show();
            else popup.Hide();
        }

        public void Show()
        {
            gameObject.SetActive(true);
            Stop();
            shown = true;
            Group.blocksRaycasts = true;
            Group.interactable = true;
            routine = StartCoroutine(Animate(1f, showSeconds, Ease.OutBack, false));
        }

        /// Closes the panel. Clicks pass through at once; the panel switches itself off when the animation ends.
        /// A panel that was never opened (or is already hidden) closes instantly.
        public void Hide()
        {
            Stop();
            if (!shown || !isActiveAndEnabled)
            {
                shown = false;
                gameObject.SetActive(false);
                return;
            }

            shown = false;
            Group.blocksRaycasts = false;
            Group.interactable = false;
            routine = StartCoroutine(Animate(0f, hideSeconds, Ease.InCubic, true));
        }

        void OnDisable()
        {
            routine = null;
            shown = false;
        }

        void Stop()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
        }

        System.Collections.IEnumerator Animate(float to, float seconds, System.Func<float, float> ease, bool deactivate)
        {
            var fromAlpha = to > 0f ? 0f : Group.alpha;
            var fromScale = to > 0f ? startScale : (card != null ? card.localScale.x : 1f);
            var toScale = to > 0f ? 1f : startScale;
            Group.alpha = fromAlpha;

            yield return UiTween.Run(seconds, true, Ease.Linear, k =>
            {
                Group.alpha = Mathf.Lerp(fromAlpha, to, Ease.OutCubic(k));
                if (card != null) card.localScale = Vector3.one * Mathf.LerpUnclamped(fromScale, toScale, ease(k));
            });

            routine = null;
            if (deactivate)
            {
                if (card != null) card.localScale = Vector3.one;
                gameObject.SetActive(false);
            }
        }
    }
}
