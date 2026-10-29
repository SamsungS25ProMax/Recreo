using System;
using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Leaderboard;
using Recreo.Progress;
using Recreo.RecyclingGuide;
using UnityEngine;

namespace Recreo.Settings
{
    public class SettingsInstaller : MonoBehaviour
    {
        [SerializeField] SettingsView view;
        [SerializeField] AudioSettingsView audioSettings;

        IDisposable controller;
        IDisposable audioController;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(view), view), (nameof(audioSettings), audioSettings))) return;

            var progress = new IResettableProgress[]
            {
                Services.Get<IAchievementStore>(), Services.Get<IRecyclingGuideStore>(),
                Services.Get<IChallengeBestStore>(), Services.Get<IPersonalBestStore>(), Services.Get<IPlayerProfileStore>()
            };
            // The leaderboard is not in that list: Reset keeps it, and its own button clears it (D41).
            controller = new SettingsController(view, Services.Get<ILocalizationService>(), progress,
                Services.Get<ILeaderboardStore>(), Services.Get<IMotionSettings>(), Services.Get<ISceneLoader>());
            audioController = new AudioSettingsController(audioSettings, Services.Get<IAudioService>(),
                Services.Get<ILocalizationService>());
        }

        void OnDestroy()
        {
            controller?.Dispose();
            audioController?.Dispose();
        }
    }
}
