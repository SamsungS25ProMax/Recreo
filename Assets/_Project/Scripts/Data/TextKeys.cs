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
        public const string GuideGoesIn = "guide.goesIn";         // {0} = bin name

        // Results
        public const string ResultsLevelComplete = "results.levelComplete";
        public const string ResultsAllComplete = "results.allComplete";
        public const string ResultsItemsScore = "results.itemsScore"; // {0}
        public const string ResultsTimeBonus = "results.timeBonus";   // {0}
        public const string ResultsTotal = "results.total";           // {0}
        public const string ResultsContamination = "results.contamination"; // {0} %, {1} wrong drops, {2} all drops
        public const string ResultsNext = "results.next";
        public const string ResultsFinish = "results.finish";

        // Challenge mode (M3)
        public const string ChallengeLives = "challenge.lives";         // {0} lives left
        public const string ChallengeLivesLeft = "challenge.livesLeft"; // {0} lives left, after a mistake
        public const string ChallengeOver = "challenge.over";
        public const string ChallengeNewBest = "challenge.newBest";
        public const string ChallengeSorted = "challenge.sorted";       // {0} items sorted right first time
        public const string ChallengeBest = "challenge.best";           // {0} best score
        public const string ChallengeScore = "challenge.score";         // {0} score
        public const string ChallengePlayAgain = "challenge.playAgain";

        // Recycling Guide (M2)
        public const string GuideCount = "recyclingGuide.count";        // {0} unlocked, {1} total
        public const string GuideBin = "recyclingGuide.bin";            // {0} bin name
        public const string GuideLocked = "recyclingGuide.locked";
        public const string GuidePick = "recyclingGuide.pick";

        // Achievements
        public const string AchievementsCount = "achievements.count";   // {0} unlocked, {1} total
        public const string AchievementUnlocked = "achievements.unlockedToast";

        // Settings
        public const string SettingsResetDone = "settings.resetDone";

        public static string ItemName(WasteItemData item) => $"item.{item.Id}";
        public static string ItemHint(WasteItemData item) => $"item.{item.Id}.hint";
        public static string CategoryName(WasteCategory category) => $"category.{Stem(category)}";
        public static string CategoryReason(WasteCategory category) => $"category.{Stem(category)}.reason";
        public static string AchievementName(string id) => $"achievement.{id}.name";
        public static string AchievementDescription(string id) => $"achievement.{id}.desc";

        static string Stem(WasteCategory category) => category.ToString().ToLowerInvariant();
    }
}
