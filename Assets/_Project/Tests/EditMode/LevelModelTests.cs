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

        LevelModel NewLevel(WasteCategory[] bins, int itemCount, int seed = 1)
        {
            var items = Enumerable.Range(0, itemCount)
                .Select(i => data.Item($"item_{i}", bins[i % bins.Length]))
                .ToArray();
            return new LevelModel(data.Level(1, bins, items), data.Scoring(), score, new Random(seed));
        }

        /// The next item, as it would appear on screen.
        static FieldItem Next(LevelModel level) => new(level.SpawnedCount, level.TakeNext(), 10f);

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
    }
}
