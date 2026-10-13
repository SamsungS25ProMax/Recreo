using System;
using System.Collections.Generic;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Runtime state and rules for one level: the shuffled item queue, retries,
    /// points per attempt, when to guide, first-try accuracy and the contamination rate.
    public class LevelModel
    {
        readonly List<WasteItemData> queue;
        readonly ScoringConfig scoring;
        readonly ScoreModel score;
        int wrongAttemptsOnCurrent;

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
        public int SortedCount { get; private set; }
        public int FirstTryCorrectCount { get; private set; }
        /// Drops into a wrong bin. Each one would have contaminated that bin (M1).
        public int WrongDropCount { get; private set; }
        /// Every drop into a bin, right or wrong.
        public int DropCount => SortedCount + WrongDropCount;
        /// True once the guide has been shown for any item in this level.
        public bool GuideShown { get; private set; }
        public bool AllFirstTry => ItemCount > 0 && FirstTryCorrectCount == ItemCount;
        public bool IsComplete => SortedCount >= queue.Count;
        public WasteItemData CurrentItem => IsComplete ? null : queue[SortedCount];

        /// Items sorted correctly on the first try ÷ items in the level. Drives the star rating.
        public float FirstTryAccuracy => ItemCount == 0 ? 0f : (float)FirstTryCorrectCount / ItemCount;

        /// Wrong drops ÷ all drops (M1).
        public float ContaminationRate => Contamination.Rate(WrongDropCount, DropCount);

        public SortResult Sort(WasteCategory chosen)
        {
            if (IsComplete) throw new InvalidOperationException("The level is already complete.");

            var item = CurrentItem;
            var attempt = wrongAttemptsOnCurrent + 1;

            if (chosen == item.Category)
            {
                var points = scoring.PointsForAttempt(attempt);
                if (attempt == 1) FirstTryCorrectCount++;
                SortedCount++;
                wrongAttemptsOnCurrent = 0;
                score.Add(points);
                return SortResult.ForCorrect(item, attempt, points);
            }

            wrongAttemptsOnCurrent++;
            WrongDropCount++;
            var showGuide = ShouldGuide(wrongAttemptsOnCurrent);
            GuideShown |= showGuide;
            return SortResult.ForWrong(item, attempt, showGuide);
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
