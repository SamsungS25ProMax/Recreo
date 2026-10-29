using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Rank titles (D38): the player's best stars on the three Journey levels, added up (0 to 9), give a title.
    /// Change the thresholds or titles here; the text for each title key is in the string tables.
    [CreateAssetMenu(menuName = "Recreo/Config/Ranks", fileName = "RankConfig")]
    public class RankConfig : ScriptableObject
    {
        [Serializable]
        public struct Tier
        {
            [Tooltip("Best stars needed (summed over the levels) for this title.")]
            [Min(0)] public int minStars;
            [Tooltip("String table key of the title, e.g. rank.smartSorter.")]
            public string titleKey;

            public Tier(int minStars, string titleKey)
            {
                this.minStars = minStars;
                this.titleKey = titleKey;
            }
        }

        [Tooltip("From the lowest title to the highest. The first must start at 0 stars.")]
        [SerializeField] List<Tier> tiers = new()
        {
            new Tier(0, "rank.rookie"),
            new Tier(3, "rank.smartSorter"),
            new Tier(6, "rank.expert"),
            new Tier(9, "rank.warrior")
        };
        [Tooltip("The most stars there are: 3 per Journey level.")]
        [SerializeField, Min(1)] int maxStars = 9;

        public IReadOnlyList<Tier> Tiers => tiers;
        public int MaxStars => maxStars;
    }
}
