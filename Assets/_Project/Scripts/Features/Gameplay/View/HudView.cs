using System;
using System.Collections;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// Score, level and setting, countdown and the time-up message. Receives ready-made text in the current language.
    /// Challenge mode shows the lives left in the level label and has no setting label. Since v1.4 (D37), in game time:
    /// the score counts up, the lives shake and flash red when one is lost, and the clock pulses each second in its
    /// last 10 seconds.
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

        [Header("Animation (D37)")]
        [SerializeField, Min(0f)] float scoreCountSeconds = 0.3f;
        [SerializeField] Color lifeLostColor = new(0.86f, 0.26f, 0.21f);
        [SerializeField, Min(0f)] float lifeLostSeconds = 0.35f;
        [SerializeField, Min(1f)] float timerPulseScale = 1.18f;

        int shownScore = -1;
        Coroutine scoreCount;
        Coroutine lifeLost;
        Color levelColor;
        Vector2 levelHome;

        public event Action PauseClicked;

        void Awake()
        {
            pauseButton.onClick.AddListener(() => PauseClicked?.Invoke());
            levelColor = levelLabel.color;
            levelHome = levelLabel.rectTransform.anchoredPosition;
        }

        /// format has one {0} for the number (e.g. "Skor: {0}"). A higher score counts up; a lower one (a new level or
        /// run) is shown at once.
        public void ShowScore(int score, string format)
        {
            if (scoreCount != null) StopCoroutine(scoreCount);
            scoreCount = null;
            var from = shownScore;
            shownScore = score;
            if (from < 0 || score <= from || !isActiveAndEnabled)
            {
                scoreLabel.text = string.Format(format, score);
                return;
            }
            scoreCount = StartCoroutine(UiTween.CountUp(scoreLabel, format, from, score, scoreCountSeconds, false));
        }

        /// Challenge: a life was lost. The lives label shakes and flashes red.
        public void ShowLifeLost()
        {
            if (!isActiveAndEnabled) return;

            if (lifeLost != null) StopCoroutine(lifeLost);
            lifeLost = StartCoroutine(LifeLost());
        }

        IEnumerator LifeLost()
        {
            var rect = levelLabel.rectTransform;
            rect.anchoredPosition = levelHome;
            levelLabel.color = lifeLostColor;
            yield return UiTween.Shake(rect, 10f, lifeLostSeconds);
            // With Reduce animations the shake is skipped, but the red stays for the same time.
            if (UiTween.Reduced) yield return new WaitForSeconds(lifeLostSeconds);
            yield return UiTween.Run(0.3f, false, Ease.OutCubic, k => levelLabel.color = Color.Lerp(lifeLostColor, levelColor, k));
            rect.anchoredPosition = levelHome;
            lifeLost = null;
        }
        public void ShowLevel(string text) => levelLabel.text = text;

        public void ShowSetting(string text)
        {
            if (settingLabel == null) return;

            settingLabel.text = text;
            settingLabel.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void ShowTime(string text, bool warning)
        {
            var changed = text != timerLabel.text;
            timerLabel.text = text;
            timerLabel.color = warning ? timerWarningColor : timerColor;
            // In the last seconds the clock pulses once a second.
            if (warning && changed && isActiveAndEnabled)
                StartCoroutine(UiTween.Scale(timerLabel.transform, timerPulseScale, 1f, 0.3f));
        }

        public void ShowTimeUp(string text)
        {
            timeUpLabel.text = text;
            timeUpLabel.gameObject.SetActive(true);
        }

        public void HideTimeUp() => timeUpLabel.gameObject.SetActive(false);
    }
}
