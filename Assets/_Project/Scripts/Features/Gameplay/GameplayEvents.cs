using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Published on the EventBus when a play starts (Level 1, or a Challenge run). Achievements reset their
    /// per-play counts.
    public readonly struct PlayStarted { }

    /// Published when a specific level starts its 3-2-1 countdown (1-based: 1 = Campus, 2 = Kitchen, 3 = Gotong-Royong).
    public readonly struct LevelStarted
    {
        public readonly int LevelNumber;
        public LevelStarted(int levelNumber) => LevelNumber = levelNumber;
    }

    /// Published when gameplay is paused or resumed via the Pause menu (used by GameAudio to muffle music).
    public readonly struct GameplayPaused
    {
        public readonly bool Paused;
        public GameplayPaused(bool paused) => Paused = paused;
    }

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
        /// A sort in the tutorial (D81): it plays its sound, but unlocks no achievement and no Recycling Guide card.
        public readonly bool Practice;

        public ItemSorted(bool correct, int attempt, bool showGuide, bool isTricky, string itemId = null,
            bool practice = false)
        {
            Correct = correct;
            Attempt = attempt;
            ShowGuide = showGuide;
            IsTricky = isTricky;
            ItemId = itemId;
            Practice = practice;
        }

        public bool FirstTryCorrect => Correct && Attempt == 1;
    }

    /// Published on the EventBus when an item disappears before it was sorted (D27).
    public readonly struct ItemMissed
    {
        public readonly string ItemId;
        public readonly bool IsTricky;
        /// A miss in the tutorial (D81): its sound plays; achievements ignore it.
        public readonly bool Practice;

        public ItemMissed(string itemId, bool isTricky, bool practice = false)
        {
            ItemId = itemId;
            IsTricky = isTricky;
            Practice = practice;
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

    /// Published on the EventBus when an item reaches its last seconds before it disappears (D27; once per item).
    public readonly struct ItemWarned { }

    /// Published when a skill check token appears on the field (D56), for its sound.
    public readonly struct SkillTokenAppeared { }

    /// Published when a skill check round's heads-up begins (D94, the beta's F2), before its needle moves: the warning
    /// sound. Raised by SkillCheckController and by BinFillController (a full or contaminated bin's check).
    public readonly struct SkillCheckRoundWarned { }

    /// Published when a skill check round ends (D56), for its sound.
    public readonly struct SkillCheckRoundEnded
    {
        public readonly bool Hit;
        /// 1-based hit count so far in this skill check (0 on a miss); drives rising hit pitch.
        public readonly int HitCount;
        public SkillCheckRoundEnded(bool hit, int hitCount = 0)
        {
            Hit = hit;
            HitCount = hitCount;
        }
    }

    /// Published when a skill check is over (D56), for its sound.
    public readonly struct SkillCheckFinished
    {
        public readonly int Hits;
        public readonly int Rounds;

        public SkillCheckFinished(int hits, int rounds)
        {
            Hits = hits;
            Rounds = rounds;
        }

        public bool AllHit => Hits >= Rounds;
    }

    /// Published when a mystery item appears (D52), for its sound.
    public readonly struct MysteryItemAppeared { }

    /// Published when a streak charges the Freeze power-up (D53), and when the player uses it, for their sounds.
    public readonly struct FreezeCharged { }
    public readonly struct FreezeUsed { }

    /// Published when the player catches a missed item and gives it a second chance (D54), for its sound.
    public readonly struct ItemRescued { }

    /// Published when the stray cat runs in for an item (D116), and when the player taps him in time, for their sounds.
    public readonly struct CatAppeared { }
    public readonly struct CatStopped { }

    /// Published when the tied bag lands (D117), at a tap that doesn't open it yet, and when it opens, for their sounds.
    public readonly struct BagLanded { }
    public readonly struct BagTapped { }
    public readonly struct BagOpened { }

    /// Published when Level 3's final rush begins, in a level or in its tutorial lesson (D119), for its sound.
    public readonly struct FinalRushStarted { }

    /// Published when the careless passer-by walks in (D120), lets go of an item, and when it hits the screen, for their sounds.
    public readonly struct PasserByAppeared { }
    public readonly struct ItemThrown { }
    public readonly struct ItemHitScreen { }

    /// Published when a bin becomes full (D64), for its sound.
    public readonly struct BinFilled
    {
        public readonly WasteCategory Category;
        public BinFilled(WasteCategory category) => Category = category;
    }

    /// Published when the player empties a full bin with its skill check (D64), for its sound.
    public readonly struct BinEmptied
    {
        public readonly WasteCategory Category;
        public BinEmptied(WasteCategory category) => Category = category;
    }

    /// Published when a wrong sort makes a bin contaminated (D89): it refuses drops until it is cleaned. For its sound and
    /// the tutorial's dirty-bin lesson.
    public readonly struct BinContaminated
    {
        public readonly WasteCategory Category;
        public BinContaminated(WasteCategory category) => Category = category;
    }

    /// Published when the player cleans a contaminated bin with its skill check (D89): its batch went to landfill. For its
    /// sound and the tutorial's cleaning lesson.
    public readonly struct BinCleaned
    {
        public readonly WasteCategory Category;
        public readonly int ItemsLost;
        public readonly int PointsLost;

        public BinCleaned(WasteCategory category, int itemsLost, int pointsLost)
        {
            Category = category;
            ItemsLost = itemsLost;
            PointsLost = pointsLost;
        }
    }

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
