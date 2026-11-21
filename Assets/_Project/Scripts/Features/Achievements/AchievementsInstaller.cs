using System;
using Recreo.Common;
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
        [Tooltip("The menu scene's screens (D70): Back shows the main menu screen.")]
        [SerializeField] MenuScreens screens;

        IDisposable controller;

        // D70: the screen is a panel of the menu scene, switched on when shown and off when hidden. Its controller is
        // built each time it is shown, so it always shows the saved progress as it is now (as when it was a scene).
        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(catalog), catalog), (nameof(ranks), ranks), (nameof(view), view),
                    (nameof(screens), screens)))
                return;

            controller = new AchievementsController(view, catalog, Services.Get<IAchievementStore>(),
                new PersonalBests(Services.Get<IPersonalBestStore>()), ranks, Services.Get<ILocalizationService>(), screens);
        }

        void OnDisable()
        {
            controller?.Dispose();
            controller = null;
        }
    }
}
