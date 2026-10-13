using System;
using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.RecyclingGuide;
using UnityEngine;

namespace Recreo.Settings
{
    public class SettingsInstaller : MonoBehaviour
    {
        [SerializeField] SettingsView view;

        IDisposable controller;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(view), view))) return;

            var progress = new IResettableProgress[]
            {
                Services.Get<IAchievementStore>(), Services.Get<IRecyclingGuideStore>(),
                Services.Get<IChallengeBestStore>()
            };
            controller = new SettingsController(view, Services.Get<ILocalizationService>(), progress,
                Services.Get<ISceneLoader>());
        }

        void OnDestroy() => controller?.Dispose();
    }
}
