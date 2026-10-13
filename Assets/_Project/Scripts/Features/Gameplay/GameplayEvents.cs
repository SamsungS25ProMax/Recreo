namespace Recreo.Gameplay
{
    /// Published on the EventBus when a play starts (Level 1, or a Challenge run). Achievements reset their
    /// per-play counts.
    public readonly struct PlayStarted { }

    /// Published on the EventBus after every drop into a bin.
    public readonly struct ItemSorted
    {
        public readonly bool Correct;
        /// 1-based: 1 = first try.
        public readonly int Attempt;
        public readonly bool ShowGuide;
        public readonly bool IsTricky;
        /// The item's id (WasteItemData.Id); the Recycling Guide unlocks cards by it.
        public readonly string ItemId;

        public ItemSorted(bool correct, int attempt, bool showGuide, bool isTricky, string itemId = null)
        {
            Correct = correct;
            Attempt = attempt;
            ShowGuide = showGuide;
            IsTricky = isTricky;
            ItemId = itemId;
        }

        public bool FirstTryCorrect => Correct && Attempt == 1;
    }

    /// Published on the EventBus when the results screen of a level opens.
    public readonly struct LevelCompleted
    {
        public readonly LevelResult Result;
        public readonly int TotalLevels;
        public readonly bool IsFinalLevel;

        public LevelCompleted(LevelResult result, int totalLevels, bool isFinalLevel)
        {
            Result = result;
            TotalLevels = totalLevels;
            IsFinalLevel = isFinalLevel;
        }
    }
}
