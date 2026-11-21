using System;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Progress;

namespace Recreo.Achievements
{
    public class AchievementsController : IDisposable
    {
        readonly AchievementsView view;
        readonly IMenuScreens screens; // D70: Back shows the main menu screen of the menu scene

        public AchievementsController(AchievementsView view, AchievementCatalog catalog, IAchievementStore store,
            PersonalBests bests, RankConfig ranks, ILocalizationService text, IMenuScreens screens)
        {
            this.view = view;
            this.screens = screens;

            // The screen is built each time it is shown (D70): start from an empty list.
            view.ClearRows();
            var unlocked = 0;
            foreach (var id in catalog.Ids)
            {
                var isUnlocked = store.IsUnlocked(id);
                if (isUnlocked) unlocked++;
                view.AddRow().Show(text.Get(TextKeys.AchievementName(id)),
                    text.Get(TextKeys.AchievementDescription(id)), isUnlocked);
            }
            view.ShowCount(text.Format(TextKeys.AchievementsCount, unlocked, catalog.Ids.Count));

            // e.g. "Smart Sorter · 4 of 9 stars" (D38)
            var stars = bests.TotalStars;
            view.ShowRank(text.Format(TextKeys.AchievementsRank, text.Get(RankTitle.Key(stars, ranks)), stars,
                ranks.MaxStars));

            view.BackClicked += OnBackClicked;
        }

        void OnBackClicked() => screens.Show(MenuScreen.MainMenu);

        public void Dispose() => view.BackClicked -= OnBackClicked;
    }
}
