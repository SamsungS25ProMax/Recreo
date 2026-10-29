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
        [SerializeField, Min(1f)] float startLifetimeSeconds = 9f;
        [SerializeField, Min(1f)] float minLifetimeSeconds = 4f;
        [Tooltip("Lifetime lost at each step.")]
        [SerializeField, Min(0f)] float lifetimeStepSeconds = 0.5f;
        [Tooltip("Sorted items per step: every step adds one item on screen and shortens the lifetime.")]
        [SerializeField, Min(1)] int itemsPerStep = 5;
        [SerializeField, Min(0f)] float spawnDelaySeconds = 0.7f;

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
    }
}
