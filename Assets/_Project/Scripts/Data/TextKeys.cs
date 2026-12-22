namespace Recreo.Data
{
    /// Every string-table key used from code. Keys typed into LocalizedText components in scenes
    /// and prefabs use the same names. Both string tables must contain every key (see StringTableTests).
    public static class TextKeys
    {
        // Main menu
        public const string MenuVersion = "menu.version";         // {0} = version, e.g. 1.2

        // HUD
        public const string HudScore = "hud.score";               // {0} = score
        public const string HudLevel = "hud.level";               // {0} = level number
        public const string HudTimeUp = "hud.timeUp";

        // Feedback popup and guide
        public const string FeedbackCorrect = "feedback.correct";
        public const string FeedbackIncorrect = "feedback.incorrect";
        public const string FeedbackTryAgain = "feedback.tryAgain";
        public const string FeedbackSeeHint = "feedback.seeHint";
        public const string FeedbackMissed = "feedback.missed";      // floating note at the bin for a missed item
        public const string GuideMissedNote = "guide.missedNote";    // {0} = bin name, in the missed item's bubble
        /// The missed item's note when it can still be rescued (D54): "Belongs in: {0}. Tap to rescue!".
        public const string GuideMissedNoteRescue = "guide.missedNoteRescue";
        /// The points over a bin for a mystery item sorted right first time (D52): "{0} Mystery!".
        public const string FeedbackMystery = "feedback.mystery";
        public const string FinalRush = "rush.banner";              // D119
        public const string StreakLabel = "streak.label";            // {0} = first-try sorts in a row
        public const string CountdownGo = "countdown.go";            // last step of the 3-2-1
        public const string GuideGoesIn = "guide.goesIn";         // {0} = bin name

        // Results
        public const string ResultsLevelComplete = "results.levelComplete";
        public const string ResultsAllComplete = "results.allComplete";
        /// The points over a bin when the skill check's multiplier applied (D56): "{0} ×{1}", e.g. "+18 ×1.8".
        public const string FeedbackMultiplied = "feedback.multiplied";
        /// The skill check overlay (D56).
        public const string SkillTitle = "skill.title";
        // D64: full bins.
        public const string BinFullTag = "bin.fullTag";             // "Full! Hold to empty" above a full bin
        public const string BinEmptyTitle = "bin.emptyTitle";       // the skill check panel's title when emptying a bin
        public const string BinEmptied = "bin.emptied";             // the result when the check is hit
        public const string BinStillFull = "bin.stillFull";         // the result when it is missed
        public const string FeedbackBinFull = "feedback.binFull";   // at the bin when an item is dropped on a full bin
        // D89: batch contamination.
        public const string BinContaminatedTag = "bin.contaminatedTag";       // "Contaminated! Hold to clean" above the bin
        public const string BinCleanTitle = "bin.cleanTitle";                 // the skill check panel's title when cleaning
        public const string BinCleaned = "bin.cleaned";                       // the result when the check is hit
        public const string BinStillContaminated = "bin.stillContaminated";   // the result when it is missed
        public const string FeedbackBinContaminated = "feedback.binContaminated"; // at the bin when an item is dropped on it
        public const string FeedbackBatchLost = "feedback.batchLost";         // {0} points: "−30" at the bin after cleaning
        // D89: the results' collection report (a column on the right of the level card).
        public const string ResultsReportTitle = "results.reportTitle";
        public const string ResultsVerdictClean = "results.verdictClean";
        public const string ResultsVerdictOne = "results.verdictOne";         // {0} items, {1} points
        public const string ResultsVerdictMany = "results.verdictMany";       // {0} bins, {1} items, {2} points
        public const string ResultsVerdictNoLoss = "results.verdictNoLoss"; // D89: {0} contaminated bins, all empty: nothing lost
        public const string ResultsMistakesTitle = "results.mistakesTitle";
        public const string ResultsMistakeRow = "results.mistakeRow";         // {0} item, {1} its bin (coloured)
        public const string ResultsMistakesMore = "results.mistakesMore";     // {0} more mistakes
        public const string ResultsNoMistakes = "results.noMistakes";
        public const string SkillHint = "skill.hint";
        /// {0} hits, {1} rounds, {2} multiplier, {3} sorts: "4/5 · ×1.8 for the next 5 sorts".
        public const string SkillResult = "skill.result";
        /// The same plus {4} seconds (Challenge).
        public const string SkillResultTime = "skill.resultTime";
        /// {0} hits, {1} rounds, no reward: "0/5 · No bonus this time".
        public const string SkillNone = "skill.none";
        /// The HUD while a multiplier lasts: {0} multiplier, {1} sorts left.
        public const string HudMultiplier = "hud.multiplier";
        /// The results title when the player ended the level from the pause menu (D49).
        public const string ResultsLevelEnded = "results.levelEnded";
        public const string ResultsItemsScore = "results.itemsScore"; // {0}
        public const string ResultsTimeBonus = "results.timeBonus";   // {0}
        public const string ResultsTotal = "results.total";           // {0}
        public const string ResultsMissed = "results.missed";       // {0} items that disappeared
        public const string ResultsNext = "results.next";
        public const string ResultsFinish = "results.finish";
        public const string ResultsBest = "results.best";             // {0} the level's best total (D38)
        public const string ResultsRankUp = "results.rankUp";         // {0} the new rank title (D38)
        /// The results' Next button when the level was entered from a town spot (28 Nov 2026).
        public const string ResultsBackToTown = "results.backToTown";

        // The walkable town (28 Nov 2026)
        public const string TownHint = "town.hint";
        public const string TownStars = "town.stars";                 // {0} stars earned, {1} stars possible
        public const string TownEnter = "town.enter";
        public const string TownReplay = "town.replay";
        public const string TownLocked = "town.locked";               // {0} the spot to finish first
        public const string TownLevelBody = "town.levelBody";         // {0} level number, {1} best stars
        public const string TownClean = "town.clean";
        public const string TownMaxStars = "town.maxStars";
        public const string TownDirty = "town.dirty";                 // {0} stars needed
        public const string TownChallengeBody = "town.challengeBody";
        public const string TownSpotCampus = "town.spot.campus";
        public const string TownSpotKitchen = "town.spot.kitchen";
        public const string TownSpotGotongRoyong = "town.spot.gotongRoyong";
        public const string TownSpotChallenge = "town.spot.challenge";
        public const string TownBack = "town.back";
        // D95 (12 Dec 2026): the loading card. Its name reuses town.spot.* and tutorial.setting, or these two;
        // "Tap to start" is a LocalizedText on the card.
        public const string LoadingTap = "loading.tap";
        public const string LoadingTown = "loading.town";             // the card into the walkable town
        public const string LoadingTutorial = "loading.tutorial";     // the card into the tutorial's sky island

        // The tutorial (D81). Each lesson's title, text and retry text are keys in its TutorialLesson asset
        // ("tutorial.<lesson>.title" / ".body" / ".retry"); ContentTests checks they exist in both tables.
        public const string TutorialStep = "tutorial.step";           // {0} this lesson, {1} lessons
        public const string TutorialHud = "tutorial.hud";             // the HUD's level label
        public const string TutorialSetting = "tutorial.setting";     // the HUD's setting label (the room)
        public const string TutorialNext = "tutorial.next";           // the bubble's Next button
        public const string TutorialSkip = "tutorial.skip";           // hold to skip (D90; the Skip button until then)
        public const string TutorialDoor = "tutorial.door";           // the sign over the open door
        public const string HowToTutorial = "howto.tutorial";         // How to Play's "Play the tutorial" button
        // How to Play's two notes (D115); its four bins' lines are HowToBin below
        public const string HowToDrag = "howto.step.drag";
        public const string HowToClean = "howto.step.clean";
        public const string HowToCat = "howto.step.cat";            // D116
        public const string HowToPasser = "howto.step.passer";     // D120
        public const string HowToRush = "howto.step.rush";          // D119
        // The tutorial's sky island (D86): the tower door's card and the sign by the bridge
        public const string IslandCardTitle = "tutorial.island.cardTitle";  // the tower's name on its card
        public const string IslandCardBody = "tutorial.island.cardBody";    // what is inside
        public const string IslandSign = "tutorial.island.sign";            // the wooden sign by the path
        public const string IslandCardEnter = "tutorial.island.cardEnter";  // the card's button: go into the tower

        // Rank titles (D38); the keys themselves are listed in RankConfig.asset
        public const string AchievementsRank = "achievements.rank";   // {0} title, {1} best stars, {2} most stars

        // Challenge mode (M3)
        public const string ChallengeLives = "challenge.lives";         // {0} lives left
        public const string ChallengeLivesLeft = "challenge.livesLeft"; // {0} lives left, after a mistake
        public const string ChallengeOver = "challenge.over";
        public const string ChallengeNewBest = "challenge.newBest";
        public const string ChallengeSorted = "challenge.sorted";       // {0} items sorted right first time
        public const string ChallengeBest = "challenge.best";           // {0} best score
        public const string ChallengeScore = "challenge.score";         // {0} score
        public const string ChallengePlayAgain = "challenge.playAgain";
        public const string LeaderboardPlaced = "leaderboard.placed";            // {0} rank on the leaderboard (D41)
        public const string LeaderboardNeedJourney = "leaderboard.needJourney";
        public const string LeaderboardNeedNickname = "leaderboard.needNickname";

        // Nickname pop-up (D41)
        public const string NicknameTitle = "nickname.title";
        /// The nickname pop-up's title on the Challenge end card (D50).
        public const string NicknameJoinTitle = "nickname.joinTitle";

        public const string ChallengeGolden = "challenge.golden";       // {0} golden items sorted right first time, {1} that appeared (D40)

        // Recycling Guide (M2)
        public const string GuideCount = "recyclingGuide.count";        // {0} unlocked, {1} total
        public const string GuideBin = "recyclingGuide.bin";            // {0} bin name
        public const string GuideLocked = "recyclingGuide.locked";
        public const string GuidePick = "recyclingGuide.pick";
        /// What a locked card shows instead of the item's name (D72: "?").
        public const string GuideLockedName = "recyclingGuide.lockedName";

        // Achievements
        public const string AchievementsCount = "achievements.count";   // {0} unlocked, {1} total
        public const string AchievementUnlocked = "achievements.unlockedToast";

        // Settings
        public const string SettingsResetConfirm = "settings.resetConfirm";
        public const string SettingsResetDone = "settings.resetDone";
        public const string SettingsClearLeaderboardConfirm = "settings.clearLeaderboardConfirm";
        public const string SettingsClearLeaderboardDone = "settings.clearLeaderboardDone";
        public const string SettingsVolumePercent = "settings.volumePercent"; // {0} = 0–100

        public static string ItemName(WasteItemData item) => $"item.{item.Id}";
        public static string ItemHint(WasteItemData item) => $"item.{item.Id}.hint";
        /// The item's description in the Recycling Guide's pop-up (D72; every item has one).
        public static string ItemDescription(WasteItemData item) => $"item.{item.Id}.desc";
        /// The developer's own note about the item, shown small under the description (D72; optional, the developer
        /// edits it in the string tables).
        public static string ItemNote(WasteItemData item) => $"item.{item.Id}.note";
        public static string CategoryName(WasteCategory category) => $"category.{Stem(category)}";
        public static string CategoryReason(WasteCategory category) => $"category.{Stem(category)}.reason";
        /// What goes in the bin, in a few words, on How to Play (D115).
        public static string HowToBin(WasteCategory category) => $"howto.bin.{Stem(category)}";
        public static string AchievementName(string id) => $"achievement.{id}.name";
        public static string AchievementDescription(string id) => $"achievement.{id}.desc";

        static string Stem(WasteCategory category) => category.ToString().ToLowerInvariant();
    }
}
