using System;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;
using UnityEngine;

namespace Recreo.HowToPlay
{
    /// Storyboard Scene 2, a panel of the menu scene since D115 (22 Dec 2026; a scene of its own until then). Its controller
    /// is built each time the screen is shown, like the other menu screens (D70).
    /// Built by Recreo → Tools → Menu screens → Build How to Play (HowToPlayTool).
    public class HowToPlayInstaller : MonoBehaviour
    {
        [SerializeField] CategoryCatalog categories;
        [SerializeField] HowToPlayView view;
        [SerializeField] CategoryCardView[] cards;
        [Tooltip("The menu scene's screens (D70): Back shows the main menu screen.")]
        [SerializeField] MenuScreens screens;
        [Tooltip("The shared diorama settings: the tutorial's sky island needs the dioramas switched on.")]
        [SerializeField] DioramaConfig dioramas;

        IDisposable controller;

        void OnEnable()
        {
            var assigned = References.AllAssigned(this, (nameof(categories), categories), (nameof(view), view),
                (nameof(screens), screens));
            assigned &= References.AllAssigned(this, nameof(cards), cards);
            if (!assigned) return;

            Services.TryGet<JourneyRoute>(out var route);
            controller = new HowToPlayController(view, cards, categories, Services.Get<ILocalizationService>(),
                Services.Get<ISceneLoader>(), screens, route,
                screens.Has(MenuScreen.SkyIsland) && (dioramas == null || dioramas.Dioramas));
        }

        void OnDisable()
        {
            controller?.Dispose();
            controller = null;
        }
    }
}
