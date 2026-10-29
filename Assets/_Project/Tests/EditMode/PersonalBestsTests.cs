using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Progress;

namespace Recreo.Tests
{
    public class PersonalBestsTests
    {
        InMemoryPersonalBestStore store;
        PersonalBests bests;

        [SetUp]
        public void SetUp()
        {
            store = new InMemoryPersonalBestStore();
            bests = new PersonalBests(store);
        }

        [Test]
        public void FirstFinishWithPoints_IsANewBest()
        {
            var result = bests.Submit(1, 96, 3);

            Assert.IsTrue(result.IsNewBest);
            Assert.AreEqual(96, result.BestTotal);
            Assert.AreEqual(0, result.StarsBefore);
            Assert.AreEqual(3, result.StarsAfter);
        }

        [Test]
        public void FirstFinishWithNoPoints_IsNotANewBest_ButIsSaved()
        {
            var result = bests.Submit(1, 0, 0);

            Assert.IsFalse(result.IsNewBest);
            Assert.IsTrue(store.All.ContainsKey(1));
        }

        [Test]
        public void AWorseResult_NeverLowersTheBest()
        {
            bests.Submit(2, 172, 3);
            var result = bests.Submit(2, 120, 1);

            Assert.IsFalse(result.IsNewBest);
            Assert.AreEqual(172, result.BestTotal);
            Assert.AreEqual(new LevelBest(172, 3), bests.For(2));
            Assert.AreEqual(3, result.StarsAfter);
        }

        [Test]
        public void TotalAndStars_AreKeptSeparately()
        {
            bests.Submit(1, 80, 3);   // careful run: fewer points, more stars
            bests.Submit(1, 100, 2);  // fast run: more points, fewer stars

            Assert.AreEqual(new LevelBest(100, 3), bests.For(1));
        }

        [Test]
        public void AnEqualTotal_IsNotANewBest()
        {
            bests.Submit(1, 96, 3);

            Assert.IsFalse(bests.Submit(1, 96, 3).IsNewBest);
        }

        [Test]
        public void AResultThatChangesNothing_IsNotSavedAgain()
        {
            bests.Submit(1, 96, 3);
            var saves = store.SaveCount;

            bests.Submit(1, 50, 1);

            Assert.AreEqual(saves, store.SaveCount);
        }

        [Test]
        public void TotalStars_AddsTheBestStarsOfEveryLevel()
        {
            bests.Submit(1, 96, 3);
            bests.Submit(2, 120, 2);
            var result = bests.Submit(3, 150, 1);

            Assert.AreEqual(6, bests.TotalStars);
            Assert.AreEqual(5, result.StarsBefore);
            Assert.AreEqual(6, result.StarsAfter);
        }

        [Test]
        public void Reset_ClearsEveryBest()
        {
            bests.Submit(1, 96, 3);
            store.ResetAll();

            Assert.AreEqual(0, bests.TotalStars);
            Assert.AreEqual(default(LevelBest), bests.For(1));
        }

        [Test]
        public void Format_WritesAndReadsBackTheBests()
        {
            var saved = new Dictionary<int, LevelBest> { [2] = new LevelBest(172, 3), [1] = new LevelBest(96, 2) };

            var text = PersonalBestFormat.Write(saved);
            var read = PersonalBestFormat.Parse(text);

            Assert.AreEqual("1:96:2;2:172:3", text);
            CollectionAssert.AreEquivalent(saved, read);
        }

        [Test]
        public void Format_SkipsDamagedParts()
        {
            var read = PersonalBestFormat.Parse("1:96:2;oops;3:x:1;2:50:1");

            Assert.AreEqual(2, read.Count);
            Assert.AreEqual(new LevelBest(50, 1), read[2]);
            Assert.AreEqual(0, PersonalBestFormat.Parse(null).Count);
        }
    }
}
