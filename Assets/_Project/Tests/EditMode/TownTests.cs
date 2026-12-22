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

        // D93 (10 Dec 2026): one Play on the main menu until Level 3 is finished, then Journey and Challenge side by side,
        // exactly when the town's recycling corner opens.
        [Test]
        public void MainMenuShowsJourneyAndChallengeOnceTheRecyclingCornerOpens()
        {
            Assert.That(TownRules.JourneyAndChallengeOnMenu(3, Finished()), Is.False, "a new device: one Play");
            Assert.That(TownRules.JourneyAndChallengeOnMenu(3, Finished(1, 2)), Is.False, "Level 3 not finished yet");
            Assert.That(TownRules.JourneyAndChallengeOnMenu(3, Finished(1, 2, 3)), Is.True, "Level 3 finished");
            Assert.That(TownRules.JourneyAndChallengeOnMenu(3, Finished(1, 2, 3)),
                Is.EqualTo(TownRules.ForChallenge(3, Finished(1, 2, 3), 0).Unlocked), "the same rule as the corner");
            Assert.That(TownRules.JourneyAndChallengeOnMenu(0, Finished(1, 2, 3)), Is.False, "no last level wired: one Play");
            Assert.That(TownRules.JourneyAndChallengeOnMenu(3, null), Is.False, "no saved bests: one Play");
        }

        // D91 (9 Dec 2026): what a spot's name chip shows after its badge and name.
        [Test]
        public void NameChipShowsALockTheBestStarsOrTheBestChallengeScore()
        {
            var locked = new SpotState(false, false, false, 0);
            var open = new SpotState(true, false, false, 0);
            var twoStars = new SpotState(true, true, true, 2);
            var noStar = new SpotState(true, true, false, 0);
            Assert.That(TownRules.ChipFor(locked, false, 0), Is.EqualTo(new SpotChip(SpotChipStatus.Locked, 0)));
            Assert.That(TownRules.ChipFor(locked, true, 0), Is.EqualTo(new SpotChip(SpotChipStatus.Locked, 0)), "the corner before Level 3");
            Assert.That(TownRules.ChipFor(open, false, 0), Is.EqualTo(new SpotChip(SpotChipStatus.Open, 0)), "open, not yet finished");
            Assert.That(TownRules.ChipFor(twoStars, false, 0), Is.EqualTo(new SpotChip(SpotChipStatus.Stars, 2)));
            Assert.That(TownRules.ChipFor(noStar, false, 0), Is.EqualTo(new SpotChip(SpotChipStatus.Stars, 0)),
                "finished without a star: three empty stars");
            Assert.That(TownRules.ChipFor(new SpotState(true, true, true, 7), false, 0).Value, Is.EqualTo(3), "never more than three");
            Assert.That(TownRules.ChipFor(TownRules.ForChallenge(3, Finished(1, 2, 3), 0), true, 0),
                Is.EqualTo(new SpotChip(SpotChipStatus.Open, 0)), "the corner open, no score yet");
            Assert.That(TownRules.ChipFor(TownRules.ForChallenge(3, Finished(1, 2, 3), 1250), true, 1250),
                Is.EqualTo(new SpotChip(SpotChipStatus.Best, 1250)), "the corner played: its best score");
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

        // D86, D115: How to Play opens the sky island in place; its door then starts the practice
        // room with the island's lessons already counted, and the room's Skip still goes back to How to Play.
        [Test]
        public void SkyIslandFromHowToPlayCountsItsLessons_AndSkipReopensHowToPlayOnce()
        {
            var route = new JourneyRoute();
            route.EnterSkyIsland(true);
            Assert.That(route.SkyIslandFromHowToPlay, Is.True);
            Assert.That(route.InTutorial, Is.False);
            route.EnterTutorial(route.SkyIslandFromHowToPlay, 2);
            Assert.That(route.InTutorial, Is.True);
            Assert.That(route.TutorialFromHowToPlay, Is.True);
            Assert.That(route.TutorialStepsBefore, Is.EqualTo(2));
            Assert.That(route.SkyIslandFromHowToPlay, Is.False);
            route.ReturnToHowToPlay();
            Assert.That(route.InTutorial, Is.False);
            Assert.That(route.TakeOpenHowToPlay(), Is.True);
            Assert.That(route.TakeOpenHowToPlay(), Is.False);
        }

        // D86: the first Journey opens the island in place (nothing to open after a scene load); a level, Challenge or
        // Clear forgets the island and its step count.
        [Test]
        public void SkyIslandFromJourneyOpensInPlaceAndIsForgottenLater()
        {
            var route = new JourneyRoute();
            route.EnterSkyIsland(false);
            Assert.That(route.SkyIslandFromHowToPlay, Is.False);
            route.EnterTutorial(false, -3);
            Assert.That(route.TutorialStepsBefore, Is.EqualTo(0));
            route.EnterTutorial(false, 2);
            route.EnterLevel(1);
            Assert.That(route.TutorialStepsBefore, Is.EqualTo(0));
            route.EnterSkyIsland(true);
            route.Clear();
            Assert.That(route.TakeOpenHowToPlay(), Is.False);
            Assert.That(route.SkyIslandFromHowToPlay, Is.False);
        }

        // D95 (12 Dec 2026): each loading card says only the place's name, as on the town's paper chips.
        [Test]
        public void LoadingCards_SayThePlacesName()
        {
            var text = new FakeText(new Dictionary<string, string>
            {
                { "town.spot.kitchen", "Rumah" }, { "town.spot.challenge", "Sudut Kitar Semula" },
                { "tutorial.setting", "Bilik Latihan" }, { "loading.town", "Bandar" }, { "loading.tutorial", "Tutorial" },
            });

            Assert.That(LoadingCards.Place(text, "town.spot.kitchen").Name, Is.EqualTo("Rumah"));
            Assert.That(LoadingCards.Challenge(text).Name, Is.EqualTo("Sudut Kitar Semula"));
            Assert.That(LoadingCards.Practice(text).Name, Is.EqualTo("Bilik Latihan"));
            Assert.That(LoadingCards.Town(text).Name, Is.EqualTo("Bandar"));
            Assert.That(LoadingCards.Tutorial(text).Name, Is.EqualTo("Tutorial"));
            Assert.That(new Recreo.Core.LoadingCard(null).Name, Is.EqualTo(string.Empty));
        }

        // D95: without a loading card waiting for its tap, a scene's start runs at once (a level opened in the Editor, a
        // Load without a card), so nothing waits for a tap that never comes.
        [Test]
        public void WhenRevealed_RunsAtOnce_WithoutACard()
        {
            var go = new UnityEngine.GameObject("SceneLoaderTest");
            try
            {
                var loader = go.AddComponent<Recreo.Core.SceneLoader>();
                var ran = 0;
                loader.WhenRevealed(() => ran++);
                loader.WhenRevealed(null); // ignored
                Assert.That(ran, Is.EqualTo(1));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
