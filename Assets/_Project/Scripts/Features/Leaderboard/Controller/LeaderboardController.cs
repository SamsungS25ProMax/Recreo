using System;
using System.Globalization;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Leaderboard
{
    /// The Leaderboard screen (D41): fills the rows from the saved board (the current nickname highlighted) and shows
    /// the empty state. Change nickname was removed in v1.6 (D50): renaming didn't rename the player's rows, only moved
    /// the highlight; a player without a nickname is asked on the Challenge end card instead.
    public class LeaderboardController : IDisposable
    {
        readonly LeaderboardView view;
        readonly ILeaderboardStore store;
        readonly IPlayerProfileStore profile;
        readonly IMenuScreens screens; // D70: Back shows the main menu screen of the menu scene

        public LeaderboardController(LeaderboardView view, ILeaderboardStore store, IPlayerProfileStore profile,
            IMenuScreens screens)
        {
            this.view = view;
            this.store = store;
            this.profile = profile;
            this.screens = screens;

            Refresh();

            view.BackClicked += OnBackClicked;
        }

        void Refresh()
        {
            view.ClearRows();
            var board = new LeaderboardModel(store.Load());
            var rank = 1;
            foreach (var entry in board.Entries)
            {
                view.AddRow(rank++, entry.nickname, entry.score.ToString(CultureInfo.InvariantCulture),
                    entry.Date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    !string.IsNullOrEmpty(profile.Nickname) && LeaderboardModel.SameName(entry.nickname, profile.Nickname));
            }
            view.ShowEmpty(board.Entries.Count == 0);
        }

        void OnBackClicked() => screens.Show(MenuScreen.MainMenu);

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
        }
    }
}
