using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Settings
{
    /// Settings screen: language choice and Reset progress (with a confirmation step).
    public class SettingsView : MonoBehaviour
    {
        [Header("Language")]
        [SerializeField] Button malayButton;
        [SerializeField] Button englishButton;
        [SerializeField] Color selectedColor = new(1f, 0.72f, 0.01f);
        [SerializeField] Color unselectedColor = new(0.85f, 0.87f, 0.89f);

        [Header("Reset progress")]
        [SerializeField] Button resetButton;
        [SerializeField] GameObject confirmPanel;
        [SerializeField] Button confirmButton;
        [SerializeField] Button cancelButton;
        [SerializeField] TMP_Text statusLabel;

        [SerializeField] Button backButton;

        public event Action<string> LanguageChosen;
        public event Action ResetClicked;
        public event Action ConfirmClicked;
        public event Action CancelClicked;
        public event Action BackClicked;

        void Awake()
        {
            malayButton.onClick.AddListener(() => LanguageChosen?.Invoke("ms"));
            englishButton.onClick.AddListener(() => LanguageChosen?.Invoke("en"));
            resetButton.onClick.AddListener(() => ResetClicked?.Invoke());
            confirmButton.onClick.AddListener(() => ConfirmClicked?.Invoke());
            cancelButton.onClick.AddListener(() => CancelClicked?.Invoke());
            backButton.onClick.AddListener(() => BackClicked?.Invoke());
        }

        public void ShowLanguage(string language)
        {
            malayButton.image.color = language == "ms" ? selectedColor : unselectedColor;
            englishButton.image.color = language == "en" ? selectedColor : unselectedColor;
        }

        public void ShowConfirm(bool visible) => confirmPanel.SetActive(visible);

        public void ShowStatus(string text)
        {
            statusLabel.text = text;
            statusLabel.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }
    }
}
