using System;
using System.Collections.Generic;
using System.Linq;

namespace Recreo.Progress
{
    /// A level's best result on this device (D38): the best total score and, separately, the most stars.
    public readonly struct LevelBest : IEquatable<LevelBest>
    {
        public readonly int Total;
        public readonly int Stars;

        public LevelBest(int total, int stars)
        {
            Total = total;
            Stars = stars;
        }

        public bool Equals(LevelBest other) => Total == other.Total && Stars == other.Stars;
        public override bool Equals(object obj) => obj is LevelBest other && Equals(other);
        public override int GetHashCode() => Total * 31 + Stars;
    }

    /// What a finished level did to the bests, for the results card.
    public readonly struct PersonalBestResult
    {
        /// The level's best total after this result.
        public readonly int BestTotal;
        /// This result's total beat the level's previous best (a first finish with points counts too).
        public readonly bool IsNewBest;
        /// Best stars summed over all levels, before and after this result (for the rank title).
        public readonly int StarsBefore;
        public readonly int StarsAfter;

        public PersonalBestResult(int bestTotal, bool isNewBest, int starsBefore, int starsAfter)
        {
            BestTotal = bestTotal;
            IsNewBest = isNewBest;
            StarsBefore = starsBefore;
            StarsAfter = starsAfter;
        }
    }

    /// The rules for personal bests (D38): a best only ever goes up, and the total and the stars are kept
    /// separately, so a fast run with fewer stars never lowers the stars. Saved through IPersonalBestStore.
    public class PersonalBests
    {
        readonly IPersonalBestStore store;

        public PersonalBests(IPersonalBestStore store) => this.store = store;

        /// Best stars summed over every level played (0 to 9 with three levels).
        public int TotalStars => store.All.Values.Sum(best => best.Stars);

        public LevelBest For(int levelNumber) =>
            store.All.TryGetValue(levelNumber, out var best) ? best : default;

        public PersonalBestResult Submit(int levelNumber, int total, int stars)
        {
            var starsBefore = TotalStars;
            var hadBest = store.All.TryGetValue(levelNumber, out var previous);
            var updated = new LevelBest(Math.Max(previous.Total, total), Math.Max(previous.Stars, stars));
            if (!hadBest || !updated.Equals(previous)) store.Save(levelNumber, updated);

            return new PersonalBestResult(updated.Total, total > previous.Total, starsBefore, TotalStars);
        }
    }

    /// Writes and reads the bests as one short text, "level:total:stars" per level, separated by ";"
    /// (for example "1:96:3;2:172:3"), so they fit in one PlayerPrefs value.
    public static class PersonalBestFormat
    {
        public static string Write(IReadOnlyDictionary<int, LevelBest> bests) =>
            string.Join(";", bests.OrderBy(pair => pair.Key)
                .Select(pair => $"{pair.Key}:{pair.Value.Total}:{pair.Value.Stars}"));

        /// Unreadable parts are skipped, so a damaged value can't stop the game.
        public static Dictionary<int, LevelBest> Parse(string text)
        {
            var bests = new Dictionary<int, LevelBest>();
            if (string.IsNullOrEmpty(text)) return bests;

            foreach (var part in text.Split(';'))
            {
                var fields = part.Split(':');
                if (fields.Length != 3) continue;
                if (!int.TryParse(fields[0], out var level) || !int.TryParse(fields[1], out var total) ||
                    !int.TryParse(fields[2], out var stars)) continue;
                bests[level] = new LevelBest(total, stars);
            }
            return bests;
        }
    }
}
