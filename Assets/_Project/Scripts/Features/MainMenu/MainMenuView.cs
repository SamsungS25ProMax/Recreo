using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.MainMenu
{
    /// Storyboard Scene 1, plus Challenge, Recycling Guide, Achievements and Settings (D12, D13, M2, M3), and the
    /// version number in the bottom-left corner.
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] Button playButton;
        [SerializeField] Button challengeButton;
        [SerializeField] Button recyclingGuideButton;
        [SerializeField] Button howToPlayButton;
        [SerializeField] Button achievementsButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button quitButton;
        [SerializeField] TMP_Text versionLabel;

        public event Action PlayClicked;
        public event Action ChallengeClicked;
        public event Action RecyclingGuideClicked;
        public event Action HowToPlayClicked;
        public event Action AchievementsClicked;
        public event Action SettingsClicked;
        public event Action QuitClicked;

        void Awake()
        {
            playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            challengeButton.onClick.AddListener(() => ChallengeClicked?.Invoke());
            recyclingGuideButton.onClick.AddListener(() => RecyclingGuideClicked?.Invoke());
            howToPlayButton.onClick.AddListener(() => HowToPlayClicked?.Invoke());
            achievementsButton.onClick.AddListener(() => AchievementsClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
        }

        public void SetQuitVisible(bool visible) => quitButton.gameObject.SetActive(visible);

        public void ShowVersion(string text) => versionLabel.text = text;
    }
}
