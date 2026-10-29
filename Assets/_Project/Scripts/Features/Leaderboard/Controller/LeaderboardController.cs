using System;
using System.Globalization;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Leaderboard
{
    /// The Leaderboard screen (D41): fills the rows from the saved board (the current nickname highlighted), shows the
    /// empty state, and offers Change nickname once Journey has been finished on this device.
    public class LeaderboardController : IDisposable
    {
        readonly LeaderboardView view;
        readonly ILeaderboardStore store;
        readonly IPlayerProfileStore profile;
        readonly NicknamePrompt nickname;
        readonly ISceneLoader scenes;

        public LeaderboardController(LeaderboardView view, ILeaderboardStore store, IPlayerProfileStore profile,
            NicknamePrompt nickname, ISceneLoader scenes)
        {
            this.view = view;
            this.store = store;
            this.profile = profile;
            this.nickname = nickname;
            this.scenes = scenes;

            view.SetChangeNicknameVisible(profile.JourneyFinished);
            Refresh();

            view.BackClicked += OnBackClicked;
            view.ChangeNicknameClicked += OnChangeNicknameClicked;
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

        void OnChangeNicknameClicked() => nickname.Open(TextKeys.NicknameChangeTitle, saved =>
        {
            if (saved) Refresh(); // the highlighted row follows the new nickname
        });

        void OnBackClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose()
        {
            view.BackClicked -= OnBackClicked;
            view.ChangeNicknameClicked -= OnChangeNicknameClicked;
        }
    }
}
