using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Leaderboard
{
    /// The nickname pop-up (D41, UI_NicknamePanel.prefab): a title, a short message, a text box, a rules hint, Save and
    /// Skip. Reports what the player types and presses; NicknamePrompt decides what is valid.
    public class NicknamePanelView : MonoBehaviour
    {
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_InputField input;
        [SerializeField] Button saveButton;
        [SerializeField] Button skipButton;

        public event Action<string> TextChanged;
        public event Action SaveClicked;
        public event Action SkipClicked;

        public string Text => input.text;

        void Awake()
        {
            input.characterLimit = NicknameRules.MaxLength + 4; // a little room for spaces that get trimmed
            input.onValueChanged.AddListener(value => TextChanged?.Invoke(value));
            input.onSubmit.AddListener(_ =>
            {
                if (saveButton.interactable) SaveClicked?.Invoke();
            });
            saveButton.onClick.AddListener(() => SaveClicked?.Invoke());
            skipButton.onClick.AddListener(() => SkipClicked?.Invoke());
        }

        /// Opens the panel with this title and the saved nickname already typed in.
        public void Open(string title, string prefill)
        {
            titleLabel.text = title;
            input.SetTextWithoutNotify(prefill ?? string.Empty);
            PopupPanel.SetOpen(gameObject, true);
        }

        public void Close() => PopupPanel.SetOpen(gameObject, false);

        public void SetSaveEnabled(bool enabled) => saveButton.interactable = enabled;
    }
}
