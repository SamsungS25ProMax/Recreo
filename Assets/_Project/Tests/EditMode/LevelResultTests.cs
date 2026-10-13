using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class LevelResultTests
    {
        static readonly WasteCategory[] TwoBins = { WasteCategory.Paper, WasteCategory.PlasticMetal };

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

        LevelModel PlayPerfectLevel(int items)
        {
            var level = new LevelModel(
                data.Level(1, TwoBins, Enumerable.Range(0, items).Select(i => data.Item($"i{i}", TwoBins[i % 2])).ToArray()),
                data.Scoring(), score, new Random(3));
            while (!level.IsComplete) level.Sort(level.CurrentItem.Category);
            return level;
        }

        [Test]
        public void Total_IsItemsScorePlusTimeBonus()
        {
            var level = PlayPerfectLevel(8);
            var timer = new LevelTimer(60f);
            timer.Tick(25.5f); // 34.5 s left → 34 bonus

            var result = LevelResult.Create(level, score.Value, timer, data.Scoring());

            Assert.AreEqual(80, result.ItemsScore);
            Assert.AreEqual(34, result.TimeBonus);
            Assert.AreEqual(114, result.Total);
        }

        [Test]
        public void NoTimeBonus_WhenTimeRanOut()
        {
            var level = PlayPerfectLevel(8);
            var timer = new LevelTimer(60f);
            timer.Tick(61f);

            var result = LevelResult.Create(level, score.Value, timer, data.Scoring());

            Assert.AreEqual(0, result.TimeBonus);
            Assert.AreEqual(80, result.Total);
        }

        [Test]
        public void Stars_DependOnAccuracyOnly_NotOnTime()
        {
            var level = PlayPerfectLevel(8);
            var timer = new LevelTimer(60f);
            timer.Tick(61f);

            var result = LevelResult.Create(level, score.Value, timer, data.Scoring());

            Assert.AreEqual(3, result.Stars, "A perfect level keeps 3 stars even after time runs out.");
            Assert.IsTrue(result.AllFirstTry);
        }
    }
}
