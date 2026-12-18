using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.RecyclingGuide
{
    /// Fills the Recycling Guide screen from the item catalog and the saved cards. Since D72 (23 Nov 2026) the screen
    /// shows one bin at a time (a tab per bin, Paper first); a locked card shows a blank circle and "?", and a click on a
    /// card opens a pop-up with the item's bin, description, the bin's reason, its hint and the developer's note.
    public class RecyclingGuideController : IDisposable
    {
        readonly RecyclingGuideView view;
        readonly WasteItemCatalog catalog;
        readonly CategoryCatalog categories;
        readonly IRecyclingGuideStore store;
        readonly ILocalizationService text;
        readonly IMenuScreens screens; // D70: Back shows the main menu screen of the menu scene
        readonly List<(GuideCardView card, Action onClick)> cards = new();

        public RecyclingGuideController(RecyclingGuideView view, WasteItemCatalog catalog, CategoryCatalog categories,
            IRecyclingGuideStore store, ILocalizationService text, IMenuScreens screens)
        {
            this.view = view;
            this.catalog = catalog;
            this.categories = categories;
            this.store = store;
            this.text = text;
            this.screens = screens;

            // The screen is built each time it is shown (D70): it opens on the first bin, Paper.
            ShowBin(0, false);
            view.BackClicked += OnBackClicked;
            view.TabClicked += OnTabClicked;
            view.DetailClosed += OnDetailClosed;
        }

        void OnTabClicked(int index) => ShowBin(index, true);

        void ShowBin(int index, bool replayEntrance)
        {
            var category = (WasteCategory)index;
            view.ShowTab(index, categories.Get(category).BinColor);
            Unsubscribe();
            view.ClearCards();
            foreach (var item in catalog.Items)
            {
                if (item.Category != category) continue;
                var isUnlocked = store.IsUnlocked(item.Id);
                var card = view.AddCard();
                card.Show(isUnlocked ? text.Get(TextKeys.ItemName(item)) : text.Get(TextKeys.GuideLockedName), item.Icon,
                    isUnlocked, categories.Get(item.Category).BinColor);

                var picked = item;
                var cardIndex = cards.Count;
                Action onClick = () => Select(cardIndex, picked);
                card.Clicked += onClick;
                cards.Add((card, onClick));
            }
            if (replayEntrance) view.ReplayCardEntrance();
        }

        void Select(int index, WasteItemData item)
        {
            for (var i = 0; i < cards.Count; i++) cards[i].card.SetSelected(i == index);

            var unlocked = store.IsUnlocked(item.Id);
            var detail = new GuideCardDetail { Unlocked = unlocked };
            if (unlocked)
            {
                detail.Name = text.Get(TextKeys.ItemName(item));
                detail.Icon = item.Icon;
                detail.BinName = text.Format(TextKeys.GuideBin, text.Get(TextKeys.CategoryName(item.Category)));
                detail.BinColor = categories.Get(item.Category).BinColor;
                detail.Description = text.TryGet(TextKeys.ItemDescription(item), out var description) ? description : string.Empty;
                detail.Explanation = text.Get(TextKeys.CategoryReason(item.Category));
                detail.Hint = text.TryGet(TextKeys.ItemHint(item), out var hint) ? hint : string.Empty;
                detail.Note = text.TryGet(TextKeys.ItemNote(item), out var note) ? note : string.Empty;
            }
            else
            {
                // A locked card keeps its secret: no name, bin or description, only its dark silhouette and how to unlock it.
                detail.Name = text.Get(TextKeys.GuideLockedName);
                detail.Icon = item.Icon;
                detail.Explanation = text.Get(TextKeys.GuideLocked);
            }
            view.ShowDetail(detail);
        }

        void OnDetailClosed()
        {
            foreach (var (card, _) in cards) card.SetSelected(false);
        }

        void OnBackClicked() => screens.Show(MenuScreen.MainMenu);

        void Unsubscribe()
        {
            foreach (var (card, onClick) in cards)
            {
                if (card != null) card.Clicked -= onClick;
            }
            cards.Clear();
        }

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
            view.TabClicked -= OnTabClicked;
            view.DetailClosed -= OnDetailClosed;
            if (view != null) view.CloseDetail(); // leaving the screen closes the pop-up
            Unsubscribe();
        }
    }
}
