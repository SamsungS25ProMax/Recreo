using System;
using System.Collections;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// What the Freeze button shows (D53, meter D57): hidden; charging (the ring filling, the button greyed); ready
    /// (full, bright, pulsing); or running (the ring draining, the seconds left).
    public readonly struct FreezeMeter
    {
        public readonly bool Visible;
        public readonly bool Ready;
        /// The ring: 0 to 1.
        public readonly float Fill;
        /// The seconds left while a Freeze runs; null otherwise.
        public readonly string Countdown;

        public FreezeMeter(bool visible, bool ready, float fill, string countdown)
        {
            Visible = visible;
            Ready = ready;
            Fill = fill;
            Countdown = countdown;
        }

        public static FreezeMeter Hidden => new(false, false, 0f, null);
    }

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
        [Header("Freeze power-up (D53) and its meter (D57)")]
        [Tooltip("Shown while a level or run is played; usable when the meter is full. Optional.")]
        [SerializeField] Button freezeButton;
        [Tooltip("The snowflake, hidden while the seconds left are shown.")]
        [SerializeField] GameObject freezeIcon;
        [Tooltip("The seconds left while a Freeze runs.")]
        [SerializeField] TMP_Text freezeLabel;
        [Tooltip("The ring around the button (an Image set to Filled, Radial 360, top, clockwise): it fills towards the next Freeze and drains while one runs.")]
        [SerializeField] Image freezeMeter;
        [Tooltip("The snowflake's colour while the meter is still filling (greyed).")]
        [SerializeField] Color freezeChargingIcon = new(0.10f, 0.30f, 0.50f, 0.4f);
        [Tooltip("The snowflake's colour when a Freeze is ready or running.")]
        [SerializeField] Color freezeReadyIcon = new(0.10f, 0.30f, 0.50f, 1f);
        [Tooltip("How much the ring grows when it pulses while a Freeze is ready (1 = no pulse). Game time; no pulse with Reduce animations.")]
        [SerializeField, Range(1f, 1.3f)] float freezeReadyPulse = 1.08f;

        [Header("Skill check (D56)")]
        [Tooltip("The multiplier and the sorts it has left, e.g. \"×1.8 · 5 left\". Optional.")]
        [SerializeField] TMP_Text multiplierLabel;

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
        Image freezeIconImage;
        bool freezeReady;

        public event Action PauseClicked;
        /// The Freeze button, or the F key, was pressed (D53).
        public event Action FreezeClicked;

        void Awake()
        {
            pauseButton.onClick.AddListener(() => PauseClicked?.Invoke());
            if (freezeButton != null)
            {
                freezeButton.onClick.AddListener(() => FreezeClicked?.Invoke());
                freezeButton.gameObject.SetActive(false);
            }
            if (freezeIcon != null) freezeIconImage = freezeIcon.GetComponent<Image>();
            if (multiplierLabel != null) multiplierLabel.gameObject.SetActive(false);
            levelColor = levelLabel.color;
            levelHome = levelLabel.rectTransform.anchoredPosition;
        }

        // The F key uses a ready Freeze too (D53), but not while the game is paused. A ready Freeze's ring pulses.
        void Update()
        {
            if (freezeButton == null || !freezeButton.gameObject.activeInHierarchy) return;

            if (freezeMeter != null)
            {
                var scale = 1f;
                if (freezeReady && !UiTween.Reduced)
                    scale = 1f + (freezeReadyPulse - 1f) * (0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.PI * 2f / 0.9f));
                freezeMeter.rectTransform.localScale = Vector3.one * scale;
            }
            if (!freezeReady || Time.timeScale <= 0f) return;
            if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame) FreezeClicked?.Invoke();
        }

        /// The Freeze button and its meter (D53, D57).
        public void ShowFreeze(FreezeMeter meter)
        {
            if (freezeButton == null) return;

            freezeButton.gameObject.SetActive(meter.Visible);
            freezeReady = meter.Visible && meter.Ready;
            freezeButton.interactable = freezeReady;
            if (freezeMeter != null) freezeMeter.fillAmount = Mathf.Clamp01(meter.Fill);
            var running = !string.IsNullOrEmpty(meter.Countdown);
            if (freezeIcon != null) freezeIcon.SetActive(!running);
            if (freezeIconImage != null) freezeIconImage.color = freezeReady || running ? freezeReadyIcon : freezeChargingIcon;
            if (freezeLabel == null) return;
            freezeLabel.text = meter.Countdown ?? string.Empty;
            freezeLabel.gameObject.SetActive(running);
        }

        /// The skill check's multiplier while it lasts (D56); null or empty hides it.
        public void ShowMultiplier(string text)
        {
            if (multiplierLabel == null) return;

            multiplierLabel.text = text ?? string.Empty;
            multiplierLabel.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        /// The pause button is switched off while the skill check has paused the game (D56).
        public void SetPauseEnabled(bool enabled) => pauseButton.interactable = enabled;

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
