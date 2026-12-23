using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Rules for Challenge mode (M3, D29): one run against the clock with a few lives, all four bins, items
    /// appearing around the screen faster and faster; since v1.4 a combo bonus and golden items (D40).
    [CreateAssetMenu(menuName = "Recreo/Config/Challenge", fileName = "ChallengeConfig")]
    public class ChallengeConfig : ScriptableObject
    {
        [SerializeField, Min(1f)] float startSeconds = 60f;
        [Tooltip("Added to the clock for every item sorted right on the first try.")]
        [SerializeField, Min(0f)] float secondsPerFirstTry = 2f;
        [Tooltip("Points for an item sorted right on the first try. After a mistake the guide shows the bin, so the item earns nothing.")]
        [SerializeField, Min(0)] int pointsPerFirstTry = 10;
        [Tooltip("Mistakes (wrong drops or missed items) allowed before the run ends.")]
        [SerializeField, Min(1)] int lives = 3;
        [Header("Items on screen (D29)")]
        [SerializeField, Min(1)] int startMaxOnScreen = 2;
        [SerializeField, Min(1)] int maxOnScreenCap = 5;
        [Tooltip("The first items' lifetime. 11 s since D94 (12 Dec 2026, a slower start after the beta; was 9 s).")]
        [SerializeField, Min(1f)] float startLifetimeSeconds = 11f;
        [SerializeField, Min(1f)] float minLifetimeSeconds = 4f;
        [Tooltip("Lifetime lost at each step.")]
        [SerializeField, Min(0f)] float lifetimeStepSeconds = 0.5f;
        [Tooltip("Sorted items per step: every step adds one item on screen and shortens the lifetime.")]
        [SerializeField, Min(1)] int itemsPerStep = 5;
        [Tooltip("Seconds between new items. 1.2 s since D94 (12 Dec 2026; was 0.7 s).")]
        [SerializeField, Min(0f)] float spawnDelaySeconds = 1.2f;

        [Header("Combo (D40)")]
        [Tooltip("First-try sorts in a row before the combo starts. The next first-try sorts score Combo Points.")]
        [SerializeField, Min(1)] int comboAfterFirstTries = 5;
        [Tooltip("Points for a first-try sort while the combo is on (instead of Points Per First Try).")]
        [SerializeField, Min(0)] int comboPoints = 15;

        [Header("Golden item (D40)")]
        [Tooltip("Items sorted in this run before a golden item can appear.")]
        [SerializeField, Min(0)] int goldenAfterSorts = 5;
        [Tooltip("Chance that a new item is golden: 1 in this many (12 = about 8 %).")]
        [SerializeField, Min(1)] int goldenOneIn = 12;
        [Tooltip("A golden item sorted right on the first try multiplies its points by this.")]
        [SerializeField, Min(1)] int goldenPointsMultiplier = 2;
        [Tooltip("Seconds added for a golden item sorted right on the first try (instead of Seconds Per First Try).")]
        [SerializeField, Min(0f)] float goldenSeconds = 3f;
        [Tooltip("A golden item lasts this share of a normal item's lifetime: it's rare, so its timer drains faster.")]
        [SerializeField, Range(0.2f, 1f)] float goldenLifetimeFactor = 0.6f;
        [Tooltip("D64: how many items fill a bin in Challenge, so it must be emptied (hold it, then a skill check). 0 = bins never fill.")]
        [SerializeField, Range(0, 20)] int binCapacity = 8;

        [Header("Skill check: when tokens appear (D56)")]
        [Tooltip("Tokens can appear once this many items have been sorted in the run.")]
        [SerializeField, Min(0)] int skillAfterSorts = 8;
        [Tooltip("After that, each correct sort has a 1-in-this chance of bringing a token. 0 = never.")]
        [SerializeField, Min(0)] int skillOneIn = 4;
        [Tooltip("At least this many seconds (game time) between two tokens.")]
        [SerializeField, Min(0f)] float skillCooldownSeconds = 20f;
        [Tooltip("At most this many tokens in one run. 0 = no limit.")]
        [SerializeField, Min(0)] int skillMaxPerRun = 0;
        [Tooltip("Seconds a token stays before it disappears if nobody taps it (game time).")]
        [SerializeField, Range(1f, 15f)] float skillTokenSeconds = 5f;

        [Header("Skill check reward (D56)")]
        [Tooltip("The points multiplier for 0, 1, 2, 3, 4, 5 hits (one value per number of hits; more hits than values use the last one). 1 = no reward.")]
        [SerializeField] float[] skillMultipliers = { 1f, 1.2f, 1.4f, 1.6f, 1.8f, 2f };
        [Tooltip("How many of the next sorts that earn points are multiplied.")]
        [SerializeField, Min(0)] int skillMultiplierSorts = 5;
        [Tooltip("Seconds added to the clock for each hit.")]
        [SerializeField, Min(0f)] float skillSecondsPerHit = 1f;

        [Header("Mystery item (D52)")]
        [Tooltip("Mystery items can appear once this many items have been sorted in the run.")]
        [SerializeField, Min(0)] int mysteryAfterSorts = 5;
        [Tooltip("A new item that isn't golden has a 1-in-this chance of being a mystery item (never two at once). 0 = never.")]
        [SerializeField, Min(0)] int mysteryOneIn = 8;
        [Tooltip("Extra seconds for a mystery item sorted right on the first try.")]
        [SerializeField, Min(0f)] float mysteryBonusSeconds = 1f;

        [Header("Obstacles (D120): the cat, the tied bag or the passer-by, one at a time")]
        [Tooltip("Seconds without an obstacle before the first one, and between two at the start of the run.")]
        [SerializeField, Min(1f)] float obstacleGapSeconds = 15f;
        [Tooltip("The gap gets this much shorter at each step (Items Per Step).")]
        [SerializeField, Min(0f)] float obstacleGapStepSeconds = 1.5f;
        [Tooltip("The gap never gets shorter than this.")]
        [SerializeField, Min(1f)] float obstacleMinGapSeconds = 6f;
        [Tooltip("Items in a tied bag.")]
        [SerializeField, Range(1, 6)] int obstacleBagItems = 2;
        [Tooltip("Items the passer-by throws each time (D124).")]
        [SerializeField, Range(1, 3)] int obstaclePasserItems = 2;

        [Header("Rescue (D54)")]
        [Tooltip("A rescued item sorted right without a mistake earns this share of the first-try points (no extra time, no combo), and its life is kept.")]
        [SerializeField, Range(0f, 1f)] float rescuePointsFactor = 0.5f;

        [Header("End of run")]
        [Tooltip("String table keys of the facts shown at the end of a run (one at random).")]
        [SerializeField] List<string> factKeys = new();

        public float StartSeconds => startSeconds;
        public float SecondsPerFirstTry => secondsPerFirstTry;
        public int PointsPerFirstTry => pointsPerFirstTry;
        public int Lives => lives;
        public IReadOnlyList<string> FactKeys => factKeys;
        public int StartMaxOnScreen => startMaxOnScreen;
        public int MaxOnScreenCap => maxOnScreenCap;
        public float StartLifetimeSeconds => startLifetimeSeconds;
        public float MinLifetimeSeconds => minLifetimeSeconds;
        public float LifetimeStepSeconds => lifetimeStepSeconds;
        public int ItemsPerStep => itemsPerStep;
        public float SpawnDelaySeconds => spawnDelaySeconds;
        public int ComboAfterFirstTries => comboAfterFirstTries;
        public int ComboPoints => comboPoints;
        public int GoldenAfterSorts => goldenAfterSorts;
        public int GoldenOneIn => goldenOneIn;
        public int GoldenPointsMultiplier => goldenPointsMultiplier;
        public float GoldenSeconds => goldenSeconds;
        public float GoldenLifetimeFactor => goldenLifetimeFactor;
        public int BinCapacity => binCapacity;
        public int SkillAfterSorts => skillAfterSorts;
        public int SkillOneIn => skillOneIn;
        public float SkillCooldownSeconds => skillCooldownSeconds;
        public int SkillMaxPerRun => skillMaxPerRun;
        public float SkillTokenSeconds => skillTokenSeconds;
        public IReadOnlyList<float> SkillMultipliers => skillMultipliers;
        public int SkillMultiplierSorts => skillMultiplierSorts;
        public float SkillSecondsPerHit => skillSecondsPerHit;
        public int MysteryAfterSorts => mysteryAfterSorts;
        public int MysteryOneIn => mysteryOneIn;
        public float MysteryBonusSeconds => mysteryBonusSeconds;
        public float ObstacleGapSeconds => obstacleGapSeconds;
        public float ObstacleGapStepSeconds => obstacleGapStepSeconds;
        public float ObstacleMinGapSeconds => obstacleMinGapSeconds;
        public int ObstacleBagItems => obstacleBagItems;
        public int ObstaclePasserItems => obstaclePasserItems;
        public float RescuePointsFactor => rescuePointsFactor;
    }
}
