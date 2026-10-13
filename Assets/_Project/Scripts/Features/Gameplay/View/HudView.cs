using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// Score, level and setting, countdown and the time-up message. Receives ready-made text in the current language.
    /// Challenge mode shows the lives left in the level label and has no setting label.
    public class HudView : MonoBehaviour
    {
        [SerializeField] TMP_Text scoreLabel;
        [SerializeField] TMP_Text levelLabel;
        [Tooltip("Optional: the level's real-life setting (M4).")]
        [SerializeField] TMP_Text settingLabel;
        [SerializeField] TMP_Text timerLabel;
        [SerializeField] TMP_Text timeUpLabel;
        [SerializeField] Color timerColor = new(0.15f, 0.24f, 0.30f);
        [SerializeField] Color timerWarningColor = new(0.86f, 0.26f, 0.21f);
        [SerializeField] Button pauseButton;

        public event Action PauseClicked;

        void Awake() => pauseButton.onClick.AddListener(() => PauseClicked?.Invoke());

        public void ShowScore(string text) => scoreLabel.text = text;
        public void ShowLevel(string text) => levelLabel.text = text;

        public void ShowSetting(string text)
        {
            if (settingLabel == null) return;

            settingLabel.text = text;
            settingLabel.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void ShowTime(string text, bool warning)
        {
            timerLabel.text = text;
            timerLabel.color = warning ? timerWarningColor : timerColor;
        }

        public void ShowTimeUp(string text)
        {
            timeUpLabel.text = text;
            timeUpLabel.gameObject.SetActive(true);
        }

        public void HideTimeUp() => timeUpLabel.gameObject.SetActive(false);
    }
}
