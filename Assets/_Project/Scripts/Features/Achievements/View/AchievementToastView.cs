using System;
using System.Collections;
using Recreo.Common;
using TMPro;
using UnityEngine;

namespace Recreo.Achievements
{
    /// Small "Achievement unlocked!" pop-up that slides in at the top of the screen.
    /// Uses real time, so it still works while the game is paused.
    [RequireComponent(typeof(CanvasGroup))]
    public class AchievementToastView : MonoBehaviour
    {
        [SerializeField] RectTransform panel;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] float shownY = -40f;
        [SerializeField] float hiddenY = 160f;
        [SerializeField] float slideSeconds = 0.25f;
        [SerializeField] float showSeconds = 2.5f;

        CanvasGroup group;

        public event Action Hidden;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }

        public void Show(string title, string achievementName)
        {
            titleLabel.text = title;
            nameLabel.text = achievementName;
            StopAllCoroutines();
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            var hidden = new Vector2(panel.anchoredPosition.x, hiddenY);
            var shown = new Vector2(panel.anchoredPosition.x, shownY);
            group.alpha = 1f;
            yield return UiTween.MoveUnscaled(panel, hidden, shown, slideSeconds);
            yield return new WaitForSecondsRealtime(showSeconds);
            yield return UiTween.MoveUnscaled(panel, shown, hidden, slideSeconds);
            group.alpha = 0f;
            Hidden?.Invoke();
        }
    }
}
