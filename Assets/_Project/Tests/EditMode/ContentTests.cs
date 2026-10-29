using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Recreo.Achievements;
using Recreo.Core;
using Recreo.Data;
using UnityEditor;

namespace Recreo.Tests
{
    /// Checks the real game content (string tables, items, levels, achievements, scenes) so a missing
    /// translation or a mislabelled level is caught before play testing.
    public class ContentTests
    {
        const string TablesFolder = "Assets/_Project/Data/Localization";
        const string ItemsFolder = "Assets/_Project/Data/Items";
        const string LevelsFolder = "Assets/_Project/Data/Levels";
        const string ConfigFolder = "Assets/_Project/Data/Config";

        static readonly string[] Languages = { "ms", "en" };

        static StringTable Table(string language) =>
            AssetDatabase.LoadAssetAtPath<StringTable>($"{TablesFolder}/StringTable_{language}.asset");

        static List<T> LoadAll<T>(string folder) where T : UnityEngine.Object =>
            AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();

        static void AssertKeyInBothTables(string key)
        {
            foreach (var language in Languages)
            {
                var map = Table(language).ToDictionary();
                Assert.IsTrue(map.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value),
                    $"'{key}' has no text in StringTable_{language}.");
            }
        }

        [Test]
        public void BothStringTablesExist()
        {
            foreach (var language in Languages)
            {
                Assert.IsNotNull(Table(language), $"StringTable_{language}.asset is missing.");
                Assert.AreEqual(language, Table(language).LanguageCode);
            }
        }

        [Test]
        public void StringTables_HaveNoDuplicateKeys()
        {
            foreach (var language in Languages)
            {
                var duplicates = Table(language).Entries.GroupBy(e => e.Key).Where(g => g.Count() > 1)
                    .Select(g => g.Key).ToList();
                CollectionAssert.IsEmpty(duplicates, $"Duplicate keys in StringTable_{language}.");
            }
        }

        [Test]
        public void StringTables_HaveTheSameKeysAndNoEmptyText()
        {
            var ms = Table("ms").ToDictionary();
            var en = Table("en").ToDictionary();

            CollectionAssert.IsEmpty(ms.Keys.Except(en.Keys).ToList(), "Keys only in the Malay table.");
            CollectionAssert.IsEmpty(en.Keys.Except(ms.Keys).ToList(), "Keys only in the English table.");
            CollectionAssert.IsEmpty(ms.Where(p => string.IsNullOrWhiteSpace(p.Value)).Select(p => p.Key).ToList(),
                "Empty Malay text.");
            CollectionAssert.IsEmpty(en.Where(p => string.IsNullOrWhiteSpace(p.Value)).Select(p => p.Key).ToList(),
                "Empty English text.");
        }

