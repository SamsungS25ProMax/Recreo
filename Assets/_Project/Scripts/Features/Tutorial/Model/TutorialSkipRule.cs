namespace Recreo.Tutorial
{
    /// When the tutorial's hold-to-skip button shows (D90, 6 Dec 2026, after the beta's F7: testers skipped the
    /// tutorial the moment it opened). Plain C#, tested in TutorialTests.
    public static class TutorialSkipRule
    {
        /// fromHowToPlay: the player chose to play the tutorial again, so Skip shows at once. Otherwise (the first
        /// Journey) Skip shows once the tutorial's first lesson is done. lessonsDone counts from the tutorial's very
        /// first lesson, so the practice room adds the sky island's lessons to its own.
        public static bool Visible(bool fromHowToPlay, int lessonsDone) => fromHowToPlay || lessonsDone >= 1;
    }
}
