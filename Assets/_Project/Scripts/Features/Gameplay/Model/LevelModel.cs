using System;
using System.Collections.Generic;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Runtime state and rules for one level: the shuffled order the items appear in, points per attempt, when
    /// to guide, missed items, first-try accuracy and the contamination rate. Which items are on screen, and
    /// for how long, is the ItemField's job (D27).
    public class LevelModel
    {
        readonly List<WasteItemData> queue;
        readonly ScoringConfig scoring;
        readonly ScoreModel score;
        int nextIndex;

        public LevelModel(LevelData data, ScoringConfig scoring, ScoreModel score, Random random)
        {
            Data = data;
            this.scoring = scoring;
            this.score = score;

            queue = new List<WasteItemData>(data.Items);
            Shuffle(queue, random);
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
        /// Drops into a wrong bin. Each one would have contaminated that bin (M1).
        public int WrongDropCount { get; private set; }
        /// Items that disappeared before they were sorted (D27).
        public int MissedCount { get; private set; }
        /// Every drop into a bin, right or wrong. Missed items are not drops.
        public int DropCount => SortedCount + WrongDropCount;
        /// True once the guide has been shown for any item in this level.
        public bool GuideShown { get; private set; }
        public bool AllFirstTry => ItemCount > 0 && FirstTryCorrectCount == ItemCount;
        /// Every item has been sorted or missed.
        public bool IsComplete => SortedCount + MissedCount >= ItemCount;

        /// Items sorted correctly on the first try ÷ items in the level. Drives the star rating. A missed item
        /// was never right first time, so it lowers this like a mistake does.
        public float FirstTryAccuracy => ItemCount == 0 ? 0f : (float)FirstTryCorrectCount / ItemCount;

        /// Wrong drops ÷ all drops (M1).
        public float ContaminationRate => Contamination.Rate(WrongDropCount, DropCount);

        /// Each bin's own contamination rate, for the meters on the bins (D39).
        public BinContamination PerBin { get; } = new();

        /// The next item to show, or null when every item has appeared.
        public WasteItemData TakeNext() => nextIndex < queue.Count ? queue[nextIndex++] : null;

        public SortResult Sort(FieldItem item, WasteCategory chosen)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsComplete) throw new InvalidOperationException("The level is already complete.");

            var attempt = item.WrongAttempts + 1;
            if (chosen == item.Data.Category)
            {
                var points = scoring.PointsForAttempt(attempt);
                if (attempt == 1) FirstTryCorrectCount++;
                SortedCount++;
                PerBin.Record(chosen, false);
                score.Add(points);
                return SortResult.ForCorrect(item.Data, attempt, points);
            }

            item.WrongAttempts++;
            WrongDropCount++;
            PerBin.Record(chosen, true);
            var showGuide = ShouldGuide(item.WrongAttempts);
            GuideShown |= showGuide;
            return SortResult.ForWrong(item.Data, attempt, showGuide);
        }

        /// The item disappeared before it was sorted: no points, and it can't count as a first try.
        public void Miss(FieldItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsComplete) throw new InvalidOperationException("The level is already complete.");

            MissedCount++;
        }

        // Guide on the mistake that leaves only the correct bin untried, so the
        // explanation arrives before the answer is forced by elimination (D7a).
        bool ShouldGuide(int wrongAttempts) => wrongAttempts >= Math.Max(1, BinCount - 1);

        static void Shuffle(List<WasteItemData> list, Random random)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
