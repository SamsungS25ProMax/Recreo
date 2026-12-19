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
        [Tooltip("The kraft chip under the timer; hidden with the timer in the tutorial (D81).")]
        [SerializeField] GameObject timerChip;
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
        [Tooltip("D62: the liquid meter, an Image with a round sprite and M_LiquidFill, inside the button behind the snowflake. When set it replaces the ring. Optional.")]
        [SerializeField] Image freezeLiquid;
        [Tooltip("D62: the soft halo behind the button, shown and pulsing while a Freeze is ready. Optional.")]
        [SerializeField] Image freezeGlow;
        [Tooltip("D62: a shine that sweeps across the snowflake while a Freeze is ready (a UIEffect tweener, switched on and off). Optional.")]
        [SerializeField] Behaviour freezeShine;
        [Tooltip("D62: a sparkle burst played once when a Freeze becomes ready (a ParticleSystem under a UIParticle). Optional.")]
        [SerializeField] ParticleSystem freezeSparkle;

        [Header("Skill check (D56)")]
        [Tooltip("The multiplier and the sorts it has left, e.g. \"×1.8 (5)\". Optional.")]
        [SerializeField] TMP_Text multiplierLabel;
        [Tooltip("Cardboard badge behind MultiplierLabel; hidden with it.")]
        [SerializeField] GameObject multiplierChip;

        [Header("Animation (D37)")]
        [SerializeField, Min(0f)] float scoreCountSeconds = 0.3f;
        [SerializeField] Color lifeLostColor = new(0.86f, 0.26f, 0.21f);
        [SerializeField, Min(0f)] float lifeLostSeconds = 0.35f;
        [SerializeField, Min(1f)] float timerPulseScale = 1.18f;

        [Header("Lives as hearts (Challenge, v1.8)")]
        [Tooltip("The heart images, left to right (HUD/Lives in Challenge). Leave empty where there are no lives (Gameplay): the lives would then show as text in the level label, as before v1.8.")]
        [SerializeField] Image[] lifeHearts;
        [SerializeField] Sprite heartFull;
        [SerializeField] Sprite heartEmpty;
        [Tooltip("How big a heart pops when its life is lost (not with Reduce animations).")]
        [SerializeField, Min(1f)] float heartPopScale = 1.35f;

        int shownScore = -1;
        string shownTime;   // the time as given, before EvenDigits wraps it
        int heartsShown = -1;
        int heartJustLost = -1;
        Coroutine scoreCount;
        Coroutine lifeLost;
        Color levelColor;
        Vector2 levelHome;
        Image freezeIconImage;
        bool freezeReady;
        Material liquidMaterial;
        float glowTime;
        static readonly int FillId = Shader.PropertyToID("_Fill");
        static readonly int LiquidColorId = Shader.PropertyToID("_LiquidColor");
        static readonly int SurfaceColorId = Shader.PropertyToID("_SurfaceColor");
        static readonly int WaveHeightId = Shader.PropertyToID("_WaveHeight");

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
            if (freezeLiquid != null)
            {
                liquidMaterial = new Material(freezeLiquid.material) { name = "M_LiquidFill (Freeze)" };
                freezeLiquid.material = liquidMaterial;
                if (freezeMeter != null) freezeMeter.gameObject.SetActive(false);
            }
            if (freezeGlow != null) freezeGlow.gameObject.SetActive(false);
            if (freezeShine != null) freezeShine.enabled = false;
            if (multiplierLabel != null) multiplierLabel.gameObject.SetActive(false);
            if (multiplierChip != null) multiplierChip.SetActive(false);
            levelColor = levelLabel.color;
            levelHome = levelLabel.rectTransform.anchoredPosition;
        }

        // The F key uses a ready Freeze too (D53), but not while the game is paused. A ready Freeze's ring pulses.
        void Update()
        {
            if (freezeButton == null || !freezeButton.gameObject.activeInHierarchy) return;

            // D62: the halo breathes while a Freeze is ready (still with Reduce animations).
            if (freezeGlow != null && freezeGlow.gameObject.activeSelf)
            {
                glowTime += Time.unscaledDeltaTime;
                var k = UiTween.Reduced ? 1f : 0.5f + 0.5f * Mathf.Sin(glowTime * Mathf.PI * 2f / 1.2f);
                var c = freezeGlow.color;
                c.a = Mathf.Lerp(0.45f, 1f, k) * glowAlpha;
                freezeGlow.color = c;
                freezeGlow.rectTransform.localScale = Vector3.one * (UiTween.Reduced ? 1f : Mathf.Lerp(0.95f, 1.08f, k));
            }
            if (freezeMeter != null && freezeLiquid == null)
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
            var wasReady = freezeReady;
            freezeReady = meter.Visible && meter.Ready;
            freezeButton.interactable = freezeReady;
            if (freezeMeter != null) freezeMeter.fillAmount = Mathf.Clamp01(meter.Fill);
            if (liquidMaterial != null) liquidMaterial.SetFloat(FillId, Mathf.Clamp01(meter.Fill));
            if (freezeGlow != null) freezeGlow.gameObject.SetActive(freezeReady);
            if (freezeShine != null) freezeShine.enabled = freezeReady && !UiTween.Reduced;
            if (freezeReady && !wasReady && freezeSparkle != null && !UiTween.Reduced && freezeButton.gameObject.activeInHierarchy)
                freezeSparkle.Play();
            var running = !string.IsNullOrEmpty(meter.Countdown);
            if (freezeIcon != null) freezeIcon.SetActive(!running);
            if (freezeIconImage != null) freezeIconImage.color = freezeReady || running ? freezeReadyIcon : freezeChargingIcon;
            if (freezeLabel == null) return;
            freezeLabel.text = meter.Countdown ?? string.Empty;
            freezeLabel.gameObject.SetActive(running);
        }

        float glowAlpha = 0.9f;

        /// The Freeze meter's look (D62), from PlayFieldConfig: the liquid's colours, its wave and the ready halo.
        public void SetFreezeLook(Color liquid, Color surface, float waveHeight, Color glow)
        {
            if (liquidMaterial != null)
            {
                liquidMaterial.SetColor(LiquidColorId, liquid);
                liquidMaterial.SetColor(SurfaceColorId, surface);
                liquidMaterial.SetFloat(WaveHeightId, UiTween.Reduced ? 0f : waveHeight);
            }
            if (freezeGlow == null) return;
            glowAlpha = glow.a;
            var c = glow;
            c.a = freezeGlow.color.a;
            freezeGlow.color = c;
        }

        void OnDestroy()
        {
            if (liquidMaterial != null) Destroy(liquidMaterial);
        }

        /// The skill check's multiplier while it lasts (D56); null or empty hides it.
        public void ShowMultiplier(string text)
        {
            if (multiplierLabel == null) return;

            var on = !string.IsNullOrEmpty(text);
            multiplierLabel.text = text ?? string.Empty;
            multiplierLabel.gameObject.SetActive(on);
            if (multiplierChip != null) multiplierChip.SetActive(on);
        }

        /// The pause button is switched off while the skill check has paused the game (D56).
        public void SetPauseEnabled(bool enabled) => pauseButton.interactable = enabled;

        /// Hides or shows the top HUD bar (hidden while Results is open so pills and Pause do not peek behind the card).
        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        /// format has one {0} for the number (e.g. "Skor: {0}"). A higher score counts up; a lower one (a new level or
        /// run) is shown at once. The digits are even-width (D96), so the label does not shift as it counts.
        public void ShowScore(int score, string format)
        {
            format = EvenDigits.InFormat(format);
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

        /// Whether this HUD shows the lives as hearts (Challenge since v1.8).
        public bool HasHearts => lifeHearts != null && lifeHearts.Length > 0;

        /// Challenge (v1.8): one full heart for each life left, an empty one for each lost; the level label is hidden.
        /// Lives above the number of hearts are not shown (the scene has three; ChallengeConfig starts with three).
        public void ShowLives(int left)
        {
            if (!HasHearts) return;
            heartJustLost = heartsShown > left ? left : -1; // the heart that has just been emptied
            heartsShown = left;
            for (var i = 0; i < lifeHearts.Length; i++)
                if (lifeHearts[i] != null) lifeHearts[i].sprite = i < left ? heartFull : heartEmpty;
            levelLabel.gameObject.SetActive(false);
        }

        /// Challenge: a life was lost. With hearts, the emptied heart pops and the row shakes; without, the lives label
        /// shakes and flashes red.
        public void ShowLifeLost()
        {
            if (!isActiveAndEnabled) return;

            if (lifeLost != null) StopCoroutine(lifeLost);
            lifeLost = StartCoroutine(HasHearts ? HeartLost() : LifeLost());
        }

        IEnumerator HeartLost()
        {
            var row = lifeHearts[0] != null ? lifeHearts[0].transform.parent as RectTransform : null;
            if (heartJustLost >= 0 && heartJustLost < lifeHearts.Length && lifeHearts[heartJustLost] != null && !UiTween.Reduced)
                StartCoroutine(UiTween.Scale(lifeHearts[heartJustLost].transform, heartPopScale, 1f, lifeLostSeconds));
            if (row != null)
            {
                var home = row.anchoredPosition;
                yield return UiTween.Shake(row, 8f, lifeLostSeconds);
                row.anchoredPosition = home;
            }
            lifeLost = null;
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

        /// Where the tutorial's hand points for the score and the Freeze button (D81).
        public RectTransform ScoreAnchor => (RectTransform)scoreLabel.transform;
        public RectTransform FreezeAnchor => (RectTransform)freezeButton.transform;

        /// The tutorial has no clock (D81): the timer and its chip are hidden; the levels and Challenge leave them on.
        public void SetTimerVisible(bool visible)
        {
            timerLabel.gameObject.SetActive(visible);
            if (timerChip != null) timerChip.SetActive(visible);
        }

        /// The clock's digits are even-width (D96), so the centred time does not shift every second.
        public void ShowTime(string text, bool warning)
        {
            var changed = text != shownTime;
            shownTime = text;
            timerLabel.text = EvenDigits.InText(text);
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
