using System;
using System.Collections.Generic;
using Recreo.Challenge;
using Recreo.Core;
using Recreo.Gameplay;
using Recreo.RecyclingGuide;
using Recreo.Town;
using Recreo.Tutorial;

namespace Recreo.Achievements
{
    /// Unlock rules for every achievement (D12). Listens to gameplay events on the EventBus, so
    /// gameplay code never refers to achievements. The handlers are public so tests can call them directly.
    public class AchievementTracker : IDisposable
    {
        public const int StreakTarget = 5;
        public const int TrickyTarget = 5;
        public const int ChallengeChampionScore = 200;

        readonly IAchievementStore store;
        int streak;
        int trickyFirstTry;
        // By level number, so playing a level again (D34) doesn't count it twice.
        readonly HashSet<int> levelsCompleted = new();
        readonly HashSet<int> threeStarLevels = new();

        public AchievementTracker(IAchievementStore store) => this.store = store;

        /// Raised once per achievement, the first time it unlocks on this device.
        public event Action<string> Unlocked;

        public void Attach()
        {
            EventBus<PlayStarted>.Subscribe(OnPlayStarted);
            EventBus<ItemSorted>.Subscribe(OnItemSorted);
            EventBus<ItemMissed>.Subscribe(OnItemMissed);
            EventBus<LevelCompleted>.Subscribe(OnLevelCompleted);
            EventBus<GuideCardUnlocked>.Subscribe(OnGuideCardUnlocked);
            EventBus<ChallengeFinished>.Subscribe(OnChallengeFinished);
            EventBus<TutorialCompleted>.Subscribe(OnTutorialCompleted);
            EventBus<BenchRested>.Subscribe(OnBenchRested);
        }

        public void Dispose()
        {
            EventBus<PlayStarted>.Unsubscribe(OnPlayStarted);
            EventBus<ItemSorted>.Unsubscribe(OnItemSorted);
            EventBus<ItemMissed>.Unsubscribe(OnItemMissed);
            EventBus<LevelCompleted>.Unsubscribe(OnLevelCompleted);
            EventBus<GuideCardUnlocked>.Unsubscribe(OnGuideCardUnlocked);
            EventBus<ChallengeFinished>.Unsubscribe(OnChallengeFinished);
            EventBus<TutorialCompleted>.Unsubscribe(OnTutorialCompleted);
            EventBus<BenchRested>.Unsubscribe(OnBenchRested);
        }

        /// A play starts at Level 1 or a Challenge run starts; "in one play" counts start again.
        public void OnPlayStarted(PlayStarted evt)
        {
            streak = 0;
            trickyFirstTry = 0;
            levelsCompleted.Clear();
            threeStarLevels.Clear();
        }

        public void OnItemSorted(ItemSorted evt)
        {
            // The tutorial's practice sorts (D81) count for nothing.
            if (evt.Practice) return;
            if (evt.Correct) Unlock(AchievementIds.FirstSort);

            if (evt.FirstTryCorrect)
            {
                streak++;
                if (evt.IsTricky) trickyFirstTry++;
            }
            else
            {
                streak = 0; // a mistake, or a correct sort that needed retries, breaks the streak
            }

            if (streak >= StreakTarget) Unlock(AchievementIds.Streak5);
            if (trickyFirstTry >= TrickyTarget) Unlock(AchievementIds.TrickyMaster);
        }

        /// An item that disappeared breaks the first-try streak, like a mistake (D27).
        public void OnItemMissed(ItemMissed evt)
        {
            if (!evt.Practice) streak = 0;
        }

        public void OnLevelCompleted(LevelCompleted evt)
        {
            var result = evt.Result;
            // A level ended from the pause menu wasn't finished (D49): it counts for none of these.
            if (result.EndedEarly) return;
            levelsCompleted.Add(result.LevelNumber);
            if (result.Stars == 3) threeStarLevels.Add(result.LevelNumber);

            if (result.AllFirstTry) Unlock(AchievementIds.PerfectLevel);
            if (result.LimitSeconds > 0f && result.RemainingSeconds >= result.LimitSeconds / 2f)
                Unlock(AchievementIds.SpeedSorter);

            if (!evt.IsFinalLevel) return;

            Unlock(AchievementIds.FinishAll);
            if (!result.GuideShown) Unlock(AchievementIds.NoHints);
            if (levelsCompleted.Count == evt.TotalLevels && threeStarLevels.Count == evt.TotalLevels)
                Unlock(AchievementIds.ThreeStarsAll);
        }

        public void OnGuideCardUnlocked(GuideCardUnlocked evt)
        {
            if (evt.IsComplete) Unlock(AchievementIds.GuideComplete);
        }

        public void OnChallengeFinished(ChallengeFinished evt)
        {
            if (evt.Score >= ChallengeChampionScore) Unlock(AchievementIds.ChallengeChampion);
        }

        /// The player walked through the practice room's door (D81).
        public void OnTutorialCompleted(TutorialCompleted evt) => Unlock(AchievementIds.TutorialDone);

        /// More than 5 seconds on the town's bench (D126).
        public void OnBenchRested(BenchRested evt) => Unlock(AchievementIds.LazyBoy);

        void Unlock(string id)
        {
            if (store.Unlock(id)) Unlocked?.Invoke(id);
        }
    }
}
