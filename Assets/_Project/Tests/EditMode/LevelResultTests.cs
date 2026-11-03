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
            for (var next = level.TakeNext(); next != null; next = level.TakeNext())
                level.Sort(new FieldItem(level.SpawnedCount, next, 10f), next.Category);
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
        public void MissedItems_AreCounted_AndCostStars()
        {
            var level = new LevelModel(
                data.Level(1, TwoBins, Enumerable.Range(0, 4).Select(i => data.Item($"m{i}", TwoBins[i % 2])).ToArray()),
                data.Scoring(), score, new Random(3));
            for (var i = 0; i < 3; i++)
            {
                var item = new FieldItem(i, level.TakeNext(), 10f);
                level.Sort(item, item.Data.Category);
            }
            level.Miss(new FieldItem(3, level.TakeNext(), 10f));

            var result = LevelResult.Create(level, score.Value, new LevelTimer(60f), data.Scoring());

            Assert.AreEqual(1, result.Missed);
            Assert.AreEqual(30, result.ItemsScore);
            Assert.AreEqual(2, result.Stars, "3 of 4 right first time = 75 % = 2 stars.");
            Assert.IsFalse(result.AllFirstTry);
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

        // An ended level (D49) gets no time bonus and is marked as ended.
        [Test]
        public void EndedLevel_HasNoTimeBonus_AndIsMarkedEnded()
        {
            var level = new LevelModel(
                data.Level(1, TwoBins, Enumerable.Range(0, 4).Select(i => data.Item($"e{i}", TwoBins[i % 2])).ToArray()),
                data.Scoring(), score, new Random(3));
            var item = new FieldItem(0, level.TakeNext(), 10f);
            level.Sort(item, item.Data.Category);
            level.EndEarly();
            var timer = new LevelTimer(60f);
            timer.Tick(5f);

            var result = LevelResult.Create(level, score.Value, timer, data.Scoring());

            Assert.IsTrue(result.EndedEarly);
            Assert.AreEqual(0, result.TimeBonus);
            Assert.AreEqual(10, result.Total);
            Assert.AreEqual(3, result.Missed);
        }
    }
}
