using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.MainMenu
{
    /// Storyboard Scene 1: the Play button with How to Play under it; icon buttons at the top right (Credits "i" (D82),
    /// Recycling Guide, Achievements, Leaderboard (since v1.4, D41), Settings); Quit as an "X" at the bottom right; the
    /// version number at the bottom left. The "i" opens the credits.
    ///
    /// Since D93 (10 Dec 2026) there is no mode choice any more: Play (an icon-only button, the play triangle) goes
    /// straight to the walkable town. Once the last Journey level is finished, two half tiles take Play's place, Journey
    /// (green) and Challenge (kraft), each with an icon and a short word. All three are saved in the scene, Play on and
    /// the two tiles off; ShowModes switches between them.
    public class MainMenuView : MonoBehaviour
    {
        [Tooltip("The icon-only Play (D93): shown until the last Journey level is finished.")]
        [SerializeField] Button playButton;
        [Tooltip("Journey (D93): a green half tile, shown in Play's place once the last Journey level is finished; saved switched off.")]
        [SerializeField] Button journeyButton;
        [Tooltip("Challenge (D93): a kraft half tile beside Journey; saved switched off.")]
        [SerializeField] Button challengeButton;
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

        [Header("Credits (opens from the \"i\" button, D82)")]
        [Tooltip("CreditsPanel: the dark layer with a PopupPanel; saved switched off.")]
        [SerializeField] GameObject creditsPanel;
        [SerializeField] Button creditsCloseButton;
        [Tooltip("The credits list; it starts at the top each time the panel opens.")]
        [SerializeField] ScrollRect creditsScroll;

        public event Action PlayClicked;
        public event Action JourneyClicked;
        public event Action ChallengeClicked;
        public event Action HowToPlayClicked;
        public event Action RecyclingGuideClicked;
        public event Action AchievementsClicked;
        public event Action LeaderboardClicked;
        public event Action SettingsClicked;
        public event Action QuitClicked;
        public event Action CreditsClicked;
        public event Action CreditsCloseClicked;

        /// D93: the main menu screen was switched on again (back from the town or another menu screen), so the controller
        /// can check whether Journey and Challenge should show (Reset progress in Settings can take them away again).
        public event Action Shown;

        /// True when the two tiles are wired (a MainMenu scene built before D93 has only Play).
        public bool HasModeTiles => journeyButton != null && challengeButton != null;

        void Awake()
        {
            // Guarded: a MainMenu scene built before D82 has no credits yet (Recreo → Tools → Credits → Build credits),
            // and one built before D93 has no Journey and Challenge tiles (Recreo → Tools → UI kit → Main menu: Play,
            // Journey and Challenge).
            if (creditsButton != null) creditsButton.onClick.AddListener(() => CreditsClicked?.Invoke());
            if (creditsCloseButton != null) creditsCloseButton.onClick.AddListener(() => CreditsCloseClicked?.Invoke());
            if (journeyButton != null) journeyButton.onClick.AddListener(() => JourneyClicked?.Invoke());
            if (challengeButton != null) challengeButton.onClick.AddListener(() => ChallengeClicked?.Invoke());
            playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            howToPlayButton.onClick.AddListener(() => HowToPlayClicked?.Invoke());
            recyclingGuideButton.onClick.AddListener(() => RecyclingGuideClicked?.Invoke());
            achievementsButton.onClick.AddListener(() => AchievementsClicked?.Invoke());
            leaderboardButton.onClick.AddListener(() => LeaderboardClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
            quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
        }

        // The menu screens switch their screen's root on and off (MenuScreens, D70), so this runs each time the main menu
        // comes back. The first time it runs before the controller exists, which checks once itself.
        void OnEnable() => Shown?.Invoke();

        /// D93: false = the one icon-only Play; true = Journey and Challenge side by side in its place. Without the two
        /// tiles (an older scene) Play stays.
        public void ShowModes(bool journeyAndChallenge)
        {
            var both = journeyAndChallenge && HasModeTiles;
            playButton.gameObject.SetActive(!both);
            if (journeyButton != null) journeyButton.gameObject.SetActive(both);
            if (challengeButton != null) challengeButton.gameObject.SetActive(both);
        }

        /// The credits pop in and out (PopupPanel, D37); each time they open, the list starts at the top.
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
