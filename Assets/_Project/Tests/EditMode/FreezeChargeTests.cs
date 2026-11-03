using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// The Freeze power-up's rules (D53).
    public class FreezeChargeTests
    {
        [Test]
        public void FiveFirstTriesInARow_ChargeOneFreeze()
        {
            var freeze = new FreezeCharge(5, 1, 3f);

            for (var i = 0; i < 4; i++) Assert.IsFalse(freeze.Record(true));
            var charged = freeze.Record(true);

            Assert.IsTrue(charged);
            Assert.AreEqual(1, freeze.Charges);
            Assert.AreEqual(0, freeze.Run);
        }

        [Test]
        public void AMistakeOrAMiss_StartsTheRunAgain()
        {
            var freeze = new FreezeCharge(5, 1, 3f);

            for (var i = 0; i < 4; i++) freeze.Record(true);
            freeze.Record(false);
            for (var i = 0; i < 4; i++) freeze.Record(true);

            Assert.AreEqual(0, freeze.Charges);
            Assert.AreEqual(4, freeze.Run);
        }

        [Test]
        public void Charges_StopAtTheMaximum()
        {
            var freeze = new FreezeCharge(5, 1, 3f);

            for (var i = 0; i < 9; i++) freeze.Record(true);
            var chargedAgain = freeze.Record(true);

            Assert.IsFalse(chargedAgain);
            Assert.AreEqual(1, freeze.Charges);
        }

        [Test]
        public void Use_RunsForItsSecondsOnGameTime()
        {
            var freeze = new FreezeCharge(1, 1, 3f);
            freeze.Record(true);

            Assert.IsTrue(freeze.Use());
            Assert.IsTrue(freeze.Active);
            Assert.AreEqual(0, freeze.Charges);

            freeze.Tick(1f);
            Assert.AreEqual(2f, freeze.SecondsLeft, 1e-4f);

            freeze.Tick(5f);
            Assert.IsFalse(freeze.Active);
            Assert.AreEqual(0f, freeze.SecondsLeft);
        }

        [Test]
        public void Use_NeedsACharge_AndWaitsForTheRunningFreeze()
        {
            var freeze = new FreezeCharge(1, 2, 3f);
            Assert.IsFalse(freeze.Use(), "no charge yet");

            freeze.Record(true);
            freeze.Record(true);
            Assert.IsTrue(freeze.Use());
            Assert.IsFalse(freeze.Use(), "one is already running");
            Assert.AreEqual(1, freeze.Charges);
        }

        // The meter (D57): a fifth per first-try sort, full while a charge is ready, empty again once it is used.
        [Test]
        public void Progress_FillsTowardsTheNextCharge()
        {
            var freeze = new FreezeCharge(5, 1, 3f);

            for (var i = 0; i < 3; i++) freeze.Record(true);
            Assert.AreEqual(0.6f, freeze.Progress, 1e-4f);

            freeze.Record(false);
            Assert.AreEqual(0f, freeze.Progress);

            for (var i = 0; i < 5; i++) freeze.Record(true);
            Assert.AreEqual(1f, freeze.Progress, "ready");

            freeze.Use();
            Assert.AreEqual(0f, freeze.Progress);
            Assert.AreEqual(3f, freeze.Seconds);
            Assert.AreEqual(5, freeze.StreakToCharge);
        }

        [Test]
        public void NoCharges_WhenTheMaximumIsZero()
        {
            var freeze = new FreezeCharge(1, 0, 3f);

            Assert.IsFalse(freeze.Record(true));
            Assert.AreEqual(0, freeze.Charges);
            Assert.IsFalse(freeze.Use());
            Assert.IsTrue(freeze.Off);
        }
    }
}
