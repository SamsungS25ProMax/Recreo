using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// The game's mechanics the tutorial teaches (D81). Every value must have at least one lesson in TutorialConfig
    /// (ContentTests checks it), so a new mechanic gets its lesson: add a value here, then a TutorialLesson asset.
    public enum TutorialMechanic
    {
        // New values go at the end: the lesson assets store the number (D89 added Contamination after Finish; D86 added
        // Walk, tapping the ground to walk there, and SpotCard, a place's card and its Enter button, both on the sky island).
        Drag, ItemName, WrongBin, Outline, Rescue, Scoring, SkillCheck, Freeze, Mystery, FullBin, Finish, Contamination,
        Walk, SpotCard, Cat, Bag, FinalRush, PasserBy
    }

    /// What the player must do to finish a lesson.
    public enum TutorialGoal
    {
        /// Press the bubble's Next button.
        Continue,
        /// Sort an item into its right bin.
        SortCorrect,
        /// Drop an item into a wrong bin.
        WrongDrop,
        /// Let an item run out of time (the start of its flight to its bin).
        Missed,
        /// Tap a missed item while it flies to its bin.
        Rescued,
        /// Finish a skill check from a token.
        SkillCheckDone,
        /// Press Freeze.
        FreezeUsed,
        /// Empty a full bin (hold it, then hit the check).
        BinEmptied,
        /// Tap the open door (the practice room's last lesson), or Enter on the tower door's card (the sky island, D86).
        Door,
        /// A wrong sort makes a bin contaminated (D89).
        BinContaminated,
        /// Clean a contaminated bin (hold it, then hit the check; D89).
        BinCleaned,
        /// Tap the ground and walk there (the sky island, D86).
        Walked,
        /// Tap the stray cat before he is off the screen (D116).
        CatStopped,
        /// Tap the tied bag until it opens (D117). The lesson's items are inside.
        BagOpened
    }

    /// What the tutorial's hand points at during a lesson.
    public enum TutorialPointer
    {
        None,
        /// The lesson's newest item on the field.
        Item,
        /// The lesson's newest item, then a drag towards Point Bin (repeats).
        DragItemToBin,
        /// The bin named by Point Bin.
        Bin,
        /// The HUD's score.
        Score,
        /// The HUD's Freeze button.
        FreezeButton,
        /// The skill check token.
        Token,
        /// The practice room's door, or the sky island's tower door (D86).
        Door,
        /// A spot on the ground to tap (the sky island's first lesson, D86).
        Floor,
        /// The stray cat, while he is out (D116).
        Cat,
        /// The tied bag (D117).
        Bag
    }

    /// One step of the tutorial (D81): its bubble text, which bins arrive, which items appear and how, any extra it
    /// sets up (a token, a ready Freeze, a full bin, the open door), what the hand points at, and what the player must
    /// do to go on. TutorialController reads it; the order is TutorialConfig's list. Text lives in the string tables.
    [CreateAssetMenu(menuName = "Recreo/Tutorial Lesson", fileName = "Lesson_")]
    public class TutorialLesson : ScriptableObject
    {
        [Tooltip("The mechanic this lesson teaches (ContentTests checks that every mechanic has a lesson).")]
        [SerializeField] TutorialMechanic mechanic;

        [Header("Bubble text (string table keys)")]
        [SerializeField] string titleKey;
        [SerializeField] string bodyKey;
        [Tooltip("Optional: shown instead of the body when the lesson starts again (its items are gone and the goal isn't met). Empty: the body again.")]
        [SerializeField] string retryKey;

        [Header("What appears")]
        [Tooltip("Bins that arrive at the start of this lesson (they pop up at the bottom; the others slide aside).")]
        [SerializeField] List<WasteCategory> addBins = new();
        [Tooltip("Items that appear for this lesson, in this order. Empty: none (the field keeps what it has).")]
        [SerializeField] List<WasteItemData> items = new();
        [Tooltip("Seconds each item lasts before it runs out (game time). 0 = no countdown (it waits for the player).")]
        [SerializeField, Min(0f)] float itemSeconds;
        [Tooltip("The first item is a mystery item (a silhouette until pointed at; D52).")]
        [SerializeField] bool mystery;
        [Tooltip("A skill check token appears (and comes back if it runs out before it is tapped; D56).")]
        [SerializeField] bool offerToken;
        [Tooltip("The Freeze button appears with a charge ready (D53).")]
        [SerializeField] bool chargeFreeze;
        [Tooltip("Fill Bin is made full at the start (D64).")]
        [SerializeField] bool fillsBin;
        [SerializeField] WasteCategory fillBin;
        [Tooltip("D89: Soil Bin gets this many steps of dirt at the start, out of the config's Contaminate After (one less = one wrong sort from contaminated; the same = contaminated). 0 = none.")]
        [SerializeField, Min(0)] int soilSteps;
        [SerializeField] WasteCategory soilBin;
        [Tooltip("The practice room's door opens (the last lesson).")]
        [SerializeField] bool opensDoor;
        [Tooltip("While an item from this lesson flies to its bin after running out, the game runs at the config's slow-motion speed, so there is time to tap it.")]
        [SerializeField] bool slowMissedFlight;

        [Header("Goal")]
        [SerializeField] TutorialGoal goal = TutorialGoal.SortCorrect;
        [Tooltip("How many times the goal must happen (e.g. 2 sorts).")]
        [SerializeField, Min(1)] int goalCount = 1;
        [Tooltip("The lesson also waits until none of its items is left on the field (e.g. press Freeze, then sort both).")]
        [SerializeField] bool clearField;
        [Tooltip("How many times the lesson starts again when its items are gone before the goal; after that it moves on anyway, so nobody gets stuck. 0 = no limit.")]
        [SerializeField, Min(0)] int maxTries = 3;

        [Header("Pointing hand")]
        [SerializeField] TutorialPointer pointer;
        [Tooltip("The bin the hand points at (Bin) or drags to (Drag Item To Bin).")]
        [SerializeField] WasteCategory pointBin;

        public TutorialMechanic Mechanic => mechanic;
        public string TitleKey => titleKey;
        public string BodyKey => bodyKey;
        public string RetryKey => retryKey;
        public IReadOnlyList<WasteCategory> AddBins => addBins;
        public IReadOnlyList<WasteItemData> Items => items;
        public float ItemSeconds => itemSeconds;
        public bool Mystery => mystery;
        public bool OfferToken => offerToken;
        public bool ChargeFreeze => chargeFreeze;
        public bool FillsBin => fillsBin;
        public WasteCategory FillBin => fillBin;
        public int SoilSteps => soilSteps;
        public WasteCategory SoilBin => soilBin;
        public bool OpensDoor => opensDoor;
        public bool SlowMissedFlight => slowMissedFlight;
        public TutorialGoal Goal => goal;
        public int GoalCount => goalCount;
        public bool ClearField => clearField;
        public int MaxTries => maxTries;
        public TutorialPointer Pointer => pointer;
        public WasteCategory PointBin => pointBin;

#if UNITY_EDITOR
        /// Editor only (Recreo → Tools → Tutorial): fills a lesson asset in one call.
        public void EditorSet(TutorialMechanic mechanic, string titleKey, string bodyKey, string retryKey,
            List<WasteCategory> addBins, List<WasteItemData> items, float itemSeconds, TutorialGoal goal, int goalCount,
            bool clearField, int maxTries, TutorialPointer pointer, WasteCategory pointBin, bool mystery = false,
            bool offerToken = false, bool chargeFreeze = false, bool fillsBin = false, WasteCategory fillBin = default,
            bool opensDoor = false, bool slowMissedFlight = false, int soilSteps = 0, WasteCategory soilBin = default)
        {
            this.soilSteps = soilSteps;
            this.soilBin = soilBin;
            this.mechanic = mechanic;
            this.titleKey = titleKey;
            this.bodyKey = bodyKey;
            this.retryKey = retryKey;
            this.addBins = addBins;
            this.items = items;
            this.itemSeconds = itemSeconds;
            this.goal = goal;
            this.goalCount = goalCount;
            this.clearField = clearField;
            this.maxTries = maxTries;
            this.pointer = pointer;
            this.pointBin = pointBin;
            this.mystery = mystery;
            this.offerToken = offerToken;
            this.chargeFreeze = chargeFreeze;
            this.fillsBin = fillsBin;
            this.fillBin = fillBin;
            this.opensDoor = opensDoor;
            this.slowMissedFlight = slowMissedFlight;
        }
#endif
    }
}
