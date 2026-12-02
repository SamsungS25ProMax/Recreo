using System;
using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Leaderboard;
using Recreo.Progress;
using Recreo.RecyclingGuide;
using Recreo.Tutorial;
using UnityEngine;

namespace Recreo.Settings
{
    public class SettingsInstaller : MonoBehaviour
    {
        [SerializeField] SettingsView view;
        [SerializeField] AudioSettingsView audioSettings;
        [Tooltip("The menu scene's screens (D70): Back shows the main menu screen.")]
        [SerializeField] MenuScreens screens;

        IDisposable controller;
        IDisposable audioController;

        // D70: the screen is a panel of the menu scene, switched on when shown and off when hidden. Its controller is
        // built each time it is shown, so it always shows the saved progress as it is now (as when it was a scene).
        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(view), view), (nameof(audioSettings), audioSettings),
                    (nameof(screens), screens))) return;

            var progress = new IResettableProgress[]
            {
                Services.Get<IAchievementStore>(), Services.Get<IRecyclingGuideStore>(),
                Services.Get<IChallengeBestStore>(), Services.Get<IPersonalBestStore>(), Services.Get<IPlayerProfileStore>(),
                // D81: after a reset the next Journey runs the tutorial again
                Services.Get<ITutorialProgressStore>()
            };
            // The leaderboard is not in that list: Reset keeps it, and its own button clears it (D41).
            controller = new SettingsController(view, Services.Get<ILocalizationService>(), progress,
                Services.Get<ILeaderboardStore>(), Services.Get<IMotionSettings>(), screens);
            audioController = new AudioSettingsController(audioSettings, Services.Get<IAudioService>(),
                Services.Get<ILocalizationService>());
        }

        void OnDisable()
        {
            controller?.Dispose();
            audioController?.Dispose();
            controller = null;
            audioController = null;
        }
    }
}
