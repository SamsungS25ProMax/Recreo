using System.Linq;
using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// When skill check tokens appear (D56): a level's count spread over its window; Challenge after enough sorts, by
    /// chance, with a cooldown and an optional limit.
    public class SkillTokenScheduleTests
    {
        [Test]
        public void Level_NoTokens_WhenTheCountIsZero()
        {
            var schedule = SkillTokenSchedule.ForLevel(12, 0, 0.3f, 0.7f, () => 0.5f);

            Assert.IsEmpty(schedule.Targets);
            Assert.IsFalse(schedule.IsDue(11));
        }

        [Test]
        public void Level_OneToken_InTheMiddleOfTheWindow()
        {
            var schedule = SkillTokenSchedule.ForLevel(10, 1, 0.3f, 0.7f, () => 0.5f);

            CollectionAssert.AreEqual(new[] { 5 }, schedule.Targets);
            Assert.IsFalse(schedule.IsDue(4));
            Assert.IsTrue(schedule.IsDue(5));

            schedule.MarkOffered();
            Assert.IsFalse(schedule.IsDue(9), "only one");
        }

        [Test]
        public void Level_ATokenStaysDue_UntilItReallyAppears()
        {
            var schedule = SkillTokenSchedule.ForLevel(10, 1, 0.3f, 0.7f, () => 0.5f);

            Assert.IsTrue(schedule.IsDue(5));
            Assert.IsTrue(schedule.IsDue(6), "e.g. one was still on screen");
        }

        [TestCase(0f)]
        [TestCase(1f)]
        public void Level_ThreeTokens_AreSpreadOverTheWindow(float roll)
        {
            var schedule = SkillTokenSchedule.ForLevel(18, 3, 0.3f, 0.7f, () => roll);

            Assert.AreEqual(3, schedule.Targets.Count);
            for (var i = 1; i < 3; i++) Assert.Greater(schedule.Targets[i], schedule.Targets[i - 1]);
            Assert.That(schedule.Targets.All(t => t >= 5 && t <= 13), "inside 30 %–70 % of 18 items");
        }

        [Test]
        public void Level_NeverMoreTokensThanItemsMinusOne()
        {
            var schedule = SkillTokenSchedule.ForLevel(3, 5, 0f, 1f, () => 0.5f);

            Assert.LessOrEqual(schedule.Targets.Count, 2);
            Assert.That(schedule.Targets.All(t => t >= 1 && t <= 2));
        }

        [Test]
        public void Challenge_WaitsForEnoughSorts_AndTheChanceDecides()
        {
            var schedule = SkillTokenSchedule.ForChallenge(8, 4, 20f, 0);

            Assert.IsFalse(schedule.IsDue(7, 0.0), "before 8 sorts");
            Assert.IsFalse(schedule.IsDue(8, 0.3), "roll over 1 in 4");
            Assert.IsTrue(schedule.IsDue(8, 0.2));
        }

        [Test]
        public void Challenge_TokensAreACooldownApart()
        {
            var schedule = SkillTokenSchedule.ForChallenge(0, 1, 20f, 0);
            schedule.MarkOffered();

            Assert.IsFalse(schedule.IsDue(9, 0.0));
            schedule.Tick(19.9f);
            Assert.IsFalse(schedule.IsDue(9, 0.0));
            schedule.Tick(0.2f);
            Assert.IsTrue(schedule.IsDue(9, 0.0));
        }

        [Test]
        public void Challenge_StopsAtTheLimitPerRun()
        {
            var schedule = SkillTokenSchedule.ForChallenge(0, 1, 0f, 2);

            schedule.MarkOffered();
            Assert.IsTrue(schedule.IsDue(1, 0.0));
            schedule.MarkOffered();
            Assert.IsFalse(schedule.IsDue(2, 0.0));
            Assert.AreEqual(2, schedule.OfferedCount);
        }

        [Test]
        public void Challenge_NeverWhenTheChanceIsZero()
        {
            var schedule = SkillTokenSchedule.ForChallenge(0, 0, 0f, 0);

            Assert.IsFalse(schedule.IsDue(50, 0.0));
        }
    }
}
