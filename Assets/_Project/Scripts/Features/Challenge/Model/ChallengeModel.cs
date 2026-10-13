using System;
using System.Collections.Generic;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Challenge
{
    /// Rules for one Challenge run (M3): items from the whole pool in shuffled rounds, all four bins,
    /// points and extra time for first-try sorts, and a life lost for every wrong drop.
    public class ChallengeModel
    {
        readonly ShuffleBag<WasteItemData> bag;
        readonly ChallengeConfig config;
        readonly ScoreModel score;
        int wrongAttemptsOnCurrent;

        public ChallengeModel(IReadOnlyList<WasteItemData> pool, ChallengeConfig config, ScoreModel score, Random random)
        {
            this.config = config;
            this.score = score;

            bag = new ShuffleBag<WasteItemData>(pool, random);
            LivesLeft = config.Lives;
            score.Reset();
            CurrentItem = bag.Next();
        }

        public WasteItemData CurrentItem { get; private set; }
        public int LivesLeft { get; private set; }
        public bool IsOutOfLives => LivesLeft <= 0;
        public int Score => score.Value;
        /// Items sorted right on the first try.
        public int FirstTryCount { get; private set; }
        /// Items sorted, whatever the attempt.
        public int SortedCount { get; private set; }
        public int WrongDropCount { get; private set; }
        public int DropCount => SortedCount + WrongDropCount;

        public ChallengeSortResult Sort(WasteCategory chosen)
        {
            if (IsOutOfLives) throw new InvalidOperationException("The run is over.");

            var item = CurrentItem;
            var attempt = wrongAttemptsOnCurrent + 1;

            if (chosen == item.Category)
            {
                var firstTry = attempt == 1;
                var points = firstTry ? config.PointsPerFirstTry : 0;
                if (firstTry) FirstTryCount++;
                SortedCount++;
                wrongAttemptsOnCurrent = 0;
                score.Add(points);
                CurrentItem = bag.Next();
                return new ChallengeSortResult(SortResult.ForCorrect(item, attempt, points),
                    firstTry ? config.SecondsPerFirstTry : 0f, LivesLeft);
            }

            wrongAttemptsOnCurrent++;
            WrongDropCount++;
            LivesLeft--;
            // The mistake has already cost a life, so the guide shows the right bin straight away.
            return new ChallengeSortResult(SortResult.ForWrong(item, attempt, true), 0f, LivesLeft);
        }
    }

    public readonly struct ChallengeSortResult
    {
        public readonly SortResult Sort;
        public readonly float SecondsAdded;
        public readonly int LivesLeft;

        public ChallengeSortResult(SortResult sort, float secondsAdded, int livesLeft)
        {
            Sort = sort;
            SecondsAdded = secondsAdded;
            LivesLeft = livesLeft;
        }

        public bool OutOfLives => LivesLeft <= 0;
    }
}
