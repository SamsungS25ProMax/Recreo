using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Gameplay;
using Recreo.RecyclingGuide;

namespace Recreo.Tests
{
    public class AchievementTrackerTests
    {
        InMemoryAchievementStore store;
        AchievementTracker tracker;
        List<string> unlocked;

        [SetUp]
        public void SetUp()
        {
            store = new InMemoryAchievementStore();
            tracker = new AchievementTracker(store);
            unlocked = new List<string>();
            tracker.Unlocked += unlocked.Add;
            tracker.OnPlayStarted(new PlayStarted());
        }

        // D126: more than five seconds on the town's bench
        [Test]
        public void BenchRested_UnlocksLazyBoy()
        {
            tracker.OnBenchRested(new Town.BenchRested());
            CollectionAssert.AreEqual(new[] { AchievementIds.LazyBoy }, unlocked);
        }

        static ItemSorted FirstTry(bool tricky = false) => new(true, 1, false, tricky);
        static ItemSorted SecondTry(bool tricky = false) => new(true, 2, false, tricky);
        static ItemSorted Wrong(bool guide = false) => new(false, 1, guide, false);

        static LevelCompleted Level(int number, int stars = 3, bool allFirstTry = true, bool guideShown = false,
            float remaining = 10f, float limit = 60f, int totalLevels = 3, bool endedEarly = false) =>
            new(new LevelResult(number, 80, (int)remaining, stars, allFirstTry, guideShown, remaining, limit,
                    endedEarly: endedEarly),
                totalLevels, number == totalLevels);

        void Sort(int times, ItemSorted evt)
        {
            for (var i = 0; i < times; i++) tracker.OnItemSorted(evt);
        }

        // A missed item breaks the streak (D27)

        [Test]
        public void Streak_IsBrokenByAMissedItem()
        {
            Sort(4, FirstTry());
            tracker.OnItemMissed(new ItemMissed("jam_jar", false));
            Sort(4, FirstTry());

            Assert.IsFalse(store.IsUnlocked(AchievementIds.Streak5));

            tracker.OnItemSorted(FirstTry());
            Assert.IsTrue(store.IsUnlocked(AchievementIds.Streak5));
        }

        // guide_complete (M2)

        [Test]
        public void GuideComplete_UnlocksWithTheLastRecyclingGuideCard()
        {
            tracker.OnGuideCardUnlocked(new GuideCardUnlocked("jam_jar", 35, 36));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.GuideComplete));

