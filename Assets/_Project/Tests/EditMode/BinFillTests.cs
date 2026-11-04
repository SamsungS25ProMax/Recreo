using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// Full bins (D64): how a bin fills, when it is full, and emptying it.
    public class BinFillTests
    {
        [Test]
        public void FillsOneItemAtATime_AndIsFullAtCapacity()
        {
            var fill = new BinFill(3);
            Assert.IsFalse(fill.Add());
            Assert.IsFalse(fill.Add());
            Assert.IsFalse(fill.IsFull);
            Assert.IsTrue(fill.Add(), "the third item makes it full");
            Assert.IsTrue(fill.IsFull);
            Assert.AreEqual(1f, fill.Fullness, 1e-5f);
        }

        [Test]
        public void AFullBinTakesNoMore()
        {
            var fill = new BinFill(2);
            fill.Add();
            fill.Add();
            Assert.IsFalse(fill.Add(), "already full: not 'made full' again");
            Assert.AreEqual(2, fill.Count);
        }

        [Test]
        public void Fullness_IsTheShareFilled()
        {
            var fill = new BinFill(4);
            fill.Add();
            Assert.AreEqual(0.25f, fill.Fullness, 1e-5f);
        }

        [Test]
        public void CapacityZero_NeverFills()
        {
            var fill = new BinFill(0);
            for (var i = 0; i < 10; i++) Assert.IsFalse(fill.Add());
            Assert.IsFalse(fill.IsFull);
            Assert.AreEqual(0, fill.Count);
            Assert.AreEqual(0f, fill.Fullness);
        }

        [Test]
        public void Empty_StartsAgainFromNothing()
        {
            var fill = new BinFill(2);
            fill.Add();
            fill.Add();
            fill.Empty();
            Assert.IsFalse(fill.IsFull);
            Assert.AreEqual(0, fill.Count);
            Assert.IsFalse(fill.Add());
        }

        [Test]
        public void Reset_GivesANewCapacity_AndANegativeOneMeansOff()
        {
            var fill = new BinFill(2);
            fill.Add();
            fill.Reset(5);
            Assert.AreEqual(5, fill.Capacity);
            Assert.AreEqual(0, fill.Count);
            fill.Reset(-3);
            Assert.AreEqual(0, fill.Capacity);
            Assert.IsFalse(fill.Add());
        }
    }
}
