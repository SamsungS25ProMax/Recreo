using System;

namespace Recreo.Town
{
    /// The link between the walkable town and the levels (28 Nov 2026). A town spot asks for a level here before the
    /// Gameplay scene loads; Gameplay reads which level to start with and whether its results go back to the town; the
    /// main menu reads whether to open the town again and which spot to celebrate. A plain object registered by
    /// SystemsInstaller, so it survives scene loads (the Services registry is static).
    public class JourneyRoute
    {
        bool openTown;
        bool openHowToPlay;
        int celebrateLevel;

        /// The Journey level (0-based) Gameplay starts with: 0 unless a town spot asked for another.
        public int StartLevelIndex { get; private set; }

        /// True while a level entered from a town spot is being played: its results lead back to the town.
        public bool FromTown { get; private set; }

        /// True while Challenge was entered from the town's recycling corner.
        public bool ChallengeFromTown { get; private set; }

        /// True while the tutorial is being played (D81): Gameplay runs it instead of the levels.
        public bool InTutorial { get; private set; }

        /// True when the tutorial was opened from How to Play (its Skip goes back there; its door still leads to the town).
        public bool TutorialFromHowToPlay { get; private set; }

        /// D86: the lessons already played on the sky island before the practice room, so the room's step count goes
        /// on from them ("3 / 16"). 0 when the practice room was opened straight away (dioramas switched off).
        public int TutorialStepsBefore { get; private set; }

        /// D86: true while the tutorial's sky island is the way into the tutorial from How to Play (its Skip goes back
        /// there). False when the first Journey opened it.
        public bool SkyIslandFromHowToPlay { get; private set; }

        /// The practice room (D81): after the sky island's lessons (D86, `stepsBefore` of them), or straight away.
        public void EnterTutorial(bool fromHowToPlay, int stepsBefore = 0)
        {
            StartLevelIndex = 0;
            FromTown = false;
            ChallengeFromTown = false;
            InTutorial = true;
            TutorialFromHowToPlay = fromHowToPlay;
            TutorialStepsBefore = Math.Max(0, stepsBefore);
            SkyIslandFromHowToPlay = false;
            openHowToPlay = false;
        }

        /// D86 (3 Dec 2026): the tutorial starts on the sky island, a screen of the menu scene, opened in place by the first
        /// Journey and by How to Play (a screen of the same scene since D115).
        public void EnterSkyIsland(bool fromHowToPlay)
        {
            StartLevelIndex = 0;
            FromTown = false;
            ChallengeFromTown = false;
            InTutorial = false;
            TutorialFromHowToPlay = false;
            TutorialStepsBefore = 0;
            SkyIslandFromHowToPlay = fromHowToPlay;
            openHowToPlay = false;
            openTown = false;
        }

        /// A town spot opens Journey level `levelIndex` (0-based).
        public void EnterLevel(int levelIndex)
        {
            StartLevelIndex = Math.Max(0, levelIndex);
            FromTown = true;
            ChallengeFromTown = false;
            InTutorial = false;
            TutorialFromHowToPlay = false;
            SkyIslandFromHowToPlay = false;
            TutorialStepsBefore = 0;
        }

        /// The town's recycling corner opens Challenge.
        public void EnterChallenge()
        {
            StartLevelIndex = 0;
            FromTown = false;
            ChallengeFromTown = true;
            InTutorial = false;
            TutorialFromHowToPlay = false;
            SkyIslandFromHowToPlay = false;
            TutorialStepsBefore = 0;
        }

        /// Results (or Challenge's end) go back to the town. `finishedLevelNumber` is the Journey level just played
        /// (1-based; 0 for Challenge or nothing), so the town can play its spot's clean-up when it has just turned clean.
        public void ReturnToTown(int finishedLevelNumber)
        {
            openTown = true;
            celebrateLevel = Math.Max(0, finishedLevelNumber);
            FromTown = false;
            ChallengeFromTown = false;
            InTutorial = false;
            TutorialFromHowToPlay = false;
            SkyIslandFromHowToPlay = false;
            TutorialStepsBefore = 0;
            openHowToPlay = false;
            StartLevelIndex = 0;
        }

        /// D115: the practice room's Skip, when the tutorial was opened from How to Play: the menu scene opens it again.
        public void ReturnToHowToPlay()
        {
            Clear();
            openHowToPlay = true;
        }

        /// Leaving to the main menu instead: nothing is pending any more.
        public void Clear()
        {
            openTown = false;
            openHowToPlay = false;
            celebrateLevel = 0;
            FromTown = false;
            ChallengeFromTown = false;
            InTutorial = false;
            TutorialFromHowToPlay = false;
            SkyIslandFromHowToPlay = false;
            TutorialStepsBefore = 0;
            StartLevelIndex = 0;
        }

        /// Read once by the main menu when it opens: true means show the town straight away.
        public bool TakeOpenTown()
        {
            var value = openTown;
            openTown = false;
            return value;
        }

        /// D115: read once by the main menu when it opens: true means show How to Play straight away.
        public bool TakeOpenHowToPlay()
        {
            var value = openHowToPlay;
            openHowToPlay = false;
            return value;
        }

        /// Read once by the town when it opens: the level whose spot should play its clean-up (0 = none).
        public int TakeCelebration()
        {
            var value = celebrateLevel;
            celebrateLevel = 0;
            return value;
        }

        /// Peeked by the town when it opens (without clearing it): the spot the player comes back to.
        public int PendingCelebration => celebrateLevel;
    }
}
