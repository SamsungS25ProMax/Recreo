using System;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.MainMenu
{
    public class MainMenuController : IDisposable
    {
        readonly MainMenuView view;
        readonly ISceneLoader scenes;

        public MainMenuController(MainMenuView view, ISceneLoader scenes, ILocalizationService text)
        {
            this.view = view;
            this.scenes = scenes;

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

        // Play doesn't start a game directly: it asks which mode first.
        void OnPlayClicked() => view.ShowModeChoice(true);
        void OnModeCloseClicked() => view.ShowModeChoice(false);
        void OnJourneyClicked() => scenes.Load(SceneNames.Gameplay);
        void OnChallengeClicked() => scenes.Load(SceneNames.Challenge);
        void OnHowToPlayClicked() => scenes.Load(SceneNames.HowToPlay);
        void OnRecyclingGuideClicked() => scenes.Load(SceneNames.RecyclingGuide);
        void OnAchievementsClicked() => scenes.Load(SceneNames.Achievements);
        void OnLeaderboardClicked() => scenes.Load(SceneNames.Leaderboard);
        void OnSettingsClicked() => scenes.Load(SceneNames.Settings);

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