            tracker.OnGuideCardUnlocked(new GuideCardUnlocked("used_paper_towel", 36, 36));
            Assert.IsTrue(store.IsUnlocked(AchievementIds.GuideComplete));
        }

        // challenge_champion (M3)

        [Test]
        public void ChallengeChampion_UnlocksAtTheTargetScore()
        {
            tracker.OnChallengeFinished(new ChallengeFinished(AchievementTracker.ChallengeChampionScore - 10, true));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.ChallengeChampion));

            tracker.OnChallengeFinished(new ChallengeFinished(AchievementTracker.ChallengeChampionScore, false));
            Assert.IsTrue(store.IsUnlocked(AchievementIds.ChallengeChampion));
        }

        // first_sort

        [Test]
        public void FirstSort_UnlocksOnAnyCorrectSort()
        {
            tracker.OnItemSorted(Wrong());
            Assert.IsFalse(store.IsUnlocked(AchievementIds.FirstSort));

            tracker.OnItemSorted(SecondTry());
            Assert.IsTrue(store.IsUnlocked(AchievementIds.FirstSort));
        }

        // perfect_level

        [Test]
        public void PerfectLevel_UnlocksWhenEveryItemWasRightFirstTime()
        {
            tracker.OnLevelCompleted(Level(1, allFirstTry: false));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.PerfectLevel));

            tracker.OnLevelCompleted(Level(2, allFirstTry: true));
            Assert.IsTrue(store.IsUnlocked(AchievementIds.PerfectLevel));
        }

        // speed_sorter

        [TestCase(30f, 60f, true)]
        [TestCase(29.9f, 60f, false)]
        [TestCase(61f, 120f, true)]
        [TestCase(0f, 60f, false)]
        public void SpeedSorter_NeedsAtLeastHalfTheTimeLeft(float remaining, float limit, bool expected)
        {
            tracker.OnLevelCompleted(Level(1, remaining: remaining, limit: limit));

            Assert.AreEqual(expected, store.IsUnlocked(AchievementIds.SpeedSorter));
        }

        // streak_5

        [Test]
        public void Streak5_UnlocksAfterFiveFirstTrySortsInARow()
        {
            Sort(4, FirstTry());
            Assert.IsFalse(store.IsUnlocked(AchievementIds.Streak5));

            tracker.OnItemSorted(FirstTry());
            Assert.IsTrue(store.IsUnlocked(AchievementIds.Streak5));
        }

        [Test]
        public void Streak5_IsBrokenByAMistake()
        {
            Sort(4, FirstTry());
            tracker.OnItemSorted(Wrong());
            tracker.OnItemSorted(SecondTry());
            Sort(4, FirstTry());

            Assert.IsFalse(store.IsUnlocked(AchievementIds.Streak5));
        }

        [Test]
        public void Streak5_CarriesAcrossLevels()
        {
            Sort(3, FirstTry());
            tracker.OnLevelCompleted(Level(1));
            Sort(2, FirstTry());

            Assert.IsTrue(store.IsUnlocked(AchievementIds.Streak5));
        }

        // tricky_master

        [Test]
        public void TrickyMaster_NeedsFiveTrickyItemsRightFirstTime()
        {
            Sort(4, FirstTry(tricky: true));
            Sort(3, SecondTry(tricky: true)); // tricky, but not first try
            Sort(3, FirstTry(tricky: false)); // first try, but not tricky
            Assert.IsFalse(store.IsUnlocked(AchievementIds.TrickyMaster));

            tracker.OnItemSorted(FirstTry(tricky: true));
            Assert.IsTrue(store.IsUnlocked(AchievementIds.TrickyMaster));
        }

        [Test]
        public void TrickyMaster_CountStartsAgainWithEachPlay()
        {
            Sort(4, FirstTry(tricky: true));
            tracker.OnPlayStarted(new PlayStarted());
            tracker.OnItemSorted(FirstTry(tricky: true));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.TrickyMaster));
        }

        // no_hints

        [Test]
        public void NoHints_UnlocksWhenLevel3EndsWithoutTheGuide()
        {
            tracker.OnLevelCompleted(Level(3, guideShown: false));

            Assert.IsTrue(store.IsUnlocked(AchievementIds.NoHints));
        }

        [Test]
        public void NoHints_NotWhenTheGuideAppearedInLevel3()
        {
            tracker.OnLevelCompleted(Level(3, guideShown: true));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.NoHints));
        }

        [Test]
        public void NoHints_NotForEarlierLevels()
        {
            tracker.OnLevelCompleted(Level(1, guideShown: false));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.NoHints));
        }

        // three_stars_all

        [Test]
        public void ThreeStarsAll_NeedsThreeStarsOnEveryLevelInOnePlay()
        {
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(2, stars: 3));
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsTrue(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        [Test]
        public void ThreeStarsAll_NotWithTwoStarsOnOneLevel()
        {
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(2, stars: 2));
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        // Retry (D34): a level played again counts once, by its number.

        [Test]
        public void ThreeStarsAll_CountsALevelOnce_WhenItIsPlayedAgain()
        {
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(2, stars: 3));
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsTrue(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        [Test]
        public void ThreeStarsAll_CountsARetryThatReachesThreeStars()
        {
            tracker.OnLevelCompleted(Level(1, stars: 2, allFirstTry: false));
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(2, stars: 3));
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsTrue(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        [Test]
        public void ThreeStarsAll_NotWhenALevelWasNeverFinished()
        {
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        [Test]
        public void ThreeStarsAll_EarlierPlaysDoNotCount()
        {
            tracker.OnLevelCompleted(Level(1, stars: 3));
            tracker.OnLevelCompleted(Level(2, stars: 3));
            tracker.OnPlayStarted(new PlayStarted());
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        // finish_all

        [Test]
        public void FinishAll_UnlocksWhenTheFinalLevelEnds()
        {
            tracker.OnLevelCompleted(Level(2, stars: 0, allFirstTry: false));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.FinishAll));

            tracker.OnLevelCompleted(Level(3, stars: 0, allFirstTry: false));
            Assert.IsTrue(store.IsUnlocked(AchievementIds.FinishAll));
        }

        // general

        [Test]
        public void EachAchievement_UnlocksOnlyOnce()
        {
            Sort(12, FirstTry());

            Assert.AreEqual(1, unlocked.FindAll(id => id == AchievementIds.FirstSort).Count);
            Assert.AreEqual(1, unlocked.FindAll(id => id == AchievementIds.Streak5).Count);
        }

        [Test]
        public void ResetAll_ClearsEveryAchievement()
        {
            Sort(5, FirstTry());
            Assert.AreEqual(2, store.UnlockedCount);

            store.ResetAll();

            Assert.AreEqual(0, store.UnlockedCount);
            Assert.IsFalse(store.IsUnlocked(AchievementIds.FirstSort));
        }

        // A level ended from the pause menu (D49) isn't a finish: no finish achievement, even with good numbers.
        [Test]
        public void AnEndedLevel_UnlocksNoFinishAchievement()
        {
            tracker.OnLevelCompleted(Level(1, endedEarly: true));
            tracker.OnLevelCompleted(Level(2, endedEarly: true));
            tracker.OnLevelCompleted(Level(3, guideShown: false, endedEarly: true, remaining: 50f, limit: 60f));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.PerfectLevel));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.SpeedSorter));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.NoHints));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.FinishAll));
            Assert.IsFalse(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }

        [Test]
        public void AnEndedLevel_DoesNotCountTowardsThreeStarsOnEveryLevel()
        {
            tracker.OnLevelCompleted(Level(1, stars: 3, endedEarly: true));
            tracker.OnLevelCompleted(Level(2, stars: 3));
            tracker.OnLevelCompleted(Level(3, stars: 3));

            Assert.IsFalse(store.IsUnlocked(AchievementIds.ThreeStarsAll));
        }
    }
}
