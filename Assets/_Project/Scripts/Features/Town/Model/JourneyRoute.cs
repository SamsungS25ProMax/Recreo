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

        /// The first Journey (or How to Play → Play the tutorial) opens the tutorial (D81).
        public void EnterTutorial(bool fromHowToPlay)
        {
            StartLevelIndex = 0;
            FromTown = false;
            ChallengeFromTown = false;
            InTutorial = true;
            TutorialFromHowToPlay = fromHowToPlay;
        }

        /// A town spot opens Journey level `levelIndex` (0-based).
        public void EnterLevel(int levelIndex)
        {
            StartLevelIndex = Math.Max(0, levelIndex);
            FromTown = true;
            ChallengeFromTown = false;
            InTutorial = false;
            TutorialFromHowToPlay = false;
        }

        /// The town's recycling corner opens Challenge.
        public void EnterChallenge()
        {
            StartLevelIndex = 0;
            FromTown = false;
            ChallengeFromTown = true;
            InTutorial = false;
            TutorialFromHowToPlay = false;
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
            StartLevelIndex = 0;
        }

        /// Leaving to the main menu instead: nothing is pending any more.
        public void Clear()
        {
            openTown = false;
            celebrateLevel = 0;
            FromTown = false;
            ChallengeFromTown = false;
            InTutorial = false;
            TutorialFromHowToPlay = false;
            StartLevelIndex = 0;
        }

        /// Read once by the main menu when it opens: true means show the town straight away.
        public bool TakeOpenTown()
        {
            var value = openTown;
            openTown = false;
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
