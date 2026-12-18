using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;

namespace Recreo.HowToPlay
{
    public class HowToPlayController : IDisposable
    {
        readonly HowToPlayView view;
        readonly ISceneLoader scenes;
        readonly JourneyRoute route;
        readonly ILocalizationService text; // D95: the tutorial's loading card

        public HowToPlayController(HowToPlayView view, IReadOnlyList<CategoryCardView> cards,
            CategoryCatalog catalog, ILocalizationService text, ISceneLoader scenes, JourneyRoute route = null)
        {
            this.view = view;
            this.text = text;
            this.scenes = scenes;
            this.route = route;

            foreach (var card in cards)
            {
                var entry = catalog.Get(card.Category);
                card.Setup(text.Get(TextKeys.CategoryName(card.Category)),
                    text.Get(TextKeys.CategoryReason(card.Category)), entry.BinColor, entry.BinPicture);
            }

            view.BackClicked += OnBackClicked;
            view.TutorialClicked += OnTutorialClicked;
        }

        void OnBackClicked() => scenes.Load(SceneNames.MainMenu);

        // D81: the tutorial again, whenever the player wants (its Skip comes back here; its door leads to the town).
        // D86: it starts on the sky island, a screen of the menu scene (the menu opens it at once); without the island
        // (dioramas off) the menu sends it straight on to the practice room.
        void OnTutorialClicked()
        {
            if (route == null) return;
            route.EnterSkyIsland(true, true);
            scenes.Load(SceneNames.MainMenu, LoadingCards.Tutorial(text)); // D95: the loading card into the island
        }

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
            view.TutorialClicked -= OnTutorialClicked;
        }
    }
}
