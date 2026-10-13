using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.HowToPlay
{
    public class HowToPlayController : IDisposable
    {
        readonly HowToPlayView view;
        readonly ISceneLoader scenes;

        public HowToPlayController(HowToPlayView view, IReadOnlyList<CategoryCardView> cards,
            CategoryCatalog catalog, ILocalizationService text, ISceneLoader scenes)
        {
            this.view = view;
            this.scenes = scenes;

            foreach (var card in cards)
            {
                card.Setup(text.Get(TextKeys.CategoryName(card.Category)),
                    text.Get(TextKeys.CategoryReason(card.Category)), catalog.Get(card.Category).BinColor);
            }

            view.BackClicked += OnBackClicked;
        }

        void OnBackClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose() => view.BackClicked -= OnBackClicked;
    }
}
