using System;
using System.Collections;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// Correct / Incorrect popup (storyboard Scenes 4 and 5). Closes itself and raises Hidden.
    /// Shown and hidden through a CanvasGroup so its timer coroutine is never cut off.
    [RequireComponent(typeof(CanvasGroup))]
    public class FeedbackView : MonoBehaviour
    {
        [SerializeField] RectTransform card;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text detailLabel;
        [SerializeField] Sprite correctIcon;
        [SerializeField] Sprite incorrectIcon;
        [SerializeField] Color correctColor = new(0.26f, 0.63f, 0.28f);
        [SerializeField] Color incorrectColor = new(0.86f, 0.26f, 0.21f);
        [SerializeField] float displaySeconds = 1.5f;

        CanvasGroup group;
        Coroutine routine;

        public event Action Hidden;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            SetVisible(false);
        }

        public void ShowCorrect(string title, string detail) => Show(correctIcon, correctColor, title, detail, false);

        public void ShowIncorrect(string title, string detail) => Show(incorrectIcon, incorrectColor, title, detail, true);

        public void HideImmediate()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            SetVisible(false);
        }

        void Show(Sprite sprite, Color color, string title, string detail, bool shake)
        {
            if (routine != null) StopCoroutine(routine);

            icon.sprite = sprite;
            icon.color = color;
            titleLabel.text = title;
            titleLabel.color = color;
            detailLabel.text = detail;
            SetVisible(true);
            routine = StartCoroutine(Run(shake));
        }

        IEnumerator Run(bool shake)
        {
            yield return UiTween.Scale(card, 0.6f, 1f, 0.2f);
            if (shake) yield return UiTween.Shake(card, 18f, 0.3f);
            yield return new WaitForSeconds(displaySeconds);

            routine = null;
            SetVisible(false);
            Hidden?.Invoke();
        }

        void SetVisible(bool visible)
        {
            group.alpha = visible ? 1f : 0f;
            group.blocksRaycasts = visible;
            group.interactable = visible;
        }
    }
}
