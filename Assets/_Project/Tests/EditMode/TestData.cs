using System;
using System.Collections.Generic;
using Recreo.Achievements;
using Recreo.Core;
using Recreo.Data;
using Recreo.Leaderboard;
using Recreo.Progress;
using Recreo.RecyclingGuide;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Recreo.Tests
{
    /// Builds in-memory data assets through their serialized fields, the same way the Inspector does.
    public sealed class TestData
    {
        readonly List<Object> created = new();

        public WasteItemData Item(string id, WasteCategory category, bool isTricky = false)
        {
            var item = Track(ScriptableObject.CreateInstance<WasteItemData>());
            var so = new SerializedObject(item);
            so.FindProperty("id").stringValue = id;
            so.FindProperty("category").enumValueIndex = (int)category;
            so.FindProperty("isTricky").boolValue = isTricky;
            so.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }

        public LevelData Level(int levelNumber, WasteCategory[] categories, params WasteItemData[] items)
        {
            var level = Track(ScriptableObject.CreateInstance<LevelData>());
            var so = new SerializedObject(level);
            so.FindProperty("levelNumber").intValue = levelNumber;

            var categoryList = so.FindProperty("categories");
            categoryList.arraySize = categories.Length;
            for (var i = 0; i < categories.Length; i++)
                categoryList.GetArrayElementAtIndex(i).enumValueIndex = (int)categories[i];

            var itemList = so.FindProperty("items");
            itemList.arraySize = items.Length;
            for (var i = 0; i < items.Length; i++)
                itemList.GetArrayElementAtIndex(i).objectReferenceValue = items[i];

            so.ApplyModifiedPropertiesWithoutUndo();
            return level;
        }

        /// Uses the asset's defaults: 10 / 5 / 2 points, stars at 90 / 70 / 50 %, 1 bonus point per second.
        public ScoringConfig Scoring() => Track(ScriptableObject.CreateInstance<ScoringConfig>());

        /// Uses the asset's defaults: 60 s start, +2 s and 10 points per first-try sort, 3 lives.
        public ChallengeConfig Challenge() => Track(ScriptableObject.CreateInstance<ChallengeConfig>());

        /// Uses the asset's defaults: Rookie 0, Smart Sorter 3, Expert 6, Waste Warrior 9 stars; 9 stars at most.
        public RankConfig Ranks() => Track(ScriptableObject.CreateInstance<RankConfig>());

        public void DestroyAll()
        {
            foreach (var obj in created) Object.DestroyImmediate(obj);
            created.Clear();
        }

        T Track<T>(T obj) where T : Object
        {
            created.Add(obj);
            return obj;
        }
    }

    /// ILocalizationService backed by in-memory tables, for tests that need text.
    public sealed class FakeText : ILocalizationService
    {
        readonly Localizer localizer;

        public FakeText(Dictionary<string, string> current, Dictionary<string, string> fallback = null)
        {
            localizer = new Localizer(new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                { "ms", current },
                { "en", fallback ?? new Dictionary<string, string>() }
            }, "ms", "en");
        }

        public string Language => localizer.Language;
        public event Action LanguageChanged { add { } remove { } }
        public string Get(string key) => localizer.Get(key);
        public bool TryGet(string key, out string value) => localizer.TryGet(key, out value);
        public string Format(string key, params object[] args) => localizer.Format(key, args);
        public void SetLanguage(string language) => localizer.SetLanguage(language);
    }

    /// Achievement store that forgets everything when the test ends.
    public sealed class InMemoryAchievementStore : IAchievementStore
    {
        readonly HashSet<string> unlocked = new();

        public int UnlockedCount => unlocked.Count;
        public bool IsUnlocked(string id) => unlocked.Contains(id);
        public bool Unlock(string id) => unlocked.Add(id);
        public void ResetAll() => unlocked.Clear();
    }

    /// Personal-best store that forgets everything when the test ends.
    public sealed class InMemoryPersonalBestStore : IPersonalBestStore
    {
        readonly Dictionary<int, LevelBest> bests = new();

        public int SaveCount { get; private set; }
        public IReadOnlyDictionary<int, LevelBest> All => bests;

        public void Save(int levelNumber, LevelBest best)
        {
            bests[levelNumber] = best;
            SaveCount++;
        }

        public void ResetAll() => bests.Clear();
    }

    /// Recycling Guide store that forgets everything when the test ends.
    public sealed class InMemoryRecyclingGuideStore : IRecyclingGuideStore
    {
        readonly HashSet<string> unlocked = new();

        public bool IsUnlocked(string itemId) => unlocked.Contains(itemId);
        public bool Unlock(string itemId) => unlocked.Add(itemId);
        public void ResetAll() => unlocked.Clear();
    }

    /// Leaderboard store that forgets everything when the test ends.
    public sealed class InMemoryLeaderboardStore : ILeaderboardStore
    {
        List<LeaderboardEntry> saved = new();

        public int SaveCount { get; private set; }
        public IReadOnlyList<LeaderboardEntry> Load() => saved.ConvertAll(entry => entry.Copy());

        public void Save(IReadOnlyList<LeaderboardEntry> entries)
        {
            saved = new List<LeaderboardEntry>(entries);
            SaveCount++;
        }

        public void Clear() => saved.Clear();
    }

    /// Player profile (nickname, Journey finished) that forgets everything when the test ends.
    public sealed class InMemoryPlayerProfileStore : IPlayerProfileStore
    {
        public string Nickname { get; private set; } = string.Empty;
        public bool JourneyFinished { get; private set; }
        public void SetNickname(string nickname) => Nickname = NicknameRules.Clean(nickname);
        public void MarkJourneyFinished() => JourneyFinished = true;

        public void ResetAll()
        {
            Nickname = string.Empty;
            JourneyFinished = false;
        }
    }
}
