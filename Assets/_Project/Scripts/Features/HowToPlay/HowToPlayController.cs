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

        public HowToPlayController(HowToPlayView view, IReadOnlyList<CategoryCardView> cards,
            CategoryCatalog catalog, ILocalizationService text, ISceneLoader scenes, JourneyRoute route = null)
        {
            this.view = view;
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
        void OnTutorialClicked()
        {
            if (route == null) return;
            route.EnterTutorial(true);
            scenes.Load(SceneNames.Gameplay);
        }

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
            view.TutorialClicked -= OnTutorialClicked;
        }
    }
}
