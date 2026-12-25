using System;

namespace Recreo.Town
{
    /// What a town spot shows (28 Nov 2026).
    public readonly struct SpotState : IEquatable<SpotState>
    {
        /// The player may enter it.
        public readonly bool Unlocked;
        /// Its level has been finished at least once.
        public readonly bool Finished;
        /// Its litter is gone (the level's goal was reached).
        public readonly bool Cleaned;
        /// Its level's best stars (0-3); 0 for Challenge.
        public readonly int Stars;

        public SpotState(bool unlocked, bool finished, bool cleaned, int stars)
        {
            Unlocked = unlocked;
            Finished = finished;
            Cleaned = cleaned;
            Stars = stars;
        }

        public bool Equals(SpotState other) =>
            Unlocked == other.Unlocked && Finished == other.Finished && Cleaned == other.Cleaned && Stars == other.Stars;
        public override bool Equals(object obj) => obj is SpotState other && Equals(other);
        public override int GetHashCode() => (Unlocked ? 1 : 0) | (Finished ? 2 : 0) | (Cleaned ? 4 : 0) | (Stars << 3);
        public override string ToString() => $"Unlocked {Unlocked}, Finished {Finished}, Cleaned {Cleaned}, Stars {Stars}";
    }

    /// What a spot's name chip shows after its badge and name (D91, 9 Dec 2026).
    public enum SpotChipStatus
    {
        /// Open and not yet finished: the badge and the name only.
        Open,
        /// Not open yet: a lock.
        Locked,
        /// A level finished at least once: its best stars, 0–3.
        Stars,
        /// The recycling corner once a Challenge score is saved: a trophy and the best score.
        Best,
    }

    public readonly struct SpotChip : IEquatable<SpotChip>
    {
        public readonly SpotChipStatus Status;
        /// The best stars (Stars) or the best Challenge score (Best); 0 otherwise.
        public readonly int Value;

        public SpotChip(SpotChipStatus status, int value)
        {
            Status = status;
            Value = value;
        }

        public bool Equals(SpotChip other) => Status == other.Status && Value == other.Value;
        public override bool Equals(object obj) => obj is SpotChip other && Equals(other);
        public override int GetHashCode() => ((int)Status * 397) ^ Value;
        public override string ToString() => $"{Status} {Value}";
    }

    /// The town's rules (28 Nov 2026): a plain function of the saved personal bests, so the town needs no save data of
    /// its own and resetting progress resets the town too.
    /// - The first level's spot is always open; each later level's spot opens once the level before it has been finished
    ///   (any result, so a beta tester is never stuck).
    /// - A spot is clean once its level has been finished with at least `cleanStars` stars (TownConfig, default 1).
    /// - The recycling corner (Challenge) opens once the last Journey level has been finished; it is clean once a
    ///   Challenge score has been saved.
    public static class TownRules
    {
        /// levelNumber is 1-based. finished(n) says whether level n has a saved best; stars(n) is its best stars.
        public static SpotState ForLevel(int levelNumber, Func<int, bool> finished, Func<int, int> stars, int cleanStars)
        {
            if (finished == null) throw new ArgumentNullException(nameof(finished));
            if (stars == null) throw new ArgumentNullException(nameof(stars));
            var unlocked = levelNumber <= 1 || finished(levelNumber - 1);
            var done = finished(levelNumber);
            var best = done ? Math.Max(0, stars(levelNumber)) : 0;
            return new SpotState(unlocked, done, done && best >= Math.Max(0, cleanStars), best);
        }

        /// The recycling corner: open after the last Journey level (lastLevelNumber) has been finished.
        public static SpotState ForChallenge(int lastLevelNumber, Func<int, bool> finished, int challengeBest)
        {
            if (finished == null) throw new ArgumentNullException(nameof(finished));
            var unlocked = finished(lastLevelNumber);
            var played = challengeBest > 0;
            return new SpotState(unlocked, played, played, 0);
        }

        /// Amy, the passer-by, is in the town to be talked to once the last level has been finished (D129). A device may
        /// remember the finished Journey without the levels' results (saved before v1.4), so either counts.
        public static bool AmyIsHere(int lastLevelNumber, Func<int, bool> finished, bool journeyFinished, bool previewing) =>
            previewing || journeyFinished || finished(lastLevelNumber);

        /// D93 (10 Dec 2026): the main menu shows Journey and Challenge in place of the one Play once the recycling corner
        /// is open, the same rule, so the menu and the town always agree. False without a last level (lastLevelNumber 0).
        public static bool JourneyAndChallengeOnMenu(int lastLevelNumber, Func<int, bool> finished) =>
            lastLevelNumber >= 1 && finished != null && ForChallenge(lastLevelNumber, finished, 0).Unlocked;

        /// What a spot's name chip shows (D91, 9 Dec 2026): a lock while the spot is locked; once a level is finished, its
        /// best stars; once a Challenge score is saved, that best score (the developer's choice: a trophy and the score);
        /// otherwise nothing after the name.
        public static SpotChip ChipFor(SpotState state, bool isChallenge, int challengeBest)
        {
            if (!state.Unlocked) return new SpotChip(SpotChipStatus.Locked, 0);
            if (!state.Finished) return new SpotChip(SpotChipStatus.Open, 0);
            return isChallenge
                ? new SpotChip(SpotChipStatus.Best, Math.Max(0, challengeBest))
                : new SpotChip(SpotChipStatus.Stars, Math.Max(0, Math.Min(3, state.Stars)));
        }

        /// The spot the town's path points to (28 Nov 2026, Iteration 51): the first one, in play order (Level 1, 2, 3, then the
        /// recycling corner), that is open and still dirty. -1 when every open spot is clean.
        public static int NextSpot(System.Collections.Generic.IReadOnlyList<SpotState> inPlayOrder)
        {
            if (inPlayOrder == null) return -1;
            for (var i = 0; i < inPlayOrder.Count; i++)
                if (inPlayOrder[i].Unlocked && !inPlayOrder[i].Cleaned) return i;
            return -1;
        }
    }
}
