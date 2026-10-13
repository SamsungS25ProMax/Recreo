using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class ShuffleBagTests
    {
        [Test]
        public void EachRound_HandsOutEveryItemOnce()
        {
            var bag = new ShuffleBag<int>(Enumerable.Range(0, 6), new Random(4));

            var round = Enumerable.Range(0, 6).Select(_ => bag.Next()).ToList();

            CollectionAssert.AreEquivalent(Enumerable.Range(0, 6), round);
        }

        [Test]
        public void AfterARound_ItReshufflesAndCarriesOn()
        {
            var bag = new ShuffleBag<int>(Enumerable.Range(0, 6), new Random(4));

            var draws = Enumerable.Range(0, 18).Select(_ => bag.Next()).ToList();

            foreach (var item in Enumerable.Range(0, 6)) Assert.AreEqual(3, draws.Count(d => d == item), $"item {item}");
        }

        [Test]
        public void NeverHandsOutTheSameItemTwiceInARow()
        {
            for (var seed = 0; seed < 50; seed++)
            {
                var bag = new ShuffleBag<int>(new[] { 1, 2, 3 }, new Random(seed));
                var previous = bag.Next();
                for (var i = 0; i < 30; i++)
                {
                    var next = bag.Next();
                    Assert.AreNotEqual(previous, next, $"seed {seed}, draw {i}");
                    previous = next;
                }
            }
        }

        [Test]
        public void EmptyPool_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ShuffleBag<int>(new int[0], new Random(1)));
        }
    }
}
