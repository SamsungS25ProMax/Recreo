using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;

namespace Recreo.Tests
{
    /// A level's pace (D118: slow at first, full speed at the end) and Level 3's final rush (D119).
    public class LevelPaceTests
    {
        static LevelModel Level(int number, int seed = 1) => new(
            AssetDatabase.LoadAssetAtPath<LevelData>($"Assets/_Project/Data/Levels/Level_{number}.asset"),
            AssetDatabase.LoadAssetAtPath<ScoringConfig>("Assets/_Project/Data/Config/ScoringConfig.asset"),
            new ScoreModel(), new Random(seed));

        static SortResult SortNext(LevelModel level, int id)
        {
            var item = new FieldItem(id, level.TakeNext(), 10f);
            return level.Sort(item, item.Data.Category);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Pace_StartsGently_AndOnlyGetsHarder(int number)
        {
            var level = Level(number);
            Assert.AreEqual(level.Data.StartMaxOnScreen, level.MaxOnScreen);
            Assert.AreEqual(level.Data.StartLifetimeSeconds, level.LifetimeSeconds, 1e-4f);

            var (count, life) = (level.MaxOnScreen, level.LifetimeSeconds);
            for (var i = 0; i < level.ItemCount - level.Data.RushItems; i++)
            {
                SortNext(level, i);
                Assert.GreaterOrEqual(level.MaxOnScreen, count);
                Assert.LessOrEqual(level.LifetimeSeconds, life);
                (count, life) = (level.MaxOnScreen, level.LifetimeSeconds);
            }
            Assert.AreEqual(level.Data.MaxOnScreen, count);
            Assert.AreEqual(level.Data.ItemLifetimeSeconds, life, 1e-4f);
        }

        [Test]
        public void Rush_CoversTheLastItems_ForDoublePoints()
        {
            var level = Level(3);
            for (var i = 0; i < level.ItemCount; i++)
            {
                var rush = i >= level.ItemCount - level.Data.RushItems;
                Assert.AreEqual(rush ? 20 : 10, SortNext(level, i).Points, $"item {i + 1}");
                Assert.AreEqual(rush, level.InRush, $"item {i + 1}");
            }
            Assert.IsTrue(level.IsComplete);
        }

        [Test]
        public void Rush_NeverInTheOtherLevels()
        {
            foreach (var number in new[] { 1, 2 })
            {
                var level = Level(number);
                for (var i = 0; i < level.ItemCount; i++) SortNext(level, i);
                Assert.IsFalse(level.InRush);
            }
        }

        [Test]
        public void LookAlikes_ComeLater()
        {
            var firstFive = Enumerable.Range(0, 200).Select(seed => Level(3, seed))
                .Sum(level => Enumerable.Range(0, 5).Count(_ => level.TakeNext().IsTricky));
            Assert.Less(firstFive, 200 * 5 * 0.1f, "an even shuffle gives about a third");
        }
    }
}
