using System;
using Recreo.Core;
using Recreo.Data;
using Recreo.Progress;
using UnityEngine;

namespace Recreo.Achievements
{
    public class AchievementsInstaller : MonoBehaviour
    {
        [SerializeField] AchievementCatalog catalog;
        [SerializeField] RankConfig ranks;
        [SerializeField] AchievementsView view;

        IDisposable controller;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(catalog), catalog), (nameof(ranks), ranks), (nameof(view), view)))
                return;

            controller = new AchievementsController(view, catalog, Services.Get<IAchievementStore>(),
                new PersonalBests(Services.Get<IPersonalBestStore>()), ranks, Services.Get<ILocalizationService>(),
                Services.Get<ISceneLoader>());
        }

        void OnDestroy() => controller?.Dispose();
    }
}
