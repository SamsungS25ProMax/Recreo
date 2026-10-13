using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Rules for Challenge mode (M3): one run against the clock with a few lives, all four bins.
    [CreateAssetMenu(menuName = "Recreo/Config/Challenge", fileName = "ChallengeConfig")]
    public class ChallengeConfig : ScriptableObject
    {
        [SerializeField, Min(1f)] float startSeconds = 60f;
        [Tooltip("Added to the clock for every item sorted right on the first try.")]
        [SerializeField, Min(0f)] float secondsPerFirstTry = 2f;
        [Tooltip("Points for an item sorted right on the first try. After a mistake the guide shows the bin, so the item earns nothing.")]
        [SerializeField, Min(0)] int pointsPerFirstTry = 10;
        [Tooltip("Wrong drops allowed before the run ends.")]
        [SerializeField, Min(1)] int lives = 3;
        [Tooltip("String table keys of the facts shown at the end of a run (one at random).")]
        [SerializeField] List<string> factKeys = new();

        public float StartSeconds => startSeconds;
        public float SecondsPerFirstTry => secondsPerFirstTry;
        public int PointsPerFirstTry => pointsPerFirstTry;
        public int Lives => lives;
        public IReadOnlyList<string> FactKeys => factKeys;
    }
}
