using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class LevelModelTests
    {
        static readonly WasteCategory[] TwoBins = { WasteCategory.Paper, WasteCategory.PlasticMetal };
        static readonly WasteCategory[] ThreeBins = { WasteCategory.Paper, WasteCategory.PlasticMetal, WasteCategory.Glass };
        static readonly WasteCategory[] FourBins =
            { WasteCategory.Paper, WasteCategory.PlasticMetal, WasteCategory.Glass, WasteCategory.General };

        TestData data;
        ScoreModel score;

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            score = new ScoreModel();
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        LevelModel NewLevel(WasteCategory[] bins, int itemCount, int seed = 1, int levelNumber = 1)
        {
            var items = Enumerable.Range(0, itemCount)
                .Select(i => data.Item($"item_{i}", bins[i % bins.Length]))
                .ToArray();
            return new LevelModel(data.Level(levelNumber, bins, items), data.Scoring(), score, new Random(seed));
        }

        /// The next item, as it would appear on screen.
        static FieldItem Next(LevelModel level) => new(level.SpawnedCount, level.TakeNext(), 10f);

        /// Marks an item as rescued the way the game does (D54): a missed item put back on a field.
        static FieldItem Rescued(FieldItem item)
        {
            new ItemField(() => null, 1, 10f, 1f).Return(item, 3f);
            return item;
        }

        static WasteCategory Wrong(LevelModel level, FieldItem item, int offset = 1)
        {
            var bins = level.Data.Categories;
            var correctIndex = bins.ToList().IndexOf(item.Data.Category);
            return bins[(correctIndex + offset) % bins.Count];
        }

        [Test]
        public void NewLevel_ResetsScoreAndHasItemsToShow()
        {
            score.Add(50);

            var level = NewLevel(ThreeBins, 4);

            Assert.AreEqual(0, score.Value);
            Assert.IsNotNull(level.TakeNext());
            Assert.AreEqual(1, level.SpawnedCount);
            Assert.IsFalse(level.IsComplete);
        }

        [Test]
        public void TakeNext_HandsOutEveryItemOnce_ThenNull()
        {
            var level = NewLevel(FourBins, 16);
            var handedOut = new HashSet<WasteItemData>();

            for (var i = 0; i < 16; i++) handedOut.Add(level.TakeNext());

            Assert.AreEqual(16, handedOut.Count);
            Assert.IsNull(level.TakeNext());
        }

        [Test]
        public void CorrectOnFirstTry_AwardsTenAndCountsAsFirstTry()
        {
            var level = NewLevel(ThreeBins, 3);
            var item = Next(level);

            var result = level.Sort(item, item.Data.Category);

            Assert.IsTrue(result.Correct);
            Assert.AreEqual(1, result.Attempt);
            Assert.AreEqual(10, result.Points);
            Assert.AreEqual(10, score.Value);
            Assert.AreEqual(1, level.FirstTryCorrectCount);
        }

        [Test]
        public void WrongSort_AwardsNothing_AndTheSameItemCanBeRetriedForFive()
        {
            var level = NewLevel(ThreeBins, 3);
            var item = Next(level);

            var wrong = level.Sort(item, Wrong(level, item));
            var retry = level.Sort(item, item.Data.Category);

            Assert.IsFalse(wrong.Correct);
            Assert.AreEqual(0, wrong.Points);
            Assert.AreEqual(2, retry.Attempt);
            Assert.AreEqual(5, retry.Points);
            Assert.AreEqual(5, score.Value);
            Assert.AreEqual(0, level.FirstTryCorrectCount);
        }

        [Test]
        public void CorrectOnThirdOrLaterTry_AwardsTwo()
        {
            var level = NewLevel(FourBins, 4);
            var item = Next(level);

            level.Sort(item, Wrong(level, item, 1));
            level.Sort(item, Wrong(level, item, 2));
            level.Sort(item, Wrong(level, item, 3));
            var result = level.Sort(item, item.Data.Category);

            Assert.AreEqual(4, result.Attempt);
            Assert.AreEqual(2, result.Points);
        }

        [Test]
        public void Guide_WithTwoBins_ShowsOnFirstMistake()
        {
            var level = NewLevel(TwoBins, 2);
            var item = Next(level);

            Assert.IsTrue(level.Sort(item, Wrong(level, item)).ShowGuide);
        }

        [Test]
        public void Guide_WithThreeBins_ShowsOnSecondMistake()
        {
            var level = NewLevel(ThreeBins, 3);
            var item = Next(level);

            var first = level.Sort(item, Wrong(level, item, 1));
            var second = level.Sort(item, Wrong(level, item, 2));

            Assert.IsFalse(first.ShowGuide, "1st mistake should say 'Try again'.");
            Assert.IsTrue(second.ShowGuide, "2nd mistake should show the guide.");
        }

        [Test]
        public void Guide_WithFourBins_ShowsOnThirdMistake()
        {
            var level = NewLevel(FourBins, 4);
            var item = Next(level);

            var first = level.Sort(item, Wrong(level, item, 1));
            var second = level.Sort(item, Wrong(level, item, 2));
            var third = level.Sort(item, Wrong(level, item, 3));

            Assert.IsFalse(first.ShowGuide);
            Assert.IsFalse(second.ShowGuide);
            Assert.IsTrue(third.ShowGuide, "3rd mistake should show the guide in Level 3.");
        }

        [Test]
        public void Mistakes_AreCountedPerItem_WhenSeveralAreOnScreen()
        {
            var level = NewLevel(ThreeBins, 3);
            var a = Next(level);
            var b = Next(level);

            level.Sort(a, Wrong(level, a, 1));
            var bFirstMistake = level.Sort(b, Wrong(level, b, 1));
            var aSecondMistake = level.Sort(a, Wrong(level, a, 2));

            Assert.AreEqual(1, bFirstMistake.Attempt);
            Assert.IsFalse(bFirstMistake.ShowGuide);
            Assert.IsTrue(aSecondMistake.ShowGuide);
        }

        [Test]
        public void GuideShown_IsRememberedForTheLevel()
        {
            var level = NewLevel(TwoBins, 2);
            Assert.IsFalse(level.GuideShown);
            var item = Next(level);

            level.Sort(item, Wrong(level, item));
            level.Sort(item, item.Data.Category);

            Assert.IsTrue(level.GuideShown);
        }

        [Test]
        public void AllFirstTry_OnlyWhenEveryItemWasRightFirstTime()
        {
            var perfect = NewLevel(TwoBins, 2);
            for (var i = 0; i < 2; i++)
            {
                var item = Next(perfect);
                perfect.Sort(item, item.Data.Category);
            }

            var withMiss = NewLevel(TwoBins, 2);
            var first = Next(withMiss);
            withMiss.Sort(first, first.Data.Category);
            withMiss.Miss(Next(withMiss));

            Assert.IsTrue(perfect.AllFirstTry);
            Assert.IsFalse(withMiss.AllFirstTry);
        }

        [Test]
        public void Completes_AfterEveryItemIsSortedOrMissed()
        {
            var level = NewLevel(TwoBins, 4);

            for (var i = 0; i < 3; i++)
            {
                var item = Next(level);
                level.Sort(item, item.Data.Category);
            }
            Assert.IsFalse(level.IsComplete);
            level.Miss(Next(level));

            Assert.IsTrue(level.IsComplete);
            Assert.AreEqual(3, level.SortedCount);
            Assert.AreEqual(1, level.MissedCount);
            Assert.AreEqual(30, score.Value);
        }

        [Test]
        public void FirstTryAccuracy_CountsOnlyFirstTries_MissesIncluded()
        {
            var level = NewLevel(TwoBins, 4);

            var a = Next(level); level.Sort(a, a.Data.Category);           // first try
            var b = Next(level); level.Sort(b, Wrong(level, b));            // mistake...
            level.Sort(b, b.Data.Category);                                 // ...then correct
            var c = Next(level); level.Sort(c, c.Data.Category);           // first try
            level.Miss(Next(level));                                        // missed

            Assert.AreEqual(0.5f, level.FirstTryAccuracy, 0.0001f);
            Assert.AreEqual(25, score.Value); // 10 + 5 + 10
        }

        [Test]
        public void Sort_AfterCompletion_Throws()
        {
            var level = NewLevel(TwoBins, 1);
            var item = Next(level);
            level.Sort(item, item.Data.Category);

            Assert.Throws<InvalidOperationException>(() => level.Sort(item, WasteCategory.Paper));
        }

        [Test]
        public void Miss_AfterCompletion_Throws()
        {
            var level = NewLevel(TwoBins, 1);
            var item = Next(level);
            level.Miss(item);

            Assert.Throws<InvalidOperationException>(() => level.Miss(item));
        }

        // End the game from the pause menu (D49)

        [Test]
        public void EndEarly_CountsEveryUnsortedItemAsMissed_AndCompletesTheLevel()
        {
            var level = NewLevel(TwoBins, 6);
            var first = Next(level);
            level.Sort(first, first.Data.Category);
            Next(level); // on screen, not sorted

            level.EndEarly();

            Assert.IsTrue(level.EndedEarly);
            Assert.IsTrue(level.IsComplete);
            Assert.AreEqual(5, level.MissedCount);
            Assert.AreEqual(1, level.SortedCount);
            Assert.IsNull(level.TakeNext(), "no more items appear after the level ended");
            Assert.AreEqual(1f / 6f, level.FirstTryAccuracy, 1e-5f);
        }

        [Test]
        public void EndEarly_BeforeAnyItem_MissesThemAll()
        {
            var level = NewLevel(TwoBins, 6);

            level.EndEarly();

            Assert.AreEqual(6, level.MissedCount);
            Assert.AreEqual(0f, level.FirstTryAccuracy);
        }

        [Test]
        public void EndEarly_OnACompleteLevel_ChangesNothing()
        {
            var level = NewLevel(TwoBins, 1);
            var item = Next(level);
            level.Sort(item, item.Data.Category);

            level.EndEarly();

            Assert.IsFalse(level.EndedEarly);
            Assert.AreEqual(0, level.MissedCount);
        }

        // Skill check reward (D56): the hits pick a multiplier (1 hit ×1.2 … 5 hits ×2) for the next 5 sorts that
        // earn points.

        [Test]
        public void SkillReward_MultipliesTheNextSort()
        {
            var level = NewLevel(TwoBins, 8);

            var multiplier = level.ApplySkillReward(4);
            var item = Next(level);
            var result = level.Sort(item, item.Data.Category);

            Assert.AreEqual(1.8f, multiplier, 1e-4f);
            Assert.AreEqual(18, result.Points);
            Assert.AreEqual(1.8f, result.Multiplier, 1e-4f);
            Assert.AreEqual(18, score.Value);
            Assert.AreEqual(4, level.Multiplier.SortsLeft);
        }

        [Test]
        public void SkillReward_LastsFiveSorts()
        {
            var level = NewLevel(TwoBins, 8);
            level.ApplySkillReward(5);

            var points = new List<int>();
            for (var i = 0; i < 6; i++)
            {
                var item = Next(level);
                points.Add(level.Sort(item, item.Data.Category).Points);
            }

            CollectionAssert.AreEqual(new[] { 20, 20, 20, 20, 20, 10 }, points);
            Assert.IsFalse(level.Multiplier.Active);
        }

        [Test]
        public void SkillReward_ZeroHits_GivesNothing()
        {
            var level = NewLevel(TwoBins, 4);

            var multiplier = level.ApplySkillReward(0);
            var item = Next(level);
            var result = level.Sort(item, item.Data.Category);

            Assert.AreEqual(1f, multiplier);
            Assert.AreEqual(10, result.Points);
            Assert.AreEqual(1f, result.Multiplier);
        }

        [Test]
        public void SkillReward_AWrongDropUsesNoSort_AndALaterTryIsMultipliedToo()
        {
            var level = NewLevel(TwoBins, 4);
            level.ApplySkillReward(1);
            var item = Next(level);

            level.Sort(item, Wrong(level, item));
            Assert.AreEqual(5, level.Multiplier.SortsLeft);

            var result = level.Sort(item, item.Data.Category);
            Assert.AreEqual(6, result.Points, "5 points on the second try × 1.2");
            Assert.AreEqual(4, level.Multiplier.SortsLeft);
        }

        [Test]
        public void SkillReward_ANewRewardReplacesTheOld()
        {
            var level = NewLevel(TwoBins, 4);
            level.ApplySkillReward(5);
            var item = Next(level);
            level.Sort(item, item.Data.Category);

            level.ApplySkillReward(1);

            Assert.AreEqual(1.2f, level.Multiplier.Value, 1e-4f);
            Assert.AreEqual(5, level.Multiplier.SortsLeft);
        }

        // Mystery item (D52): from Level 2, 1 in 8, one at a time; +5 on a first-try sort.

        [Test]
        public void Mystery_NeverInLevelOne()
        {
            var level = NewLevel(TwoBins, 4);
            var item = Next(level);

            Assert.IsFalse(level.TryMakeMystery(item, 0.0));
            Assert.IsFalse(item.IsMystery);
        }

        [Test]
        public void Mystery_FromLevelTwo_WhenTheRollIsUnderOneInEight()
        {
            var level = NewLevel(TwoBins, 4, levelNumber: 2);
            var unlucky = Next(level);
            var lucky = Next(level);

            Assert.IsFalse(level.TryMakeMystery(unlucky, 0.2));
            Assert.IsTrue(level.TryMakeMystery(lucky, 0.1));
            Assert.IsTrue(lucky.IsMystery);
        }

        [Test]
        public void Mystery_NeverTwoAtOnce_UntilTheFirstIsGone()
        {
            var level = NewLevel(TwoBins, 6, levelNumber: 2);
            var first = Next(level);
            var second = Next(level);
            level.TryMakeMystery(first, 0.0);

            Assert.IsFalse(level.TryMakeMystery(second, 0.0));

            level.Miss(first);
            Assert.IsTrue(level.TryMakeMystery(Next(level), 0.0));
        }

        [Test]
        public void MysteryFirstTry_AddsTheMysteryBonus()
        {
            var level = NewLevel(TwoBins, 4, levelNumber: 2);
            var item = Next(level);
            level.TryMakeMystery(item, 0.0);

            var result = level.Sort(item, item.Data.Category);

            Assert.IsTrue(result.MysteryBonus);
            Assert.AreEqual(15, result.Points);
            Assert.AreEqual(1, level.FirstTryCorrectCount);
        }

        [Test]
        public void MysteryAfterAMistake_GetsNoBonus()
        {
            var level = NewLevel(TwoBins, 4, levelNumber: 2);
            var item = Next(level);
            level.TryMakeMystery(item, 0.0);

            level.Sort(item, Wrong(level, item));
            var result = level.Sort(item, item.Data.Category);

            Assert.IsFalse(result.MysteryBonus);
            Assert.AreEqual(5, result.Points);
        }

        // Rescue (D54): half the points, never a first try.

        [Test]
        public void RescuedItem_EarnsHalfItsPoints_AndIsNotAFirstTry()
        {
            var level = NewLevel(TwoBins, 2);
            var item = Rescued(Next(level));

            var result = level.Sort(item, item.Data.Category);

            Assert.IsTrue(result.Correct);
            Assert.AreEqual(5, result.Points);
            Assert.AreEqual(2, result.Attempt, "reported as a later try, so no streak, star or guide credit");
            Assert.AreEqual(0, level.FirstTryCorrectCount);
            Assert.AreEqual(1, level.SortedCount);
        }

        [Test]
        public void RescuedMystery_GetsNoMysteryBonus()
        {
            var level = NewLevel(TwoBins, 2, levelNumber: 2);
            var item = Next(level);
            level.TryMakeMystery(item, 0.0);
            Rescued(item);

            var result = level.Sort(item, item.Data.Category);

            Assert.IsFalse(result.MysteryBonus);
            Assert.AreEqual(5, result.Points);
        }
    }
}
