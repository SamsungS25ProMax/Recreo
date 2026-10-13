using System;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Achievements
{
    public class AchievementsInstaller : MonoBehaviour
    {
        [SerializeField] AchievementCatalog catalog;
        [SerializeField] AchievementsView view;

        IDisposable controller;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(catalog), catalog), (nameof(view), view))) return;

            controller = new AchievementsController(view, catalog, Services.Get<IAchievementStore>(),
                Services.Get<ILocalizationService>(), Services.Get<ISceneLoader>());
        }

        void OnDestroy() => controller?.Dispose();
    }
}
