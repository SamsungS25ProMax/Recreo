using System;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Progress;
using Recreo.Town;
using Recreo.Tutorial;
using UnityEngine;

namespace Recreo.MainMenu
{
    public class MainMenuInstaller : MonoBehaviour
    {
        [SerializeField] MainMenuView view;
        [Tooltip("The menu scene's screens (D70): the four icon buttons show them.")]
        [SerializeField] MenuScreens screens;
        [Tooltip("The shared diorama settings: the walkable town needs the dioramas switched on (Configuration → Visual Effects).")]
        [SerializeField] DioramaConfig dioramas;
        [Tooltip("D93: the last Journey level (Level_3). Once it has a saved best, Journey and Challenge replace the one Play, "
                 + "the same rule as the town's recycling corner. Empty = always the one Play.")]
        [SerializeField] LevelData lastJourneyLevel;

        [Header("Menu 3D bins (D59, optional)")]
        [Tooltip("The menu's model stage. Empty = the bins stay still pictures.")]
        [SerializeField] ModelStage stage;
        [Tooltip("The four decorative bins (BinsDecor/Bin1..4); each has its permanent 3D rig (D60).")]
        [SerializeField] MenuBinView[] bins;

        IDisposable controller;

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(view), view), (nameof(screens), screens))) return;

            Services.TryGet<JourneyRoute>(out var route);
            var hasTown = screens.Has(MenuScreen.Town) && (dioramas == null || dioramas.Dioramas);
            // D86: the tutorial's sky island, a 3D screen like the town (so it needs the dioramas switched on too)
            var hasSkyIsland = screens.Has(MenuScreen.SkyIsland) && (dioramas == null || dioramas.Dioramas);
            Services.TryGet<ITutorialProgressStore>(out var tutorial);
            Services.TryGet<IPersonalBestStore>(out var bests);
            if (lastJourneyLevel == null)
                Debug.LogWarning("MainMenuInstaller: Last Journey Level is empty, so Journey and Challenge never show "
                                 + "(Recreo → Tools → UI kit → Main menu: Play, Journey and Challenge).", this);
            controller = new MainMenuController(view, Services.Get<ISceneLoader>(), Services.Get<ILocalizationService>(), screens,
                route, hasTown, tutorial, hasSkyIsland, bests, lastJourneyLevel != null ? lastJourneyLevel.LevelNumber : 0);
            ShowBins();
        }

        // The live 3D bins (D59): each decorative bin's permanent rig (D60) is handed to the stage.
        void ShowBins()
        {
            if (stage == null || bins == null) return;
            foreach (var bin in bins)
                if (bin != null) bin.Show(stage);
        }

        void OnDestroy() => controller?.Dispose();
    }
}
