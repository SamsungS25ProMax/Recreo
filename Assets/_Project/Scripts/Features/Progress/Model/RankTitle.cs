using Recreo.Data;

namespace Recreo.Progress
{
    /// Which rank title a star total earns (D38). The tiers in RankConfig go from the lowest to the highest title.
    public static class RankTitle
    {
        /// The position of the highest title the stars reach: 0 for the first title. A higher index is a higher rank.
        public static int Index(int stars, RankConfig config)
        {
            var index = 0;
            for (var i = 0; i < config.Tiers.Count; i++)
            {
                if (stars >= config.Tiers[i].minStars) index = i;
            }
            return index;
        }

        /// The string table key of the title the stars earn, e.g. "rank.smartSorter".
        public static string Key(int stars, RankConfig config) =>
            config.Tiers.Count == 0 ? string.Empty : config.Tiers[Index(stars, config)].titleKey;
    }
}
