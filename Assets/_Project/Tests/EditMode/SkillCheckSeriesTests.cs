using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// The skill check quick-time event (D56): 5 rounds, each faster with a smaller zone; a press in the zone is a hit,
    /// a press outside it or no press before the needle passes it is a miss; every round is played and the hits are
    /// counted. Since D94 a round can open with a heads-up (the needle waits, presses are ignored).
    public class SkillCheckSeriesTests
    {
        // The values shipped until D94: 5 rounds from 1.6 s / 70° to 0.8 s / 30°, zones starting between 90° and 270°,
        // 0.4 s gap, no heads-up; the rules don't depend on the shipped numbers (ContentTests checks those).
        // A roll of 0.5 puts each zone's start halfway, at 180°.
        static SkillCheckSeries NewSeries(float roll = 0.5f) =>
            new(new SkillCheckSettings(5, 1.6f, 0.8f, 70f, 30f, 90f, 270f, 0.4f), () => roll);

        // D94: the same, with a 0.6 s heads-up before every round's needle moves.
        static SkillCheckSeries NewWarnedSeries(float roll = 0.5f) =>
            new(new SkillCheckSettings(5, 1.6f, 0.8f, 70f, 30f, 90f, 270f, 0.4f, 0.6f), () => roll);

        // Seconds for the needle to reach the middle of the current round's zone.
        static float ToZoneMiddle(SkillCheckSeries series)
        {
            var middle = series.Check.ZoneStartDegrees + series.Check.ZoneDegrees / 2f;
            return middle / 360f * series.SweepSeconds;
        }

        [Test]
        public void TheFirstRound_IsTheEasiest()
        {
            var series = NewSeries();

            series.Begin();

            Assert.AreEqual(0, series.Round);
            Assert.AreEqual(1.6f, series.SweepSeconds, 1e-4f);
            Assert.AreEqual(70f, series.Check.ZoneDegrees, 1e-4f);
            Assert.AreEqual(180f, series.Check.ZoneStartDegrees, 1e-4f);
            Assert.AreEqual(0f, series.Check.NeedleDegrees);
        }

        [Test]
        public void EachRound_IsFasterWithASmallerZone()
        {
            var series = NewSeries();

            for (var i = 1; i < 5; i++)
            {
                Assert.Less(series.Difficulty(i).sweepSeconds, series.Difficulty(i - 1).sweepSeconds);
                Assert.Less(series.Difficulty(i).zoneDegrees, series.Difficulty(i - 1).zoneDegrees);
            }
            Assert.AreEqual(0.8f, series.Difficulty(4).sweepSeconds, 1e-4f);
            Assert.AreEqual(30f, series.Difficulty(4).zoneDegrees, 1e-4f);
        }

        [Test]
        public void APressInTheZone_IsAHit()
        {
            var series = NewSeries();
            var ended = new List<bool>();
            series.RoundEnded += (_, hit) => ended.Add(hit);
            series.Begin();

            series.Tick(ToZoneMiddle(series));
            var accepted = series.Press();

            Assert.IsTrue(accepted);
            Assert.AreEqual(1, series.Hits);
            CollectionAssert.AreEqual(new[] { true }, ended);
            Assert.IsTrue(series.InGap);
        }

        [Test]
        public void APressOutsideTheZone_IsAMiss()
        {
            var series = NewSeries();
            var ended = new List<bool>();
            series.RoundEnded += (_, hit) => ended.Add(hit);
            series.Begin();

            series.Tick(0.2f); // 45°, before the zone at 180°
            series.Press();

            Assert.AreEqual(0, series.Hits);
            CollectionAssert.AreEqual(new[] { false }, ended);
        }

        [Test]
        public void NoPressBeforeTheNeedlePassesTheZone_IsAMiss()
        {
            var series = NewSeries();
            var ended = new List<bool>();
            series.RoundEnded += (_, hit) => ended.Add(hit);
            series.Begin();

            series.Tick(1.2f); // 270°, past the zone (180°–250°)

            CollectionAssert.AreEqual(new[] { false }, ended);
            Assert.IsTrue(series.InGap);
        }

        [Test]
        public void PressesBetweenRounds_AreIgnored_AndTheNextRoundStartsAfterTheGap()
        {
            var series = NewSeries();
            series.Begin();
            series.Tick(ToZoneMiddle(series));
            series.Press();

            Assert.IsFalse(series.Press(), "during the gap");
            series.Tick(0.3f);
            Assert.AreEqual(0, series.Round);

            series.Tick(0.2f);
            Assert.AreEqual(1, series.Round);
            Assert.IsFalse(series.InGap);
            Assert.AreEqual(1, series.Hits);
        }

        [Test]
        public void EveryRoundIsPlayed_AndTheHitsAreCounted()
        {
            var series = NewSeries();
            var completed = -1;
            series.Completed += hits => completed = hits;
            series.Begin();

            for (var round = 0; round < 5; round++)
            {
                if (round % 2 == 0) series.Tick(ToZoneMiddle(series)); // rounds 1, 3 and 5 hit
                else series.Tick(0.05f);                                // rounds 2 and 4 pressed too early
                series.Press();
                series.Tick(0.4f);
            }

            Assert.AreEqual(3, completed);
            Assert.IsTrue(series.Finished);
            Assert.IsFalse(series.Running);
            Assert.IsFalse(series.Press(), "after the last round");
        }

        // D94 (the beta's F2): every round opens with a heads-up; the needle waits at 12 o'clock and presses are ignored.
        [Test]
        public void WithAHeadsUp_EveryRoundIsWarned_AndTheNeedleWaits()
        {
            var series = NewWarnedSeries();
            var warned = new List<int>();
            series.RoundWarned += round => warned.Add(round);
            series.Begin();

            CollectionAssert.AreEqual(new[] { 0 }, warned);
            Assert.IsTrue(series.InWarning);
            series.Tick(0.5f);
            Assert.AreEqual(0f, series.Check.NeedleDegrees, "the needle waits during the heads-up");
            Assert.IsFalse(series.Press(), "a press during the heads-up is ignored");
            Assert.AreEqual(0, series.Hits);

            series.Tick(0.11f); // the heads-up ends (a hair over the 0.1 s left, for float rounding)
            Assert.IsFalse(series.InWarning);
            series.Tick(ToZoneMiddle(series));
            Assert.IsTrue(series.Press());
            Assert.AreEqual(1, series.Hits);

            series.Tick(0.4f); // the gap, then round 2's heads-up
            Assert.AreEqual(1, series.Round);
            CollectionAssert.AreEqual(new[] { 0, 1 }, warned);
            Assert.IsTrue(series.InWarning);
        }

        // D94: a whole series with heads-ups plays every round and counts the hits as before.
        [Test]
        public void WithAHeadsUp_EveryRoundIsStillPlayed()
        {
            var series = NewWarnedSeries();
            var completed = -1;
            var warned = 0;
            series.RoundWarned += _ => warned++;
            series.Completed += hits => completed = hits;
            series.Begin();

            for (var round = 0; round < 5; round++)
            {
                series.Tick(0.6f);
                series.Tick(ToZoneMiddle(series));
                series.Press();
                series.Tick(0.4f);
            }

            Assert.AreEqual(5, warned);
            Assert.AreEqual(5, completed);
            Assert.IsFalse(series.InWarning);
        }

        // Without a heads-up (0 s) no round is warned and the needle starts at once, as before D94.
        [Test]
        public void WithoutAHeadsUp_NoRoundIsWarned()
        {
            var series = NewSeries();
            var warned = 0;
            series.RoundWarned += _ => warned++;
            series.Begin();

            series.Tick(0.2f);

            Assert.AreEqual(0, warned);
            Assert.IsFalse(series.InWarning);
            Assert.Greater(series.Check.NeedleDegrees, 0f);
        }

        [Test]
        public void TheZoneAlwaysEndsBefore12OClock()
        {
            // The latest start would put a wide zone past 12 o'clock; it is pulled back.
            var series = new SkillCheckSeries(new SkillCheckSettings(1, 1f, 1f, 120f, 120f, 300f, 340f, 0f), () => 1f);

            series.Begin();

            Assert.Less(series.Check.ZoneStartDegrees + series.Check.ZoneDegrees, 360f);
        }
    }
}
