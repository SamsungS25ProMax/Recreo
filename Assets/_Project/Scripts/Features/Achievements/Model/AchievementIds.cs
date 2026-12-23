namespace Recreo.Achievements
{
    /// Achievement ids (D12, plus two for M2 and M3, and the tutorial's, D81). Must match AchievementCatalog and the string-table keys.
    public static class AchievementIds
    {
        public const string FirstSort = "first_sort";
        public const string PerfectLevel = "perfect_level";
        public const string SpeedSorter = "speed_sorter";
        public const string Streak5 = "streak_5";
        public const string TrickyMaster = "tricky_master";
        public const string NoHints = "no_hints";
        public const string ThreeStarsAll = "three_stars_all";
        public const string FinishAll = "finish_all";
        public const string GuideComplete = "guide_complete";
        public const string ChallengeChampion = "challenge_champion";
        /// Walk through the practice room's door at the end of the tutorial (D81); Skip doesn't earn it.
        public const string TutorialDone = "tutorial_done";
        public const string LazyBoy = "lazy_boy";

        public static readonly string[] All =
        {
            FirstSort, PerfectLevel, SpeedSorter, Streak5, TrickyMaster, NoHints, ThreeStarsAll, FinishAll,
            GuideComplete, ChallengeChampion, TutorialDone, LazyBoy
        };
    }
}
