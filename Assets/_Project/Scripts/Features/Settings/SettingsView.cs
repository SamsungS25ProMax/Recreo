using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Settings
{
    /// Settings screen: language choice, Reduce animations (D37), Bin names (D92), Graphics and 60 fps (D105), Reset progress and Clear leaderboard
    /// (D41). The last two share one confirmation panel; the controller sets its message.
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
        // D97 (13 Dec 2026): a light tint of the button's colour on green (C4CBB0), dark kraft on the light one (433B2D);
        // before it cream (F6EBD6) and ink (2A1D11)
        [SerializeField] Color selectedLabelColor = new(0.769f, 0.796f, 0.690f); // C4CBB0
        [SerializeField] Color unselectedLabelColor = new(0.263f, 0.231f, 0.176f); // 433B2D

        [Header("Reduce animations (D37)")]
        [Tooltip("The checkbox; ticked = Reduce animations on.")]
        [SerializeField] Toggle reduceMotionToggle;

        [Header("Bin names (D92)")]
        [Tooltip("The checkbox; ticked = each play-field bin shows its name on a paper strip under its lid.")]
        [SerializeField] Toggle binNamesToggle;

        [Header("Graphics (D105)")]
        [Tooltip("Low, Medium, High, in this order; coloured like the language buttons.")]
        [SerializeField] Button[] graphicsButtons;
        [SerializeField] TMP_Text[] graphicsLabels;
        [Tooltip("The checkbox; ticked = 60 frames a second, cleared = 30.")]
        [SerializeField] Toggle sixtyFpsToggle;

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
        /// The player ticked (true) or cleared (false) the Bin names checkbox.
        public event Action<bool> BinNamesChanged;
        /// The player chose a graphics quality (0 Low, 1 Medium, 2 High).
        public event Action<int> GraphicsChosen;
        /// The player ticked (true) or cleared (false) the 60 fps checkbox.
        public event Action<bool> SixtyFpsChanged;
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
            binNamesToggle.onValueChanged.AddListener(on => BinNamesChanged?.Invoke(on));
            for (var i = 0; i < graphicsButtons.Length; i++)
            {
                var chosen = i;
                graphicsButtons[i].onClick.AddListener(() => GraphicsChosen?.Invoke(chosen));
            }
            sixtyFpsToggle.onValueChanged.AddListener(on => SixtyFpsChanged?.Invoke(on));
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

        /// Ticks or clears the Bin names checkbox without reporting it as the player's change.
        public void ShowBinNames(bool on) => binNamesToggle.SetIsOnWithoutNotify(on);

        public void ShowGraphics(int chosen)
        {
            for (var i = 0; i < graphicsButtons.Length; i++)
            {
                graphicsButtons[i].image.color = i == chosen ? selectedColor : unselectedColor;
                graphicsLabels[i].color = i == chosen ? selectedLabelColor : unselectedLabelColor;
            }
        }

        /// Ticks or clears the 60 fps checkbox without reporting it as the player's change.
        public void ShowSixtyFps(bool on) => sixtyFpsToggle.SetIsOnWithoutNotify(on);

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
