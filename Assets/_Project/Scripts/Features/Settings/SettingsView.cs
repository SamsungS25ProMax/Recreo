using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Settings
{
    /// Settings screen: language choice, Reduce animations (D37), Reset progress and Clear leaderboard (D41). The last
    /// two share one confirmation panel; the controller sets its message.
    public class SettingsView : MonoBehaviour
    {
        [Header("Language")]
        [SerializeField] Button malayButton;
        [SerializeField] Button englishButton;
        [SerializeField] Color selectedColor = new(1f, 0.72f, 0.01f);
        [SerializeField] Color unselectedColor = new(0.85f, 0.87f, 0.89f);
        [Tooltip("The buttons' labels (D72): the chosen language's label is light on its dark box, the other dark.")]
        [SerializeField] TMP_Text malayLabel;
        [SerializeField] TMP_Text englishLabel;
        [SerializeField] Color selectedLabelColor = new(0.965f, 0.922f, 0.839f); // V's cream, F6EBD6
        [SerializeField] Color unselectedLabelColor = new(0.165f, 0.114f, 0.067f); // V's ink, 2A1D11

        [Header("Reduce animations (D37)")]
        [Tooltip("The checkbox; ticked = Reduce animations on.")]
        [SerializeField] Toggle reduceMotionToggle;

        [Header("Reset progress")]
        [SerializeField] Button resetButton;
        [SerializeField] Button clearLeaderboardButton;
        [SerializeField] GameObject confirmPanel;
        [Tooltip("The confirmation's question; set from code because it differs for Reset and Clear leaderboard.")]
        [SerializeField] TMP_Text confirmMessage;
        [SerializeField] Button confirmButton;
        [SerializeField] Button cancelButton;
        [SerializeField] TMP_Text statusLabel;

        [SerializeField] Button backButton;

        public event Action<string> LanguageChosen;
        /// The player ticked (true) or cleared (false) the Reduce animations checkbox.
        public event Action<bool> ReduceMotionChanged;
        public event Action ResetClicked;
        public event Action ClearLeaderboardClicked;
        public event Action ConfirmClicked;
        public event Action CancelClicked;
        public event Action BackClicked;

        void Awake()
        {
            malayButton.onClick.AddListener(() => LanguageChosen?.Invoke("ms"));
            englishButton.onClick.AddListener(() => LanguageChosen?.Invoke("en"));
            reduceMotionToggle.onValueChanged.AddListener(on => ReduceMotionChanged?.Invoke(on));
            resetButton.onClick.AddListener(() => ResetClicked?.Invoke());
            clearLeaderboardButton.onClick.AddListener(() => ClearLeaderboardClicked?.Invoke());
            confirmButton.onClick.AddListener(() => ConfirmClicked?.Invoke());
            cancelButton.onClick.AddListener(() => CancelClicked?.Invoke());
            backButton.onClick.AddListener(() => BackClicked?.Invoke());
        }

        public void ShowLanguage(string language)
        {
            malayButton.image.color = language == "ms" ? selectedColor : unselectedColor;
            englishButton.image.color = language == "en" ? selectedColor : unselectedColor;
            if (malayLabel != null) malayLabel.color = language == "ms" ? selectedLabelColor : unselectedLabelColor;
            if (englishLabel != null) englishLabel.color = language == "en" ? selectedLabelColor : unselectedLabelColor;
        }

        /// Ticks or clears the Reduce animations checkbox without reporting it as the player's change.
        public void ShowReduceMotion(bool on) => reduceMotionToggle.SetIsOnWithoutNotify(on);

        /// Opens the confirmation with this question.
        public void ShowConfirm(string message)
        {
            confirmMessage.text = message;
            PopupPanel.SetOpen(confirmPanel, true);
        }

        public void HideConfirm() => PopupPanel.SetOpen(confirmPanel, false);

        public void ShowStatus(string text)
        {
            statusLabel.text = text;
            statusLabel.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }
    }
}
