using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.RecyclingGuide
{
    /// Fills the Recycling Guide screen from the item catalog and the saved cards, and shows the selected card.
    public class RecyclingGuideController : IDisposable
    {
        readonly RecyclingGuideView view;
        readonly CategoryCatalog categories;
        readonly IRecyclingGuideStore store;
        readonly ILocalizationService text;
        readonly IMenuScreens screens; // D70: Back shows the main menu screen of the menu scene
        readonly List<(GuideCardView card, Action onClick)> cards = new();

        public RecyclingGuideController(RecyclingGuideView view, WasteItemCatalog catalog, CategoryCatalog categories,
            IRecyclingGuideStore store, ILocalizationService text, IMenuScreens screens)
        {
            this.view = view;
            this.categories = categories;
            this.store = store;
            this.text = text;
            this.screens = screens;

            // The screen is built each time it is shown (D70): start from an empty grid.
            view.ClearCards();
            var unlocked = 0;
            foreach (var item in catalog.Items)
            {
                var isUnlocked = store.IsUnlocked(item.Id);
                if (isUnlocked) unlocked++;

                var card = view.AddCard();
                card.Show(text.Get(TextKeys.ItemName(item)), item.Icon, isUnlocked,
                    categories.Get(item.Category).BinColor);

                var selected = item;
                var index = cards.Count;
                Action onClick = () => Select(index, selected);
                card.Clicked += onClick;
                cards.Add((card, onClick));
            }

            view.ShowCount(text.Format(TextKeys.GuideCount, unlocked, catalog.Items.Count));
            view.ShowNothingSelected(text.Get(TextKeys.GuidePick));
            view.BackClicked += OnBackClicked;
        }

        void Select(int index, WasteItemData item)
        {
            for (var i = 0; i < cards.Count; i++) cards[i].card.SetSelected(i == index);

            var unlocked = store.IsUnlocked(item.Id);
            var detail = new GuideCardDetail { Name = text.Get(TextKeys.ItemName(item)), Unlocked = unlocked };
            if (unlocked)
            {
                detail.Icon = item.Icon;
                detail.BinName = text.Format(TextKeys.GuideBin, text.Get(TextKeys.CategoryName(item.Category)));
                detail.BinColor = categories.Get(item.Category).BinColor;
                detail.Explanation = text.Get(TextKeys.CategoryReason(item.Category));
                detail.Hint = text.TryGet(TextKeys.ItemHint(item), out var hint) ? hint : string.Empty;
            }
            else
            {
                detail.Explanation = text.Get(TextKeys.GuideLocked);
                detail.Hint = string.Empty;
            }
            view.ShowDetail(detail);
        }

        void OnBackClicked() => screens.Show(MenuScreen.MainMenu);

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
            foreach (var (card, onClick) in cards)
            {
                if (card != null) card.Clicked -= onClick;
            }
        }
    }
}
