using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Achievements;
using Recreo.Common;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Town;
using Recreo.Tutorial;

namespace Recreo.Tests
{
    /// The tutorial's rules (D81): lesson progress, its practice scoring, the item field that waits for more items, a
    /// granted Freeze, its route through the scenes and its achievement.
    public class TutorialTests
    {
        TestData data;

        [SetUp]
        public void SetUp() => data = new TestData();

        [TearDown]
        public void TearDown() => data.DestroyAll();

        static TutorialLessonSequence Sequence(params TutorialStep[] steps) => new(new List<TutorialStep>(steps));

        // ---------------------------------------------------------------- TutorialLessonSequence

        [Test]
        public void Lesson_EndsWhenItsGoalHappensOftenEnough()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.SortCorrect, 2), new TutorialStep(TutorialGoal.Continue));

            Assert.That(run.Report(TutorialGoal.SortCorrect), Is.True);
            Assert.That(run.CanAdvance(0), Is.False);
            Assert.That(run.Report(TutorialGoal.SortCorrect), Is.True);
            Assert.That(run.CanAdvance(0), Is.True);
            run.Advance();
            Assert.That(run.Index, Is.EqualTo(1));
            Assert.That(run.GoalMet, Is.False);
        }

        [Test]
        public void Lesson_IgnoresOtherGoals()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.WrongDrop));

            Assert.That(run.Report(TutorialGoal.SortCorrect), Is.False);
            Assert.That(run.GoalMet, Is.False);
            Assert.That(run.Report(TutorialGoal.WrongDrop), Is.True);
            Assert.That(run.GoalMet, Is.True);
            Assert.That(run.Report(TutorialGoal.WrongDrop), Is.False, "a met goal counts once");
        }

        [Test]
        public void ClearFieldLesson_WaitsUntilItsItemsAreGone()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.FreezeUsed, clearField: true));
            run.Report(TutorialGoal.FreezeUsed);

            Assert.That(run.CanAdvance(2), Is.False);
            Assert.That(run.CanAdvance(0), Is.True);
        }

        [Test]
        public void Retry_StartsTheLessonAgainUntilItsTriesAreUsed()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.Rescued, maxTries: 3));

            Assert.That(run.Retry(), Is.True);
            Assert.That(run.Retry(), Is.True);
            Assert.That(run.Retry(), Is.False, "after its tries the lesson is passed, so nobody gets stuck");
        }

        [Test]
        public void Retry_WithNoLimitAlwaysStartsAgain()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.SortCorrect, maxTries: 0));
            for (var i = 0; i < 20; i++) Assert.That(run.Retry(), Is.True);
        }

        [Test]
        public void Restart_GoesBackToTheFirstLesson()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.Continue), new TutorialStep(TutorialGoal.Door));
            run.Report(TutorialGoal.Continue);
            run.Advance();
            run.Restart();

            Assert.That(run.Index, Is.EqualTo(0));
            Assert.That(run.GoalMet, Is.False);
            Assert.That(run.Tries, Is.EqualTo(0));
        }

        [Test]
        public void Sequence_IsFinishedAfterTheLastLesson()
        {
            var run = Sequence(new TutorialStep(TutorialGoal.Continue));
            run.Report(TutorialGoal.Continue);
            run.Advance();

            Assert.That(run.IsFinished, Is.True);
            Assert.That(run.Report(TutorialGoal.Continue), Is.False);
        }

        // ---------------------------------------------------------------- TutorialScoring

        [Test]
        public void Scoring_GivesLevelPointsAndAlwaysGuidesAMistake()
        {
            var score = new ScoreModel();
            var scoring = new TutorialScoring(data.Scoring(), score);
            var item = new FieldItem(0, data.Item("bottle", WasteCategory.Glass), 10f);

            var wrong = scoring.Sort(item, WasteCategory.Paper);
            Assert.That(wrong.Correct, Is.False);
            Assert.That(wrong.ShowGuide, Is.True, "the tutorial explains on the first mistake");

            var right = scoring.Sort(item, WasteCategory.Glass);
            Assert.That(right.Correct, Is.True);
            Assert.That(right.Attempt, Is.EqualTo(2));
            Assert.That(score.Value, Is.EqualTo(data.Scoring().PointsForAttempt(2)));
        }

        [Test]
        public void Scoring_RescuedItemEarnsPartOfItsPointsAndIsNoFirstTry()
        {
            var config = data.Scoring();
            var score = new ScoreModel();
            var scoring = new TutorialScoring(config, score);
            var item = new FieldItem(0, data.Item("magazine", WasteCategory.Paper), 10f);
            new ItemField(() => null, 1, 10f, 1f).Return(item, 3f); // rescued the way the game does (D54)

            var result = scoring.Sort(item, WasteCategory.Paper);

            Assert.That(result.Attempt, Is.GreaterThanOrEqualTo(2));
            var expected = (int)System.Math.Round(config.PointsForAttempt(1) * config.RescuePointsFactor,
                System.MidpointRounding.AwayFromZero);
            Assert.That(score.Value, Is.EqualTo(expected));
        }

        [Test]
        public void Scoring_ResetClearsScoreAndMultiplier()
        {
            var score = new ScoreModel();
            var scoring = new TutorialScoring(data.Scoring(), score);
            scoring.ApplySkillReward(5);
            scoring.Sort(new FieldItem(0, data.Item("paper", WasteCategory.Paper), 10f), WasteCategory.Paper);

            scoring.Reset();

            Assert.That(score.Value, Is.EqualTo(0));
            Assert.That(scoring.Multiplier.Active, Is.False);
        }

        // ---------------------------------------------------------------- shared pieces the tutorial needs

        [Test]
        public void ItemField_ThatWaitsForMore_KeepsAskingAfterANull()
        {
            var queue = new Queue<WasteItemData>();
            var field = new ItemField(() => queue.Count > 0 ? queue.Dequeue() : null, 2, 10f, 0f) { WaitsForMore = true };

            field.Tick(0.1f);
            Assert.That(field.SourceEmpty, Is.False);

            queue.Enqueue(data.Item("can", WasteCategory.PlasticMetal));
            field.Tick(0.1f);
            Assert.That(field.Active.Count, Is.EqualTo(1));
        }

        [Test]
        public void ItemField_ThatDoesNotWait_StopsAtTheFirstNull()
        {
            var field = new ItemField(() => null, 2, 10f, 0f);
            field.Tick(0.1f);
            Assert.That(field.SourceEmpty, Is.True);
        }

        [Test]
        public void Freeze_GrantGivesAReadyCharge()
        {
            var freeze = new FreezeCharge(5, 1, 3f);

            Assert.That(freeze.Grant(), Is.True);
            Assert.That(freeze.Charges, Is.EqualTo(1));
            Assert.That(freeze.Grant(), Is.False, "never above the limit");
            Assert.That(freeze.Use(), Is.True);
        }

        [Test]
        public void Route_TutorialFromJourneyAndFromHowToPlay()
        {
            var route = new JourneyRoute();
            route.EnterTutorial(false);
            Assert.That(route.InTutorial, Is.True);
            Assert.That(route.TutorialFromHowToPlay, Is.False);

            route.ReturnToTown(0);
            Assert.That(route.InTutorial, Is.False);
            Assert.That(route.TakeOpenTown(), Is.True, "the door leads to the town");

            route.EnterTutorial(true);
            Assert.That(route.TutorialFromHowToPlay, Is.True);
            route.EnterLevel(0);
            Assert.That(route.InTutorial, Is.False, "a level is never played as the tutorial");
        }

        [Test]
        public void Achievements_TutorialDoorUnlocksItsAchievementAndPracticeSortsCountForNothing()
        {
            var store = new InMemoryAchievementStore();
            var tracker = new AchievementTracker(store);
            var unlocked = new List<string>();
            tracker.Unlocked += unlocked.Add;

            for (var i = 0; i < 6; i++) tracker.OnItemSorted(new ItemSorted(true, 1, false, false, "x", practice: true));
            Assert.That(unlocked, Is.Empty, "no First sort or streak from the tutorial");

            tracker.OnTutorialCompleted(new TutorialCompleted());
            Assert.That(unlocked, Is.EqualTo(new[] { AchievementIds.TutorialDone }));
        }

        // ---------------------------------------------------------------- D90: hold to skip (the beta's F7)

        [Test]
        public void HoldToSkip_CompletesOnceAfterHoldingLongEnough()
        {
            var hold = new HoldProgress(1f, 0.3f);
            Assert.That(hold.Tick(0.5f, true), Is.False);
            Assert.That(hold.Value, Is.EqualTo(0.5f).Within(1e-4));
            Assert.That(hold.Tick(0.5f, true), Is.True, "1 s of holding completes it");
            Assert.That(hold.Tick(0.5f, true), Is.False, "it completes only once while still held");
            hold.Tick(0.1f, false); // let go: it can start again
            Assert.That(hold.Value, Is.EqualTo(0f));
        }

        [Test]
        public void HoldToSkip_AQuickTapNeverSkips_AndAnEarlyReleaseDrains()
        {
            var hold = new HoldProgress(1f, 0.3f);
            for (var i = 0; i < 20; i++)
            {
                Assert.That(hold.Tick(0.1f, true), Is.False);   // a tap: held for a tenth of a second
                Assert.That(hold.Tick(0.3f, false), Is.False);  // let go: drains back to 0
            }
            Assert.That(hold.Value, Is.EqualTo(0f));
            hold.Tick(0.6f, true);
            hold.Tick(0.15f, false);
            Assert.That(hold.Value, Is.EqualTo(0.1f).Within(1e-4), "0.6 held, then half the drain time: 0.6 - 0.5");
        }

        [Test]
        public void SkipRule_HiddenOnTheFirstJourneyUntilTheFirstLessonIsDone()
        {
            Assert.That(TutorialSkipRule.Visible(false, 0), Is.False, "first Journey, lesson 1 not done");
            Assert.That(TutorialSkipRule.Visible(false, 1), Is.True, "lesson 1 done (on the island or in the room)");
            Assert.That(TutorialSkipRule.Visible(false, 2), Is.True, "the practice room after the island's two lessons");
            Assert.That(TutorialSkipRule.Visible(true, 0), Is.True, "replayed from How to Play: at once");
        }
    }
}
