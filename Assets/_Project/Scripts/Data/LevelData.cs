using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// The categories (bins) in play, the items to sort, the time limit, how items appear on screen, the
    /// real-life setting and the results fact for one level.
    [CreateAssetMenu(menuName = "Recreo/Level", fileName = "Level_")]
    public class LevelData : ScriptableObject
    {
        [SerializeField] int levelNumber = 1;
        [SerializeField] List<WasteCategory> categories = new();
        [SerializeField] List<WasteItemData> items = new();

        [Header("Timer")]
        [SerializeField, Min(1f)] float timeLimitSeconds = 60f;

        [Header("Items on screen (D27)")]
        [Tooltip("How many items can be on screen at once.")]
        [SerializeField, Min(1)] int maxOnScreen = 2;
        [Tooltip("Seconds an item stays before it disappears (it blinks for the last 2 seconds).")]
        [SerializeField, Min(1f)] float itemLifetimeSeconds = 10f;
        [Tooltip("Gap between two items appearing.")]
        [SerializeField, Min(0f)] float spawnDelaySeconds = 0.8f;

        [Header("Skill check (D56)")]
        [Tooltip("How many skill check tokens appear in this level (0 = none). Only one is on screen at a time, and a level can't have more than its items minus one.")]
        [SerializeField, Range(0, 5)] int skillTokens = 1;
        [Tooltip("Tokens appear between these points of the level, as a share of its items sorted or missed (0.3 = after 30 %). With several tokens, each gets its own part of this window.")]
        [SerializeField, Range(0f, 1f)] float skillTokenFrom = 0.3f;
        [SerializeField, Range(0f, 1f)] float skillTokenTo = 0.7f;
        [Tooltip("Seconds a token stays before it disappears if nobody taps it (game time).")]
        [SerializeField, Range(1f, 15f)] float skillTokenSeconds = 5f;
        [Tooltip("D64: how many items fill a bin in this level, so it must be emptied (hold it, then a skill check). 0 = bins never fill (Level 1).")]
        [SerializeField, Range(0, 20)] int binCapacity;
        [Tooltip("D89: how many wrong sorts dropped on one bin make it contaminated (each one before that makes it a step dirtier). A contaminated bin refuses drops until it is cleaned (hold it, then a skill check), and cleaning loses the points of the items sorted into it since it was last emptied. 0 = off (Level 1).")]
        [SerializeField, Range(0, 10)] int contaminateAfter;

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
        public int MaxOnScreen => maxOnScreen;
        public float ItemLifetimeSeconds => itemLifetimeSeconds;
        public float SpawnDelaySeconds => spawnDelaySeconds;
        public int SkillTokens => skillTokens;
        public float SkillTokenFrom => skillTokenFrom;
        public float SkillTokenTo => skillTokenTo;
        public float SkillTokenSeconds => skillTokenSeconds;
        public int BinCapacity => binCapacity;
        public int ContaminateAfter => contaminateAfter;
        public string SettingKey => settingKey;
        public Sprite Background => background;
        public string FactKey => factKey;
        public string FactSource => factSource;
    }
}
