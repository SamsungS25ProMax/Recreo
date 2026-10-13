using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// The categories (bins) in play, the items to sort, the time limit, the real-life setting and the
    /// results fact for one level.
    [CreateAssetMenu(menuName = "Recreo/Level", fileName = "Level_")]
    public class LevelData : ScriptableObject
    {
        [SerializeField] int levelNumber = 1;
        [SerializeField] List<WasteCategory> categories = new();
        [SerializeField] List<WasteItemData> items = new();

        [Header("Timer")]
        [SerializeField, Min(1f)] float timeLimitSeconds = 60f;

        [Header("Real-life setting (M4)")]
        [Tooltip("String table key of the setting's name, shown under the level number.")]
        [SerializeField] string settingKey;
        [Tooltip("Background picture of the setting. Leave empty for the plain background.")]
        [SerializeField] Sprite background;

        [Header("Results fact")]
        [Tooltip("String table key of the fact shown on this level's results screen.")]
        [SerializeField] string factKey;
        [Tooltip("Where the fact comes from (for the report; not shown in the game).")]
        [SerializeField] string factSource;

        public int LevelNumber => levelNumber;
        public IReadOnlyList<WasteCategory> Categories => categories;
        public IReadOnlyList<WasteItemData> Items => items;
        public float TimeLimitSeconds => timeLimitSeconds;
        public string SettingKey => settingKey;
        public Sprite Background => background;
        public string FactKey => factKey;
        public string FactSource => factSource;
    }
}
