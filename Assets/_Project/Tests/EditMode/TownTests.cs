using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Town;

namespace Recreo.Tests
{
    /// The walkable town's rules and its link to the levels (28 Nov 2026).
    public class TownTests
    {
        static System.Func<int, bool> Finished(params int[] levels)
        {
            var set = new HashSet<int>(levels);
            return n => set.Contains(n);
        }

        static System.Func<int, int> Stars(Dictionary<int, int> stars) => n => stars.TryGetValue(n, out var s) ? s : 0;

        [Test]
        public void FirstSpotIsOpenAndDirtyOnANewDevice()
        {
            var state = TownRules.ForLevel(1, Finished(), Stars(new Dictionary<int, int>()), 1);
            Assert.That(state.Unlocked, Is.True);
            Assert.That(state.Finished, Is.False);
            Assert.That(state.Cleaned, Is.False);
        }

        [Test]
        public void LaterSpotOpensOnceThePreviousLevelIsFinishedWhateverTheStars()
        {
            var noStars = Stars(new Dictionary<int, int> { { 1, 0 } });
            Assert.That(TownRules.ForLevel(2, Finished(), noStars, 1).Unlocked, Is.False);
            Assert.That(TownRules.ForLevel(2, Finished(1), noStars, 1).Unlocked, Is.True);
        }

        [Test]
        public void SpotTurnsCleanAtTheStarThreshold()
        {
            var stars = Stars(new Dictionary<int, int> { { 1, 1 }, { 2, 0 } });
            Assert.That(TownRules.ForLevel(1, Finished(1, 2), stars, 1).Cleaned, Is.True);
            Assert.That(TownRules.ForLevel(2, Finished(1, 2), stars, 1).Cleaned, Is.False, "finished with 0 stars stays dirty");
            Assert.That(TownRules.ForLevel(1, Finished(1, 2), stars, 2).Cleaned, Is.False, "a higher threshold");
            Assert.That(TownRules.ForLevel(2, Finished(1, 2), stars, 0).Cleaned, Is.True, "threshold 0: any finish cleans");
        }

        [Test]
        public void SpotShowsItsBestStarsOnlyOnceFinished()
        {
            var stars = Stars(new Dictionary<int, int> { { 3, 2 } });
            Assert.That(TownRules.ForLevel(3, Finished(2, 3), stars, 1).Stars, Is.EqualTo(2));
            Assert.That(TownRules.ForLevel(3, Finished(2), stars, 1).Stars, Is.EqualTo(0));
        }

        [Test]
        public void RecyclingCornerOpensAfterTheLastLevelAndCleansAfterAChallengeScore()
        {
            Assert.That(TownRules.ForChallenge(3, Finished(1, 2), 0).Unlocked, Is.False);
            var open = TownRules.ForChallenge(3, Finished(1, 2, 3), 0);
            Assert.That(open.Unlocked, Is.True);
            Assert.That(open.Cleaned, Is.False);
            Assert.That(TownRules.ForChallenge(3, Finished(1, 2, 3), 120).Cleaned, Is.True);
        }

        [Test]
        public void PathPointsToTheFirstOpenDirtySpotInPlayOrder()
        {
            SpotState S(bool unlocked, bool cleaned) => new(unlocked, cleaned, cleaned, 0);
            Assert.That(TownRules.NextSpot(new[] { S(true, false), S(false, false), S(false, false), S(false, false) }), Is.EqualTo(0),
                "a new device: Level 1");
            Assert.That(TownRules.NextSpot(new[] { S(true, true), S(true, false), S(false, false), S(false, false) }), Is.EqualTo(1),
                "Level 1 clean: Level 2");
            Assert.That(TownRules.NextSpot(new[] { S(true, false), S(true, true), S(true, false), S(false, false) }), Is.EqualTo(0),
                "Level 1 finished without a star stays first");
            Assert.That(TownRules.NextSpot(new[] { S(true, true), S(true, true), S(true, true), S(true, false) }), Is.EqualTo(3),
                "the recycling corner last");
            Assert.That(TownRules.NextSpot(new[] { S(true, true), S(true, true), S(true, true), S(true, true) }), Is.EqualTo(-1),
                "all clean: no path");
            Assert.That(TownRules.NextSpot(null), Is.EqualTo(-1));
        }

        [Test]
        public void RouteStartsTheLevelASpotAskedFor()
        {
            var route = new JourneyRoute();
            Assert.That(route.FromTown, Is.False);
            route.EnterLevel(2);
            Assert.That(route.FromTown, Is.True);
            Assert.That(route.StartLevelIndex, Is.EqualTo(2));
            route.EnterLevel(-4);
            Assert.That(route.StartLevelIndex, Is.EqualTo(0));
        }

        [Test]
        public void ReturnToTownOpensTheTownOnceAndCelebratesOnce()
        {
            var route = new JourneyRoute();
            route.EnterLevel(1);
            route.ReturnToTown(2);
            Assert.That(route.FromTown, Is.False);
            Assert.That(route.PendingCelebration, Is.EqualTo(2));
            Assert.That(route.TakeOpenTown(), Is.True);
            Assert.That(route.TakeOpenTown(), Is.False);
            Assert.That(route.TakeCelebration(), Is.EqualTo(2));
            Assert.That(route.TakeCelebration(), Is.EqualTo(0));
        }

        [Test]
        public void ChallengeFromTownAndClear()
        {
            var route = new JourneyRoute();
            route.EnterChallenge();
            Assert.That(route.ChallengeFromTown, Is.True);
            Assert.That(route.FromTown, Is.False);
            route.Clear();
            Assert.That(route.ChallengeFromTown, Is.False);
            Assert.That(route.TakeOpenTown(), Is.False);
        }

        // D86: How to Play loads the menu scene, which opens the sky island once; its door then starts the practice
        // room with the island's lessons already counted, and the room's Skip still goes back to How to Play.
        [Test]
        public void SkyIslandFromHowToPlayOpensOnceThenCountsItsLessons()
        {
            var route = new JourneyRoute();
            route.EnterSkyIsland(true, true);
            Assert.That(route.SkyIslandFromHowToPlay, Is.True);
            Assert.That(route.InTutorial, Is.False);
            Assert.That(route.TakeOpenSkyIsland(), Is.True);
            Assert.That(route.TakeOpenSkyIsland(), Is.False);
            route.EnterTutorial(route.SkyIslandFromHowToPlay, 2);
            Assert.That(route.InTutorial, Is.True);
            Assert.That(route.TutorialFromHowToPlay, Is.True);
            Assert.That(route.TutorialStepsBefore, Is.EqualTo(2));
            Assert.That(route.SkyIslandFromHowToPlay, Is.False);
        }

        // D86: the first Journey opens the island in place (nothing to open after a scene load); a level, Challenge or
        // Clear forgets the island and its step count.
        [Test]
        public void SkyIslandFromJourneyOpensInPlaceAndIsForgottenLater()
        {
            var route = new JourneyRoute();
            route.EnterSkyIsland(false, false);
            Assert.That(route.SkyIslandFromHowToPlay, Is.False);
            Assert.That(route.TakeOpenSkyIsland(), Is.False);
            route.EnterTutorial(false, -3);
            Assert.That(route.TutorialStepsBefore, Is.EqualTo(0));
            route.EnterTutorial(false, 2);
            route.EnterLevel(1);
            Assert.That(route.TutorialStepsBefore, Is.EqualTo(0));
            route.EnterSkyIsland(true, true);
            route.Clear();
            Assert.That(route.TakeOpenSkyIsland(), Is.False);
            Assert.That(route.SkyIslandFromHowToPlay, Is.False);
        }
    }
}
