using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Everything the results screen and the achievements need to know about a finished level.
    public readonly struct LevelResult
    {
        public readonly int LevelNumber;
        public readonly int ItemsScore;
        public readonly int TimeBonus;
        public readonly int Stars;
        public readonly bool AllFirstTry;
        public readonly bool GuideShown;
        public readonly float RemainingSeconds;
        public readonly float LimitSeconds;
        public readonly int WrongDrops;
        public readonly int TotalDrops;
        /// Items that disappeared before they were sorted (D27).
        public readonly int Missed;

        public LevelResult(int levelNumber, int itemsScore, int timeBonus, int stars, bool allFirstTry,
            bool guideShown, float remainingSeconds, float limitSeconds, int wrongDrops = 0, int totalDrops = 0,
            int missed = 0)
        {
            LevelNumber = levelNumber;
            ItemsScore = itemsScore;
            TimeBonus = timeBonus;
            Stars = stars;
            AllFirstTry = allFirstTry;
            GuideShown = guideShown;
            RemainingSeconds = remainingSeconds;
            LimitSeconds = limitSeconds;
            WrongDrops = wrongDrops;
            TotalDrops = totalDrops;
            Missed = missed;
        }

        public int Total => ItemsScore + TimeBonus;
        public int ContaminationPercent => Contamination.Percent(WrongDrops, TotalDrops);

        /// Stars come from first-try accuracy only; the timer affects the score, not the stars (D11).
        public static LevelResult Create(LevelModel level, int itemsScore, LevelTimer timer, ScoringConfig scoring) =>
            new(level.LevelNumber, itemsScore, timer.TimeBonus(scoring.TimeBonusPerSecond),
                StarRating.Calculate(level.FirstTryAccuracy, scoring), level.AllFirstTry, level.GuideShown,
                timer.RemainingSeconds, timer.LimitSeconds, level.WrongDropCount, level.DropCount, level.MissedCount);
    }
}
