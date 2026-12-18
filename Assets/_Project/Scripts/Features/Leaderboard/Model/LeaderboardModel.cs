using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Recreo.Leaderboard
{
    /// One row of the Challenge leaderboard (D41). Public fields so JsonUtility can save it.
    [Serializable]
    public class LeaderboardEntry
    {
        public string nickname;
        public int score;
        /// When the score was set (DateTime.Ticks, the device's clock).
        public long dateTicks;
        /// The order entries were added in: breaks a tie between scores set at the same moment.
        public int order;

        public DateTime Date => new(dateTicks);

        public LeaderboardEntry Copy() => new() { nickname = nickname, score = score, dateTicks = dateTicks, order = order };
    }

    /// The rules of the device-only Challenge leaderboard (D41): the top 10 scores, one entry per nickname (matched
    /// ignoring upper and lower case, keeping that nickname's best score), highest score first, and on a tie the older
    /// score first. A score of 0 is never entered.
    public class LeaderboardModel
    {
        public const int Capacity = 10;

        readonly List<LeaderboardEntry> entries;

        public LeaderboardModel(IEnumerable<LeaderboardEntry> saved)
        {
            entries = (saved ?? Enumerable.Empty<LeaderboardEntry>())
                .Where(entry => entry != null && !string.IsNullOrWhiteSpace(entry.nickname))
                .Select(entry => entry.Copy())
                .ToList();
            SortAndTrim();
        }

        /// Best first, at most Capacity rows.
        public IReadOnlyList<LeaderboardEntry> Entries => entries;

        /// Enters a run's score. Returns its rank (1 = top) when it was saved, or 0 when it wasn't: a score of 0, a score
        /// that doesn't beat this nickname's best, or one too low for the top 10.
        public int Submit(string nickname, int score, DateTime when)
        {
            var name = NicknameRules.Clean(nickname);
            if (score <= 0 || name.Length == 0) return 0;

            var existing = entries.FirstOrDefault(entry => SameName(entry.nickname, name));
            if (existing != null)
            {
                if (score <= existing.score) return 0; // a tie goes to the older score
                entries.Remove(existing);
            }

            var added = new LeaderboardEntry
            {
                nickname = name,
                score = score,
                dateTicks = when.Ticks,
                order = entries.Count == 0 ? 0 : entries.Max(entry => entry.order) + 1
            };
            entries.Add(added);
            SortAndTrim();
            var index = entries.IndexOf(added);
            return index < 0 ? 0 : index + 1;
        }

        /// Whether a score could place on this board (for some player): positive, and either the board has room or it
        /// beats the lowest entry. Used to decide whether to ask for a nickname at the end of a Challenge run.
        public bool CanEnter(int score) =>
            score > 0 && (entries.Count < Capacity || score > entries[entries.Count - 1].score);

        /// The nickname's rank (1 = top), or 0 when it isn't on the board.
        public int RankOf(string nickname)
        {
            var name = NicknameRules.Clean(nickname);
            var index = entries.FindIndex(entry => SameName(entry.nickname, name));
            return index + 1;
        }

        public static bool SameName(string a, string b) =>
            string.Equals(NicknameRules.Clean(a), NicknameRules.Clean(b), StringComparison.OrdinalIgnoreCase);

        void SortAndTrim()
        {
            var sorted = entries.OrderByDescending(entry => entry.score)
                .ThenBy(entry => entry.dateTicks)
                .ThenBy(entry => entry.order)
                .Take(Capacity)
                .ToList();
            entries.Clear();
            entries.AddRange(sorted);
        }
    }

    /// Writes and reads the leaderboard as JSON (one PlayerPrefs value). A damaged value reads as an empty board.
    public static class LeaderboardJson
    {
        [Serializable]
        class Saved
        {
            public List<LeaderboardEntry> entries = new();
        }

        public static string Write(IEnumerable<LeaderboardEntry> entries) =>
            JsonUtility.ToJson(new Saved { entries = entries.Select(entry => entry.Copy()).ToList() });

        public static List<LeaderboardEntry> Read(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<LeaderboardEntry>();
            try
            {
                return JsonUtility.FromJson<Saved>(json)?.entries ?? new List<LeaderboardEntry>();
            }
            catch (ArgumentException)
            {
                return new List<LeaderboardEntry>();
            }
        }
    }
}
