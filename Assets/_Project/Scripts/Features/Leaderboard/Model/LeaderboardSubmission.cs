using System;

namespace Recreo.Leaderboard
{
    public enum LeaderboardOutcome
    {
        /// Journey hasn't been finished on this device, so the run can't join yet.
        NeedJourney,
        /// Journey is finished but no nickname has been chosen.
        NeedNickname,
        /// The score was saved; Rank says where.
        Placed,
        /// The score didn't beat the nickname's best or the top 10 (or it was 0).
        NotPlaced
    }

    /// What happened when a Challenge run's score was offered to the leaderboard (D41).
    public readonly struct LeaderboardSubmission
    {
        public LeaderboardOutcome Outcome { get; }
        /// 1 = top; 0 unless Outcome is Placed.
        public int Rank { get; }

        LeaderboardSubmission(LeaderboardOutcome outcome, int rank)
        {
            Outcome = outcome;
            Rank = rank;
        }

        /// Only a player who has finished Journey on this device and has a nickname can join (D41). A placed score is
        /// saved at once.
        public static LeaderboardSubmission Enter(IPlayerProfileStore profile, ILeaderboardStore store, int score,
            DateTime when)
        {
            if (!profile.JourneyFinished) return new LeaderboardSubmission(LeaderboardOutcome.NeedJourney, 0);
            if (string.IsNullOrEmpty(profile.Nickname)) return new LeaderboardSubmission(LeaderboardOutcome.NeedNickname, 0);

            var board = new LeaderboardModel(store.Load());
            var rank = board.Submit(profile.Nickname, score, when);
            if (rank == 0) return new LeaderboardSubmission(LeaderboardOutcome.NotPlaced, 0);

            store.Save(board.Entries);
            return new LeaderboardSubmission(LeaderboardOutcome.Placed, rank);
        }
    }
}
