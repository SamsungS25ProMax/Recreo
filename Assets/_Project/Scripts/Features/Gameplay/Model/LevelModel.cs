using System;
using System.Collections.Generic;
using System.Linq;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Runtime state and rules for one level: the shuffled order the items appear in, points per attempt, when
    /// to guide, missed items, first-try accuracy, and since D89 the batches lost to contaminated bins and the list of
    /// mistakes for the results. Which items are on screen, and for how long, is the ItemField's job (D27).
    public class LevelModel
    {
        /// The final rush's points (D119): its message says "double".
        public const int RushPoints = 2;
        // D118: look-alike items come after this share of the order.
        const double TrickyFrom = 0.35;

        readonly List<WasteItemData> queue;
        readonly ScoringConfig scoring;
        readonly ScoreModel score;
        int nextIndex;
        FieldItem mysteryOnScreen;
        readonly SkillMultiplier multiplier = new();
        readonly List<WasteItemData> mistakes = new();

        public LevelModel(LevelData data, ScoringConfig scoring, ScoreModel score, Random random)
        {
            Data = data;
            this.scoring = scoring;
            this.score = score;

            queue = data.Items.OrderBy(item =>
                item.IsTricky ? TrickyFrom + (1 - TrickyFrom) * random.NextDouble() : random.NextDouble()).ToList();
            score.Reset();
        }

        public LevelData Data { get; }
        public int LevelNumber => Data.LevelNumber;
        public int BinCount => Data.Categories.Count;
        public int ItemCount => queue.Count;
        /// Items handed out to the screen so far.
        public int SpawnedCount => nextIndex;
        public int SortedCount { get; private set; }
        public int FirstTryCorrectCount { get; private set; }
        /// The skill check's reward (D56): its multiplier and the sorts it has left.
        public SkillMultiplier Multiplier => multiplier;
        /// Items that disappeared before they were sorted (D27).
        public int MissedCount { get; private set; }
        /// True once the guide has been shown for any item in this level.
        public bool GuideShown { get; private set; }
        public bool AllFirstTry => ItemCount > 0 && FirstTryCorrectCount == ItemCount;
        /// Every item has been sorted or missed.
        public bool IsComplete => SortedCount + MissedCount >= ItemCount;
        /// The final rush has begun (D119): the first of the level's last Rush Items has come out.
        public bool InRush => Data.RushItems > 0 && nextIndex > ItemCount - Data.RushItems;

        /// The pace right now (D118): from the level's start values to its full ones by the end, or by the rush.
        public int MaxOnScreen => InRush ? Data.RushMaxOnScreen
            : (int)Math.Round(Data.StartMaxOnScreen + (Data.MaxOnScreen - Data.StartMaxOnScreen) * Progress,
                MidpointRounding.AwayFromZero);
        public float LifetimeSeconds => InRush ? Data.StartLifetimeSeconds
            : (float)(Data.StartLifetimeSeconds + (Data.ItemLifetimeSeconds - Data.StartLifetimeSeconds) * Progress);
        public float SpawnDelaySeconds => InRush ? Data.RushSpawnDelaySeconds : Data.SpawnDelaySeconds;

        double Progress => Math.Min(1.0, (SortedCount + MissedCount) / Math.Max(1.0, ItemCount - Data.RushItems));

        /// The player ended the level from the pause menu (D49); it doesn't count as finishing it.
        public bool EndedEarly { get; private set; }
        /// D89: bins cleaned after they were contaminated, and what their batches cost.
        public int ContaminatedBins { get; private set; }
        public int ItemsLost { get; private set; }
        public int PointsLost { get; private set; }
        /// D89: the items the player dropped in a wrong bin or let run out, each once, in the order it happened (the
        /// results' mistakes list). Items counted as missed by End Game (D49) are not in it.
        public IReadOnlyList<WasteItemData> Mistakes => mistakes;

        /// Items sorted correctly on the first try ÷ items in the level. Drives the star rating. A missed item
        /// was never right first time, so it lowers this like a mistake does.
        public float FirstTryAccuracy => ItemCount == 0 ? 0f : (float)FirstTryCorrectCount / ItemCount;

        /// The next item to show, or null when every item has appeared.
        public WasteItemData TakeNext() => nextIndex < queue.Count ? queue[nextIndex++] : null;

        public SortResult Sort(FieldItem item, WasteCategory chosen)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsComplete) throw new InvalidOperationException("The level is already complete.");

            var attempt = item.WrongAttempts + 1;
            if (chosen == item.Data.Category)
            {
                // A rescued item (D54) earns part of its points and never counts as a first try.
                var firstTry = attempt == 1 && !item.Rescued;
                var points = scoring.PointsForAttempt(attempt);
                if (item.Rescued)
                    points = (int)Math.Round(points * scoring.RescuePointsFactor, MidpointRounding.AwayFromZero);
                // A mystery item sorted right first time (D52) adds a few points.
                var mystery = firstTry && item.IsMystery;
                if (mystery) points += scoring.MysteryBonusPoints;
                if (InRush) points *= RushPoints;
                // A skill check reward (D56) multiplies the points of the next few sorts that earn any.
                points = multiplier.Apply(points, out var used);
                if (firstTry) FirstTryCorrectCount++;
                SortedCount++;
                if (mysteryOnScreen == item) mysteryOnScreen = null;
                score.Add(points);
                return SortResult.ForCorrect(item.Data, item.Rescued ? Math.Max(2, attempt) : attempt, points, mystery,
                    used);
            }

            item.WrongAttempts++;
            AddMistake(item.Data);
            var showGuide = ShouldGuide(item.WrongAttempts);
            GuideShown |= showGuide;
            return SortResult.ForWrong(item.Data, attempt, showGuide);
        }

        /// "End the game" from the pause menu (D49): every item not yet sorted (on screen or still to come) counts as
        /// missed, so the level is complete and its stars reflect what was sorted. Does nothing once complete.
        public void EndEarly()
        {
            if (IsComplete) return;

            MissedCount = ItemCount - SortedCount;
            nextIndex = queue.Count;
            EndedEarly = true;
        }

        /// The item disappeared before it was sorted: no points, and it can't count as a first try.
        public void Miss(FieldItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsComplete) throw new InvalidOperationException("The level is already complete.");

            MissedCount++;
            AddMistake(item.Data);
            if (mysteryOnScreen == item) mysteryOnScreen = null;
        }

        /// D89: a contaminated bin was cleaned and its batch went to landfill: its points come off the score (never below
        /// 0) and the loss is kept for the results. A batch with nothing in it still counts as a contaminated bin.
        /// Returns the points actually taken off.
        public int ForfeitBatch(BatchLoss loss)
        {
            var points = Math.Min(Math.Max(0, loss.Points), Math.Max(0, score.Value));
            if (points > 0) score.Add(-points);
            ContaminatedBins++;
            ItemsLost += Math.Max(0, loss.Items);
            PointsLost += points;
            return points;
        }

        void AddMistake(WasteItemData data)
        {
            if (data != null && !mistakes.Contains(data)) mistakes.Add(data);
        }

        /// The skill check's reward (D56): hits picks the multiplier from ScoringConfig, for its number of sorts. A new
        /// reward replaces the old one; 0 hits gives none. Returns the multiplier (1 when none).
        public float ApplySkillReward(int hits)
        {
            multiplier.Set(SkillMultiplier.For(scoring.SkillMultipliers, hits), scoring.SkillMultiplierSorts);
            return multiplier.Value;
        }

        /// A new item may be a mystery item (D52): not in the warm-up level, never two at once, and only when roll
        /// (0 to 1) is under 1 in MysteryOneIn. Returns true when it became one.
        public bool TryMakeMystery(FieldItem item, double roll)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsComplete || item.IsMystery || item.IsGolden || mysteryOnScreen != null) return false;
            if (LevelNumber < scoring.MysteryFromLevel || scoring.MysteryOneIn <= 0) return false;
            if (roll >= 1.0 / scoring.MysteryOneIn) return false;

            item.IsMystery = true;
            mysteryOnScreen = item;
            return true;
        }

        // Guide on the mistake that leaves only the correct bin untried, so the
        // explanation arrives before the answer is forced by elimination (D7a).
        bool ShouldGuide(int wrongAttempts) => wrongAttempts >= Math.Max(1, BinCount - 1);
    }
}
