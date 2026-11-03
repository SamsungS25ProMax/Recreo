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
        /// Items that disappeared before they were sorted (D27), and since D49 those left when the level was ended.
        public readonly int Missed;
        /// The player ended the level from the pause menu (D49): no time bonus, and it doesn't count as finishing it
        /// (no personal best, no finish achievements, no Journey mark).
        public readonly bool EndedEarly;

        public LevelResult(int levelNumber, int itemsScore, int timeBonus, int stars, bool allFirstTry,
            bool guideShown, float remainingSeconds, float limitSeconds, int missed = 0, bool endedEarly = false)
        {
            LevelNumber = levelNumber;
            ItemsScore = itemsScore;
            TimeBonus = timeBonus;
            Stars = stars;
            AllFirstTry = allFirstTry;
            GuideShown = guideShown;
            RemainingSeconds = remainingSeconds;
            LimitSeconds = limitSeconds;
            Missed = missed;
            EndedEarly = endedEarly;
        }

        public int Total => ItemsScore + TimeBonus;

        /// Stars come from first-try accuracy only; the timer affects the score, not the stars (D11). An ended level
        /// gets no time bonus (D49).
        public static LevelResult Create(LevelModel level, int itemsScore, LevelTimer timer, ScoringConfig scoring) =>
            new(level.LevelNumber, itemsScore, level.EndedEarly ? 0 : timer.TimeBonus(scoring.TimeBonusPerSecond),
                StarRating.Calculate(level.FirstTryAccuracy, scoring), level.AllFirstTry, level.GuideShown,
                timer.RemainingSeconds, timer.LimitSeconds, level.MissedCount, level.EndedEarly);
    }
}