        [Test]
        public void EveryKeyUsedInCode_HasTextInBothLanguages()
        {
            var keys = typeof(TextKeys).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue());
            foreach (var key in keys) AssertKeyInBothTables(key);
        }

        [Test]
        public void EveryCategory_HasANameAndATeachingSentence()
        {
            foreach (WasteCategory category in Enum.GetValues(typeof(WasteCategory)))
            {
                AssertKeyInBothTables(TextKeys.CategoryName(category));
                AssertKeyInBothTables(TextKeys.CategoryReason(category));
            }
        }

        [Test]
        public void EveryItem_HasANameInBothLanguages_AndHintsExistInBoth()
        {
            var items = LoadAll<WasteItemData>(ItemsFolder);
            Assert.AreEqual(36, items.Count, "Expected the 36 items of the 11 Oct 2026 list.");

            var ms = Table("ms").ToDictionary();
            var en = Table("en").ToDictionary();
            foreach (var item in items)
            {
                AssertKeyInBothTables(TextKeys.ItemName(item));
                Assert.AreEqual(ms.ContainsKey(TextKeys.ItemHint(item)), en.ContainsKey(TextKeys.ItemHint(item)),
                    $"Hint for '{item.Id}' exists in only one language.");
            }
        }

        [Test]
        public void TrickyItems_AreTheTenLookAlikes()
        {
            var expected = new[]
            {
                "egg_tray", "milk_carton", "aluminium_tray", "greasy_pizza_box", "receipt", "paper_coffee_cup",
                "broken_mirror", "broken_ceramic_plate", "styrofoam_box", "chip_packet"
            };
            var tricky = LoadAll<WasteItemData>(ItemsFolder).Where(i => i.IsTricky).Select(i => i.Id);

            CollectionAssert.AreEquivalent(expected, tricky);
        }

        // Harder levels for adults (D18): a short Level 1, tighter times.
        [TestCase(1, 2, 6, 45f)]
        [TestCase(2, 3, 12, 60f)]
        [TestCase(3, 4, 18, 80f)]
        public void Levels_MatchTheDesign(int number, int bins, int items, float seconds)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);

            Assert.AreEqual(bins, level.Categories.Count, "bins");
            Assert.AreEqual(items, level.Items.Count, "items");
            Assert.AreEqual(seconds, level.TimeLimitSeconds, "time limit");
            foreach (var item in level.Items)
                CollectionAssert.Contains(level.Categories, item.Category, $"'{item.Id}' has no bin in Level {number}.");
            AssertKeyInBothTables(level.FactKey);
            Assert.IsFalse(string.IsNullOrWhiteSpace(level.FactSource), $"Level {number} fact has no source.");
            AssertKeyInBothTables(level.SettingKey);
            Assert.IsNotNull(level.Background, $"Level {number} has no setting picture.");
        }

        // Items on screen (D27): harder levels have more items at once and shorter lifetimes.
        [TestCase(1, 2, 10f)]
        [TestCase(2, 3, 8f)]
        [TestCase(3, 4, 6f)]
        public void Levels_SpawnSettingsGetHarder(int number, int maxOnScreen, float lifetime)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);

            Assert.AreEqual(maxOnScreen, level.MaxOnScreen, "items on screen");
            Assert.AreEqual(lifetime, level.ItemLifetimeSeconds, "item lifetime");
            Assert.Greater(level.ItemLifetimeSeconds, 2f, "An item must live longer than its 2-second warning.");
        }

        [Test]
        public void EveryItem_HasAPicture()
        {
            var missing = LoadAll<WasteItemData>(ItemsFolder).Where(i => i.Icon == null).Select(i => i.Id).ToList();
            CollectionAssert.IsEmpty(missing, "Items without a picture.");
        }

        [Test]
        public void EveryItem_IsInExactlyOneLevel()
        {
            var inLevels = LoadAll<LevelData>(LevelsFolder).SelectMany(l => l.Items).ToList();
            var items = LoadAll<WasteItemData>(ItemsFolder);

            CollectionAssert.AreEquivalent(items, inLevels);
        }

        [Test]
        public void ItemCatalog_HasEveryItemOnce_InLevelOrder()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<WasteItemCatalog>($"{ConfigFolder}/WasteItemCatalog.asset");
            Assert.IsNotNull(catalog, "WasteItemCatalog.asset is missing.");

            var inLevelOrder = LoadAll<LevelData>(LevelsFolder).OrderBy(l => l.LevelNumber).SelectMany(l => l.Items);
            CollectionAssert.AreEqual(inLevelOrder, catalog.Items);
        }

        [Test]
        public void ChallengeConfig_ExistsAndItsFactsHaveText()
        {
            var config = AssetDatabase.LoadAssetAtPath<ChallengeConfig>($"{ConfigFolder}/ChallengeConfig.asset");
            Assert.IsNotNull(config, "ChallengeConfig.asset is missing.");
            Assert.IsNotEmpty(config.FactKeys);
            foreach (var key in config.FactKeys) AssertKeyInBothTables(key);
        }

        [Test]
        public void RankConfig_StartsAtZero_GoesUp_AndEveryTitleHasText()
        {
            var ranks = AssetDatabase.LoadAssetAtPath<RankConfig>($"{ConfigFolder}/RankConfig.asset");
            Assert.IsNotNull(ranks, "RankConfig.asset is missing.");
            Assert.IsNotEmpty(ranks.Tiers);
            Assert.AreEqual(0, ranks.Tiers[0].minStars, "The first title must start at 0 stars.");
            for (var i = 1; i < ranks.Tiers.Count; i++)
                Assert.Greater(ranks.Tiers[i].minStars, ranks.Tiers[i - 1].minStars, "Titles must go up in stars.");
            foreach (var tier in ranks.Tiers) AssertKeyInBothTables(tier.titleKey);

            var levels = LoadAll<LevelData>(LevelsFolder);
            Assert.AreEqual(3 * levels.Count, ranks.MaxStars, "MaxStars must be 3 per Journey level.");
        }

        [Test]
        public void Achievements_CatalogMatchesTheRulesAndHasText()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AchievementCatalog>("Assets/_Project/Data/Config/AchievementCatalog.asset");
            Assert.IsNotNull(catalog);
            CollectionAssert.AreEquivalent(AchievementIds.All, catalog.Ids);

            foreach (var id in AchievementIds.All)
            {
                AssertKeyInBothTables(TextKeys.AchievementName(id));
                AssertKeyInBothTables(TextKeys.AchievementDescription(id));
            }
        }

        [Test]
        public void EveryLocalizedTextKeyInScenesAndPrefabs_HasTextInBothLanguages()
        {
            // LocalizedText is the only component with a field called "key" in these files.
            var direct = new Regex(@"^\s+key: (\S+)\s*$", RegexOptions.Multiline);
            var overridden = new Regex(@"propertyPath: key\s*\r?\n\s*value: (\S+)");
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*.unity")
                .Concat(Directory.GetFiles("Assets/_Project/Prefabs", "*.prefab", SearchOption.AllDirectories))
                .Concat(Directory.GetFiles("Assets/_Project/Resources", "*.prefab", SearchOption.AllDirectories));

            var keys = new HashSet<string>();
            foreach (var file in files)
            {
                var yaml = File.ReadAllText(file);
                foreach (Match m in direct.Matches(yaml)) keys.Add(m.Groups[1].Value);
                foreach (Match m in overridden.Matches(yaml)) keys.Add(m.Groups[1].Value);
            }

            Assert.IsNotEmpty(keys, "No LocalizedText keys found; the regex may be out of date.");
            foreach (var key in keys) AssertKeyInBothTables(key);
        }
    }
}
