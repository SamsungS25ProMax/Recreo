using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Display order of the achievements on the Achievements screen. Names and descriptions live in the
    /// string tables (TextKeys.AchievementName / AchievementDescription); unlock rules live in AchievementTracker.
    [CreateAssetMenu(menuName = "Recreo/Config/Achievement Catalog", fileName = "AchievementCatalog")]
    public class AchievementCatalog : ScriptableObject
    {
        [SerializeField] List<string> ids = new();

        public IReadOnlyList<string> Ids => ids;
    }
}
