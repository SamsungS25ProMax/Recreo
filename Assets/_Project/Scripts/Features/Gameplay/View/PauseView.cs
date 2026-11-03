using System;
using Recreo.Common;
using Recreo.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The pause menu: Resume, Restart, Settings and End game on the main card (End game was Menu until D49); Settings
    /// swaps it for a settings card (the volume sliders) with a Back button. Animates in real time, so it moves while
    /// the game is paused (D37).
    public class PauseView : MonoBehaviour
    {
        [SerializeField] Button resumeButton;
        [SerializeField] Button restartButton;
        [SerializeField] Button settingsButton;
        [Tooltip("Ends the level or the Challenge run and shows its end card (D49).")]
        [FormerlySerializedAs("menuButton")]
        [SerializeField] Button endButton;

        [Header("Settings card")]
        [SerializeField] RectTransform mainCard;
        [SerializeField] RectTransform settingsCard;
        [SerializeField] Button settingsBackButton;
        [SerializeField, Min(0f)] float swapSeconds = 0.2f;

        Coroutine swap;

        public event Action ResumeClicked;
        public event Action RestartClicked;
        public event Action SettingsClicked;
        public event Action SettingsBackClicked;
        public event Action EndClicked;

        void Awake()
        {
            resumeButton.onClick.AddListener(() => ResumeClicked?.Invoke());
            restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            settingsBackButton.onClick.AddListener(() => SettingsBackClicked?.Invoke());
            endButton.onClick.AddListener(() => EndClicked?.Invoke());
        }

        /// Opens on the main card.
        public void Show()
        {
            PopupPanel.SetOpen(gameObject, true);
            SetCard(false, false);
        }

        public void Hide() => PopupPanel.SetOpen(gameObject, false);

        /// Swaps between the main card and the settings card; the new one grows in quickly.
        public void ShowSettings(bool visible) => SetCard(visible, true);

        void SetCard(bool settings, bool animate)
        {
            mainCard.gameObject.SetActive(!settings);
            settingsCard.gameObject.SetActive(settings);
            var shown = settings ? settingsCard : mainCard;

            if (swap != null) StopCoroutine(swap);
            swap = null;
            shown.localScale = Vector3.one;
            if (!animate || !isActiveAndEnabled) return;

            swap = StartCoroutine(UiTween.Run(swapSeconds, true, Ease.OutBack,
                k => shown.localScale = Vector3.one * Mathf.LerpUnclamped(0.92f, 1f, k)));
        }
    }
}
