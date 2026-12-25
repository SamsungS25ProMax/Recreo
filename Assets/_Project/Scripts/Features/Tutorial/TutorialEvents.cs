namespace Recreo.Tutorial
{
    /// Published on the EventBus when the player walks through the practice room's door at the end of the tutorial
    /// (D81). Unlocks the "tutorial_done" achievement; Skip doesn't publish it.
    public readonly struct TutorialCompleted { }

    /// Published on the EventBus when the sky island's tower door or the practice room's door swings open (for its sound).
    public readonly struct TutorialDoorOpened { }

    /// Published on the EventBus when a tutorial lesson starts (for a sound, and for tests). Index is 0-based.
    public readonly struct TutorialLessonStarted
    {
        public readonly int Index;
        public TutorialLessonStarted(int index) => Index = index;
    }
}
