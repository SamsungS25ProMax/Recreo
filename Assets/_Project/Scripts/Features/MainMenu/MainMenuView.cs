using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.MainMenu
{
    /// Storyboard Scene 1: a big Play button with How to Play under it; icon buttons at the top right
    /// (Recycling Guide "?", Achievements, Leaderboard (since v1.4, D41), Settings); Quit as an "X" at the bottom right; the version number
    /// at the bottom left. Play opens a mode choice: Journey (the three levels) or Challenge.
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] Button playButton;
        [SerializeField] Button howToPlayButton;

        [Header("Icon buttons, top right")]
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

        void Awake()
        {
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

        public void SetQuitVisible(bool visible) => quitButton.gameObject.SetActive(visible);

        public void ShowVersion(string text) => versionLabel.text = text;
    }
}
