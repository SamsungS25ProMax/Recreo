using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// One round of the skill check (D56; it was the Perfect drop, D51, until 31 Oct): the needle sweeps from 12
    /// o'clock and a press counts only inside the green zone, which is placed between the two start limits.
    public class SkillCheckTests
    {
        // Zone 45° wide, starting between 60° and 300°; a roll of 0.5 puts it at 180°–225°. One turn every 1.2 s.
        static SkillCheck Started(float roll = 0.5f)
        {
            var check = new SkillCheck(() => roll);
            check.Start(1.2f, 45f, 60f, 300f);
            return check;
        }

        [Test]
        public void ItStartsAt12OClock_OutsideTheZone()
        {
            var check = Started();

            Assert.AreEqual(0f, check.NeedleDegrees);
            Assert.AreEqual(180f, check.ZoneStartDegrees, 1e-4f);
            Assert.IsFalse(check.IsInZone);
        }

        [Test]
        public void TheNeedleTurnsOncePerSweep_AndWraps()
        {
            var check = Started();

            check.Tick(0.3f);
            Assert.AreEqual(90f, check.NeedleDegrees, 1e-3f);
            check.Tick(1.2f);
            Assert.AreEqual(90f, check.NeedleDegrees, 1e-3f, "a full turn later it is back at the same place");
        }

        [Test]
        public void InsideTheZone_IsPerfect_AndJustOutsideIsNot()
        {
            var check = Started();

            check.Tick(0.6f); // 180°: the start of the zone
            Assert.IsTrue(check.IsInZone);
            check.Tick(0.075f); // 202.5°
            Assert.IsTrue(check.IsInZone);
            check.Tick(0.1f); // 232.5°, past 225°
            Assert.IsFalse(check.IsInZone);
        }

        [TestCase(0f, 60f)]
        [TestCase(1f, 300f)]
        public void TheZoneStartsWithinItsLimits(float roll, float expectedStart) =>
            Assert.AreEqual(expectedStart, Started(roll).ZoneStartDegrees, 1e-4f);

        [Test]
        public void AStoppedCheck_IsNeverPerfect()
        {
            var check = Started();
            check.Tick(0.6f);

            check.Stop();

            Assert.IsFalse(check.IsInZone);
        }
    }
}
