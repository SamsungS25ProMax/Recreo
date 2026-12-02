using System;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;
using Recreo.Tutorial;
using UnityEngine;

namespace Recreo.MainMenu
{
    public class MainMenuController : IDisposable
    {
        readonly MainMenuView view;
        readonly ISceneLoader scenes;
        readonly IMenuScreens screens; // D70: the four icon screens are panels of this scene
        readonly JourneyRoute route;   // 28 Nov 2026: Journey goes through the walkable town
        readonly bool hasTown;
        readonly ITutorialProgressStore tutorial; // D81: the first Journey runs the tutorial

        public MainMenuController(MainMenuView view, ISceneLoader scenes, ILocalizationService text, IMenuScreens screens,
            JourneyRoute route = null, bool hasTown = false, ITutorialProgressStore tutorial = null)
        {
            this.tutorial = tutorial;
            this.view = view;
            this.scenes = scenes;
            this.screens = screens;
            this.route = route;
            this.hasTown = hasTown;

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

            // Back from a level entered from the town: open the town at once (no flight from the main menu's shot, so
            // the player never sees the main menu in between).
            if (route != null && route.TakeOpenTown() && hasTown) screens.ShowNow(MenuScreen.Town);
        }

        // The four icon screens are panels of this scene over the same town: the camera flies there (D69, D70). How
        // to Play, Journey and Challenge are other scenes and keep the fade to black (the developer's choice, 14 Nov 2026).
        // Play doesn't start a game directly: it asks which mode first.
        void OnPlayClicked() => view.ShowModeChoice(true);
        void OnModeCloseClicked() => view.ShowModeChoice(false);
        // Journey opens the walkable town (28 Nov 2026), where each spot leads into a level. Without the town (dioramas
        // switched off in the Sandbox) it starts Level 1 as before. The very first Journey opens the tutorial (D81).
        void OnJourneyClicked()
        {
            view.ShowModeChoice(false);
            // D81: the first Journey on this device opens the tutorial (the practice room); its door leads to the town.
            if (tutorial != null && !tutorial.Seen && route != null)
            {
                route.EnterTutorial(false);
                scenes.Load(SceneNames.Gameplay);
                return;
            }
            if (hasTown) screens.Show(MenuScreen.Town);
            else
            {
                route?.Clear();
                scenes.Load(SceneNames.Gameplay);
            }
        }
        void OnChallengeClicked()
        {
            route?.Clear();
            scenes.Load(SceneNames.Challenge);
        }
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
