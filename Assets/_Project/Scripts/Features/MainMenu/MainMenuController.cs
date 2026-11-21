using System;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.MainMenu
{
    public class MainMenuController : IDisposable
    {
        readonly MainMenuView view;
        readonly ISceneLoader scenes;
        readonly IMenuScreens screens; // D70: the four icon screens are panels of this scene

        public MainMenuController(MainMenuView view, ISceneLoader scenes, ILocalizationService text, IMenuScreens screens)
        {
            this.view = view;
            this.scenes = scenes;
            this.screens = screens;

            // Application.version is the Version in Player Settings, so the label always matches the build.
            view.ShowVersion(text.Format(TextKeys.MenuVersion, Application.version));
            // A browser tab can't be closed by the game, so the web build has no Quit button.
            view.SetQuitVisible(Application.platform != RuntimePlatform.WebGLPlayer);
            view.ShowModeChoice(false);

            view.PlayClicked += OnPlayClicked;
            view.JourneyClicked += OnJourneyClicked;
            view.ChallengeClicked += OnChallengeClicked;
            view.ModeCloseClicked += OnModeCloseClicked;
            view.HowToPlayClicked += OnHowToPlayClicked;
            view.RecyclingGuideClicked += OnRecyclingGuideClicked;
            view.AchievementsClicked += OnAchievementsClicked;
            view.LeaderboardClicked += OnLeaderboardClicked;
            view.SettingsClicked += OnSettingsClicked;
            view.QuitClicked += OnQuitClicked;
        }

        // The four icon screens are panels of this scene over the same town: the camera flies there (D69, D70). How
        // to Play, Journey and Challenge are other scenes and keep the fade to black (the developer's choice, 14 Nov 2026).
        // Play doesn't start a game directly: it asks which mode first.
        void OnPlayClicked() => view.ShowModeChoice(true);
        void OnModeCloseClicked() => view.ShowModeChoice(false);
        void OnJourneyClicked() => scenes.Load(SceneNames.Gameplay);
        void OnChallengeClicked() => scenes.Load(SceneNames.Challenge);
        void OnHowToPlayClicked() => scenes.Load(SceneNames.HowToPlay);
        void OnRecyclingGuideClicked() => screens.Show(MenuScreen.RecyclingGuide);
        void OnAchievementsClicked() => screens.Show(MenuScreen.Achievements);
        void OnLeaderboardClicked() => screens.Show(MenuScreen.Leaderboard);
        void OnSettingsClicked() => screens.Show(MenuScreen.Settings);

        void OnQuitClicked()
        {
#if UNITY_EDITOR
            Debug.Log("Quit requested. Application.Quit is ignored in the Editor; it closes the built game.");
#endif
            Application.Quit();
        }

        public void Dispose()
        {
            view.PlayClicked -= OnPlayClicked;
            view.JourneyClicked -= OnJourneyClicked;
            view.ChallengeClicked -= OnChallengeClicked;
            view.ModeCloseClicked -= OnModeCloseClicked;
            view.HowToPlayClicked -= OnHowToPlayClicked;
            view.RecyclingGuideClicked -= OnRecyclingGuideClicked;
            view.AchievementsClicked -= OnAchievementsClicked;
            view.LeaderboardClicked -= OnLeaderboardClicked;
            view.SettingsClicked -= OnSettingsClicked;
            view.QuitClicked -= OnQuitClicked;
        }
    }
}
