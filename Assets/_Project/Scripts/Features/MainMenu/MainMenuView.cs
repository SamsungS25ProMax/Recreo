using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.MainMenu
{
    /// Storyboard Scene 1: a big Play button with How to Play under it; icon buttons at the top right
    /// (Credits "i" (D82), Recycling Guide, Achievements, Leaderboard (since v1.4, D41), Settings); Quit as an "X" at the bottom right; the version number
    /// at the bottom left. Play opens a mode choice: Journey (the three levels) or Challenge. The "i" opens the credits.
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] Button playButton;
        [SerializeField] Button howToPlayButton;

        [Header("Icon buttons, top right")]
        [Tooltip("The \"i\" button (D82): opens the credits pop-up.")]
        [SerializeField] Button creditsButton;
        [SerializeField] Button recyclingGuideButton;
        [SerializeField] Button achievementsButton;
        [SerializeField] Button leaderboardButton;
        [SerializeField] Button settingsButton;

        [Header("Bottom corners")]
        [SerializeField] Button quitButton;
        [SerializeField] TMP_Text versionLabel;

        [Header("Mode choice (opens from Play)")]
        [SerializeField] GameObject modePanel;
        [SerializeField] Button journeyButton;
        [SerializeField] Button challengeButton;
        [SerializeField] Button modeCloseButton;

        [Header("Credits (opens from the \"i\" button, D82)")]
        [Tooltip("CreditsPanel: the dark layer with a PopupPanel; saved switched off.")]
        [SerializeField] GameObject creditsPanel;
        [SerializeField] Button creditsCloseButton;
        [Tooltip("The credits list; it starts at the top each time the panel opens.")]
        [SerializeField] ScrollRect creditsScroll;

        public event Action PlayClicked;
        public event Action JourneyClicked;
        public event Action ChallengeClicked;
        public event Action ModeCloseClicked;
        public event Action HowToPlayClicked;
        public event Action RecyclingGuideClicked;
        public event Action AchievementsClicked;
        public event Action LeaderboardClicked;
        public event Action SettingsClicked;
        public event Action QuitClicked;
        public event Action CreditsClicked;
        public event Action CreditsCloseClicked;

        void Awake()
        {
            // Guarded: a MainMenu scene built before D82 has no credits yet (Recreo → Tools → Credits → Build credits).
            if (creditsButton != null) creditsButton.onClick.AddListener(() => CreditsClicked?.Invoke());
            if (creditsCloseButton != null) creditsCloseButton.onClick.AddListener(() => CreditsCloseClicked?.Invoke());
            playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            journeyButton.onClick.AddListener(() => JourneyClicked?.Invoke());
            challengeButton.onClick.AddListener(() => ChallengeClicked?.Invoke());
            modeCloseButton.onClick.AddListener(() => ModeCloseClicked?.Invoke());
            howToPlayButton.onClick.AddListener(() => HowToPlayClicked?.Invoke());
            recyclingGuideButton.onClick.AddListener(() => RecyclingGuideClicked?.Invoke());
            achievementsButton.onClick.AddListener(() => AchievementsClicked?.Invoke());
            leaderboardButton.onClick.AddListener(() => LeaderboardClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
        }

        /// The mode choice pops in and out (PopupPanel on the panel, D37).
        public void ShowModeChoice(bool visible) => PopupPanel.SetOpen(modePanel, visible);

        /// The credits pop in and out like the mode choice; each time they open, the list starts at the top.
        public void ShowCredits(bool visible)
        {
            if (creditsPanel == null) return;
            PopupPanel.SetOpen(creditsPanel, visible);
            if (visible && creditsScroll != null && creditsScroll.content != null)
            {
                // The list is anchored to the top of its window (pivot y = 1), so y = 0 is the top. Set directly: the
                // layout of a panel that was just switched on isn't rebuilt yet, so a normalized position could be lost.
                creditsScroll.StopMovement();
                var content = creditsScroll.content;
                content.anchoredPosition = new Vector2(content.anchoredPosition.x, 0f);
            }
        }

        public void SetQuitVisible(bool visible) => quitButton.gameObject.SetActive(visible);

        public void ShowVersion(string text) => versionLabel.text = text;
    }
}
