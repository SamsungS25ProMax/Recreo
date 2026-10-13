using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class LevelTimerTests
    {
        [Test]
        public void AddSeconds_ExtendsTheCountdown()
        {
            var timer = new LevelTimer(60f);
            timer.Tick(10f);

            timer.AddSeconds(2f);

            Assert.AreEqual(52f, timer.RemainingSeconds, 0.0001f);
        }

        [Test]
        public void AddSeconds_IsIgnoredOnceTimeIsUp()
        {
            var timer = new LevelTimer(5f);
            timer.Tick(6f);

            timer.AddSeconds(3f);

            Assert.AreEqual(0f, timer.RemainingSeconds);
            Assert.IsTrue(timer.IsTimeUp);
        }

        [Test]
        public void StartsAtTheLimit()
        {
            var timer = new LevelTimer(60f);

            Assert.AreEqual(60f, timer.RemainingSeconds);
            Assert.IsFalse(timer.IsTimeUp);
        }

        [Test]
        public void Tick_CountsDown()
        {
            var timer = new LevelTimer(60f);

            timer.Tick(1.5f);
            timer.Tick(2.5f);

            Assert.AreEqual(56f, timer.RemainingSeconds, 0.0001f);
        }

        [Test]
        public void Tick_NeverGoesBelowZero()
        {
            var timer = new LevelTimer(5f);

            timer.Tick(30f);

            Assert.AreEqual(0f, timer.RemainingSeconds);
            Assert.IsTrue(timer.IsTimeUp);
        }

        [Test]
        public void Pause_StopsTheCountdownAndResumeRestartsIt()
        {
            var timer = new LevelTimer(60f);
            timer.Tick(10f);

            timer.Pause();
            timer.Tick(20f);
            var whilePaused = timer.RemainingSeconds;
            timer.Resume();
            timer.Tick(5f);

            Assert.AreEqual(50f, whilePaused, 0.0001f);
            Assert.AreEqual(45f, timer.RemainingSeconds, 0.0001f);
        }

        [Test]
        public void Stop_FreezesTheTimeLeft()
        {
            var timer = new LevelTimer(60f);
            timer.Tick(20f);

            timer.Stop();
            timer.Tick(30f);

            Assert.AreEqual(40f, timer.RemainingSeconds, 0.0001f);
        }

        [Test]
        public void TimeRanOut_IsRaisedExactlyOnce()
        {
            var timer = new LevelTimer(10f);
            var raised = 0;
            timer.TimeRanOut += () => raised++;

            timer.Tick(4f);
            timer.Tick(7f);
            timer.Tick(3f);

            Assert.AreEqual(1, raised);
        }

        [Test]
        public void TimeBonus_IsOnePointPerFullSecondLeft()
        {
            var timer = new LevelTimer(60f);
            timer.Tick(15.4f); // 44.6 s left

            Assert.AreEqual(44, timer.WholeSecondsLeft);
            Assert.AreEqual(44, timer.TimeBonus(1));
            Assert.AreEqual(88, timer.TimeBonus(2));
        }

        [Test]
        public void TimeBonus_IsZeroOnceTimeIsUp()
        {
            var timer = new LevelTimer(60f);
            timer.Tick(60f);

            Assert.AreEqual(0, timer.TimeBonus(1));
        }

        [TestCase(60f, "1:00")]
        [TestCase(59.2f, "1:00")]
        [TestCase(59f, "0:59")]
        [TestCase(90f, "1:30")]
        [TestCase(120f, "2:00")]
        [TestCase(9.5f, "0:10")]
        [TestCase(0.4f, "0:01")]
        [TestCase(0f, "0:00")]
        public void Format_ShowsMinutesAndSeconds(float seconds, string expected)
        {
            Assert.AreEqual(expected, LevelTimer.Format(seconds));
        }
    }
}
