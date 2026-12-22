using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;

namespace Recreo.HowToPlay
{
    public class HowToPlayController : IDisposable
    {
        readonly HowToPlayView view;
        readonly ISceneLoader scenes;
        readonly IMenuScreens screens; // D115: a panel of the menu scene
        readonly JourneyRoute route;
        readonly bool hasSkyIsland;
        readonly ILocalizationService text; // D95: the tutorial's loading card

        public HowToPlayController(HowToPlayView view, IReadOnlyList<CategoryCardView> cards,
            CategoryCatalog catalog, ILocalizationService text, ISceneLoader scenes, IMenuScreens screens,
            JourneyRoute route = null, bool hasSkyIsland = false)
        {
            this.view = view;
            this.text = text;
            this.scenes = scenes;
            this.screens = screens;
            this.route = route;
            this.hasSkyIsland = hasSkyIsland;

            foreach (var card in cards)
            {
                var entry = catalog.Get(card.Category);
                card.Setup(text.Get(TextKeys.CategoryName(card.Category)),
                    text.Get(TextKeys.HowToBin(card.Category)), entry.BinColor, entry.BinPicture);
            }

            view.BackClicked += OnBackClicked;
            view.TutorialClicked += OnTutorialClicked;
        }

        void OnBackClicked() => screens.Show(MenuScreen.MainMenu);

        // D81: the tutorial again, whenever the player wants (its Skip comes back here; its door leads to the town).
        // D86: it starts on the sky island, a screen of this scene; without the island (dioramas off) in the practice room.
        void OnTutorialClicked()
        {
            if (route == null) return;
            if (hasSkyIsland)
            {
                route.EnterSkyIsland(true);
                scenes.FadeThrough(() => screens.ShowNow(MenuScreen.SkyIsland), LoadingCards.Tutorial(text));
                return;
            }
            route.EnterTutorial(true);
            scenes.Load(SceneNames.Gameplay, LoadingCards.Practice(text));
        }

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
            view.TutorialClicked -= OnTutorialClicked;
        }
    }
}
