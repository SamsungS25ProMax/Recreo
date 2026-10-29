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

    /// Published on the EventBus when an item disappears before it was sorted (D27).
    public readonly struct ItemMissed
    {
        public readonly string ItemId;
        public readonly bool IsTricky;

        public ItemMissed(string itemId, bool isTricky)
        {
            ItemId = itemId;
            IsTricky = isTricky;
        }
    }

    /// Published on the EventBus for each step of the 3-2-1 before a level or a Challenge run (for the beep).
    public readonly struct CountdownTicked
    {
        public readonly bool IsGo;

        public CountdownTicked(bool isGo) => IsGo = isGo;
    }

    /// Published on the EventBus when a new item appears on screen (for its sound).
    public readonly struct ItemAppeared { }

    /// Published on the EventBus when the player starts dragging an item (for its sound).
    public readonly struct ItemPickedUp { }

    /// Published on the EventBus when an item starts blinking because it is about to disappear (D27).
    public readonly struct ItemWarned { }

    /// Published on the EventBus when the streak message appears (D32).
    public readonly struct StreakReached
    {
        public readonly int Count;

        public StreakReached(int count) => Count = count;
    }

    /// Published on the EventBus when the clock turns red (the last 10 seconds).
    public readonly struct ClockLow { }

    /// Published on the EventBus when the clock reaches 0:00.
    public readonly struct TimeUp { }

    /// Published on the EventBus when the results card reveals a lit star (D37), for its sound.
    public readonly struct ResultStarShown { }

    /// Published on the EventBus when the results card shows the "New best!" badge (D37, D38), for its sound.
    public readonly struct PersonalBestShown { }

    /// Published on the EventBus when the results card shows the "Rank up!" badge (D37, D38), for its sound.
    public readonly struct RankUpShown { }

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
