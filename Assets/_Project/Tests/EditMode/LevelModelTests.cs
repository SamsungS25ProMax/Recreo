using System;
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

        static WasteCategory WrongCategory(LevelModel level, int offset = 1)
        {
            var bins = level.Data.Categories;
            var correctIndex = bins.ToList().IndexOf(level.CurrentItem.Category);
            return bins[(correctIndex + offset) % bins.Count];
        }

        [Test]
        public void NewLevel_ResetsScoreAndPresentsAnItem()
        {
            score.Add(50);

            var level = NewLevel(ThreeBins, 4);

            Assert.AreEqual(0, score.Value);
            Assert.IsNotNull(level.CurrentItem);
            Assert.IsFalse(level.IsComplete);
        }

        [Test]
        public void Shuffle_KeepsEveryItemExactlyOnce()
        {
            var level = NewLevel(FourBins, 16);
            var presented = new System.Collections.Generic.HashSet<WasteItemData>();

            while (!level.IsComplete)
            {
                presented.Add(level.CurrentItem);
                level.Sort(level.CurrentItem.Category);
            }

            Assert.AreEqual(level.Data.Items.Count, presented.Count);
        }

        [Test]
        public void CorrectOnFirstTry_AwardsTenAndCountsAsFirstTry()
        {
            var level = NewLevel(ThreeBins, 3);

            var result = level.Sort(level.CurrentItem.Category);

            Assert.IsTrue(result.Correct);
            Assert.AreEqual(1, result.Attempt);
            Assert.AreEqual(10, result.Points);
            Assert.AreEqual(10, score.Value);
            Assert.AreEqual(1, level.FirstTryCorrectCount);
        }

        [Test]
        public void WrongSort_KeepsTheSameItemAndAwardsNothing()
        {
            var level = NewLevel(ThreeBins, 3);
            var item = level.CurrentItem;

            var result = level.Sort(WrongCategory(level));

            Assert.IsFalse(result.Correct);
            Assert.AreEqual(0, result.Points);
            Assert.AreSame(item, level.CurrentItem);
            Assert.AreEqual(0, score.Value);
        }

        [Test]
        public void CorrectOnSecondTry_AwardsFive()
        {
            var level = NewLevel(ThreeBins, 3);

            level.Sort(WrongCategory(level));
            var result = level.Sort(level.CurrentItem.Category);

            Assert.AreEqual(2, result.Attempt);
            Assert.AreEqual(5, result.Points);
            Assert.AreEqual(0, level.FirstTryCorrectCount);
        }

        [Test]
        public void CorrectOnThirdOrLaterTry_AwardsTwo()
        {
            var level = NewLevel(FourBins, 4);

            level.Sort(WrongCategory(level, 1));
            level.Sort(WrongCategory(level, 2));
            level.Sort(WrongCategory(level, 3));
            var result = level.Sort(level.CurrentItem.Category);

            Assert.AreEqual(4, result.Attempt);
            Assert.AreEqual(2, result.Points);
        }

        [Test]
        public void Guide_WithTwoBins_ShowsOnFirstMistake()
        {
            var level = NewLevel(TwoBins, 2);

            Assert.IsTrue(level.Sort(WrongCategory(level)).ShowGuide);
        }

        [Test]
        public void Guide_WithThreeBins_ShowsOnSecondMistake()
        {
            var level = NewLevel(ThreeBins, 3);

            var first = level.Sort(WrongCategory(level, 1));
            var second = level.Sort(WrongCategory(level, 2));

            Assert.IsFalse(first.ShowGuide, "1st mistake should say 'Try again'.");
            Assert.IsTrue(second.ShowGuide, "2nd mistake should show the guide.");
        }

        [Test]
        public void Guide_WithFourBins_ShowsOnThirdMistake()
        {
            var level = NewLevel(FourBins, 4);

            var first = level.Sort(WrongCategory(level, 1));
            var second = level.Sort(WrongCategory(level, 2));
            var third = level.Sort(WrongCategory(level, 3));

            Assert.IsFalse(first.ShowGuide);
            Assert.IsFalse(second.ShowGuide);
            Assert.IsTrue(third.ShowGuide, "3rd mistake should show the guide in Level 3.");
        }

        [Test]
        public void Guide_ResetsForTheNextItem()
        {
            var level = NewLevel(ThreeBins, 3);
            level.Sort(WrongCategory(level, 1));
            level.Sort(WrongCategory(level, 2));
            level.Sort(level.CurrentItem.Category);

            var nextItemFirstMistake = level.Sort(WrongCategory(level));

            Assert.IsFalse(nextItemFirstMistake.ShowGuide);
            Assert.AreEqual(1, nextItemFirstMistake.Attempt);
        }

        [Test]
        public void GuideShown_IsRememberedForTheLevel()
        {
            var level = NewLevel(TwoBins, 2);
            Assert.IsFalse(level.GuideShown);

            level.Sort(WrongCategory(level));
            level.Sort(level.CurrentItem.Category);

            Assert.IsTrue(level.GuideShown);
        }

        [Test]
        public void AllFirstTry_OnlyWhenEveryItemWasRightFirstTime()
        {
            var perfect = NewLevel(TwoBins, 2);
            perfect.Sort(perfect.CurrentItem.Category);
            perfect.Sort(perfect.CurrentItem.Category);

            var notPerfect = NewLevel(TwoBins, 2);
            notPerfect.Sort(WrongCategory(notPerfect));
            notPerfect.Sort(notPerfect.CurrentItem.Category);
            notPerfect.Sort(notPerfect.CurrentItem.Category);

            Assert.IsTrue(perfect.AllFirstTry);
            Assert.IsFalse(notPerfect.AllFirstTry);
        }

        [Test]
        public void Completes_AfterEveryItemIsSorted()
        {
            var level = NewLevel(TwoBins, 4);

            for (var i = 0; i < 4; i++) level.Sort(level.CurrentItem.Category);

            Assert.IsTrue(level.IsComplete);
            Assert.IsNull(level.CurrentItem);
            Assert.AreEqual(40, score.Value);
        }

        [Test]
        public void FirstTryAccuracy_CountsOnlyFirstTries()
        {
            var level = NewLevel(TwoBins, 4);

            level.Sort(level.CurrentItem.Category); // first try
            level.Sort(WrongCategory(level));       // mistake...
            level.Sort(level.CurrentItem.Category); // ...then correct
            level.Sort(level.CurrentItem.Category); // first try
            level.Sort(level.CurrentItem.Category); // first try

            Assert.AreEqual(0.75f, level.FirstTryAccuracy, 0.0001f);
            Assert.AreEqual(35, score.Value); // 10 + 5 + 10 + 10
        }

        [Test]
        public void Sort_AfterCompletion_Throws()
        {
            var level = NewLevel(TwoBins, 1);
            level.Sort(level.CurrentItem.Category);

            Assert.Throws<InvalidOperationException>(() => level.Sort(WasteCategory.Paper));
        }
    }
}
