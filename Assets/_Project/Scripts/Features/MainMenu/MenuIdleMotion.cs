using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.MainMenu
{
    /// Gentle motion on the main menu so it feels alive (D37): the title floats up and down a few pixels, every few
    /// seconds one decorative bin wiggles, and the Play button pulses until it is pressed. Real time; a small
    /// self-contained motion component (UNITY_ARCHITECTURE.md §13), with no game logic. Everything stays still when
    /// Reduce animations is on.
    public class MenuIdleMotion : MonoBehaviour
    {
        [Header("Title")]
        [SerializeField] RectTransform title;
        [SerializeField, Min(0f)] float titleFloatPixels = 6f;
        [SerializeField, Min(0.1f)] float titleFloatSeconds = 4f;

        [Header("Decorative bins")]
        [SerializeField] RectTransform[] bins;
        [Tooltip("Optional (D59): the same bins' MenuBinView, in the same order; a bin's lid pops open when it wiggles.")]
        [SerializeField] MenuBinView[] binViews;
        [Tooltip("A bin wiggles after a random wait between these two numbers of seconds.")]
        [SerializeField] Vector2 wiggleEverySeconds = new(3f, 5f);
        [SerializeField, Min(0f)] float wiggleDegrees = 6f;
        [SerializeField, Min(0.05f)] float wiggleSeconds = 0.6f;

        [Header("Play button")]
        [SerializeField] HoverFeedback playButton;
        [SerializeField, Min(0.5f)] float pulseEverySeconds = 4f;

        Vector2 titleHome;
        float time;
        float nextWiggle;
        int wiggling = -1;
        float wiggleTime;
        float nextPulse;
        bool playPressed;

        void Awake()
        {
            if (title != null) titleHome = title.anchoredPosition;
            if (playButton != null)
            {
                var button = playButton.GetComponent<Button>();
                if (button != null) button.onClick.AddListener(() => playPressed = true);
            }
            nextWiggle = Random.Range(wiggleEverySeconds.x, wiggleEverySeconds.y);
            nextPulse = pulseEverySeconds;
        }

        void Update()
        {
            if (UiTween.Reduced)
            {
                Rest();
                return;
            }

            time += Time.unscaledDeltaTime;

            if (title != null)
            {
                var offset = Mathf.Sin(time / titleFloatSeconds * Mathf.PI * 2f) * titleFloatPixels;
                title.anchoredPosition = titleHome + new Vector2(0f, offset);
            }

            UpdateWiggle();

            if (playButton != null && !playPressed && time >= nextPulse)
            {
                playButton.Pulse();
                nextPulse = time + pulseEverySeconds;
            }
        }

        // One bin at a time tilts left and right a few times, fading out (a damped wobble).
        void UpdateWiggle()
        {
            if (bins == null || bins.Length == 0) return;

            if (wiggling < 0)
            {
                if (time < nextWiggle) return;
                wiggling = Random.Range(0, bins.Length);
                wiggleTime = 0f;
                if (binViews != null && wiggling < binViews.Length && binViews[wiggling] != null) binViews[wiggling].PopLid();
            }

            wiggleTime += Time.unscaledDeltaTime;
            var k = wiggleTime / wiggleSeconds;
            var bin = bins[wiggling];
            if (k >= 1f)
            {
                if (bin != null) bin.localRotation = Quaternion.identity;
                wiggling = -1;
                nextWiggle = time + Random.Range(wiggleEverySeconds.x, wiggleEverySeconds.y);
                return;
            }
            if (bin != null) bin.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(k * Mathf.PI * 4f) * wiggleDegrees * (1f - k));
        }

        void Rest()
        {
            if (title != null) title.anchoredPosition = titleHome;
            if (wiggling >= 0 && bins[wiggling] != null) bins[wiggling].localRotation = Quaternion.identity;
            wiggling = -1;
        }
    }
}
