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

        static PlayFieldConfig PlayField() =>
            AssetDatabase.LoadAssetAtPath<PlayFieldConfig>($"{ConfigFolder}/PlayFieldConfig.asset");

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

        // D72 (23 Nov 2026): the Recycling Guide's pop-up shows every item's description; the developer's note is
        // optional but must not exist in one language only; a locked card shows the "?" key.
        [Test]
        public void EveryItem_HasADescription_AndNotesExistInBoth()
        {
            var ms = Table("ms").ToDictionary();
            var en = Table("en").ToDictionary();
            foreach (var item in LoadAll<WasteItemData>(ItemsFolder))
            {
                AssertKeyInBothTables(TextKeys.ItemDescription(item));
                Assert.AreEqual(ms.ContainsKey(TextKeys.ItemNote(item)), en.ContainsKey(TextKeys.ItemNote(item)),
                    $"The note for '{item.Id}' exists in only one language.");
            }
            AssertKeyInBothTables(TextKeys.GuideLockedName);
        }

        [Test]
        public void TrickyItems_AreTheTenLookAlikes()
        {
            var expected = new[]
            {
                "egg_tray", "plastic_milk_bottle", "aluminium_tray", "greasy_pizza_box", "fruit_tray",
                "used_paper_towel", "paper_coffee_cup", "dirty_food_container", "styrofoam_box", "plastic_cutlery"
            };
            var tricky = LoadAll<WasteItemData>(ItemsFolder).Where(i => i.IsTricky).Select(i => i.Id);

            CollectionAssert.AreEquivalent(expected, tricky);
        }

        // Harder levels for adults (D18): a short Level 1, tighter times. D94 (12 Dec 2026, the beta's F2: "the game is
        // too fast-paced"): every clock 15 s longer (was 45 / 60 / 80 s). D118 (22 Dec 2026, "right now it's too short"): more items (was
        // 6 / 12 / 18) and longer clocks (was 60 / 75 / 95 s).
        [TestCase(1, 2, 12, 90f)]
        [TestCase(2, 3, 20, 120f)]
        [TestCase(3, 4, 28, 160f)]
        public void Levels_MatchTheDesign(int number, int bins, int items, float seconds)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);

            Assert.AreEqual(bins, level.Categories.Count, "bins");
            Assert.AreEqual(items, level.Items.Count, "items");
            CollectionAssert.AllItemsAreUnique(level.Items, "An item comes twice in one level.");
            Assert.AreEqual(seconds, level.TimeLimitSeconds, "time limit");
            foreach (var item in level.Items)
                CollectionAssert.Contains(level.Categories, item.Category, $"'{item.Id}' has no bin in Level {number}.");
            AssertKeyInBothTables(level.FactKey);
            Assert.IsFalse(string.IsNullOrWhiteSpace(level.FactSource), $"Level {number} fact has no source.");
            AssertKeyInBothTables(level.SettingKey);
            Assert.IsNotNull(level.Background, $"Level {number} has no setting picture.");
        }

        // The skill check tokens (D56): a count the level can hold, a window inside the level, a sensible life.
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Levels_SkillCheckSettingsWork(int number)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);

            Assert.That(level.SkillTokens, Is.InRange(0, level.Items.Count - 1), $"Level {number} token count");
            Assert.That(level.SkillTokenFrom, Is.InRange(0f, 1f));
            Assert.That(level.SkillTokenTo, Is.InRange(0f, 1f));
            Assert.Less(level.SkillTokenFrom, level.SkillTokenTo, $"Level {number} token window");
            Assert.GreaterOrEqual(level.SkillTokenSeconds, 1f);
        }

        // Items on screen (D27): harder levels have more items at once and shorter lifetimes. D94 (12 Dec 2026, the
        // beta's F2): the gentle pace, items 3 s longer (was 10 / 8 / 6 s) and 1.5 s apart (was 0.8 / 0.7 / 0.6 s).
        // D118: these are the values a level ends with; it starts with fewer items, each staying 3 s longer.
        [TestCase(1, 2, 13f, 1)]
        [TestCase(2, 3, 11f, 2)]
        [TestCase(3, 4, 9f, 2)]
        public void Levels_SpawnSettingsGetHarder(int number, int maxOnScreen, float lifetime, int startMaxOnScreen)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);

            Assert.AreEqual(maxOnScreen, level.MaxOnScreen, "items on screen");
            Assert.AreEqual(lifetime, level.ItemLifetimeSeconds, "item lifetime");
            Assert.AreEqual(startMaxOnScreen, level.StartMaxOnScreen, "items on screen at the start");
            Assert.AreEqual(lifetime + 3f, level.StartLifetimeSeconds, "item lifetime at the start");
            Assert.AreEqual(number == 3 ? 8 : 0, level.RushItems, "final rush (D119)");
            Assert.AreEqual(1.5f, level.SpawnDelaySeconds, 1e-4f, "gap between two items appearing (D94)");
            Assert.Greater(level.ItemLifetimeSeconds, PlayField().WarningSeconds,
                "An item must live longer than its warning time (PlayFieldConfig).");
        }

        [Test]
        public void EveryItem_HasAPicture()
        {
            var missing = LoadAll<WasteItemData>(ItemsFolder).Where(i => i.Icon == null).Select(i => i.Id).ToList();
            CollectionAssert.IsEmpty(missing, "Items without a picture.");
        }

        [Test]
        public void EveryItem_HasA3DModel()
        {
            var missing = LoadAll<WasteItemData>(ItemsFolder).Where(i => i.Model == null).Select(i => i.Id).ToList();
            CollectionAssert.IsEmpty(missing, "Items without a 3D model (D48).");
        }

        [Test]
        public void EveryBin_HasA3DModelAndAPicture()
        {
            var catalog = LoadAll<CategoryCatalog>(ConfigFolder).Single();
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
            {
                var entry = catalog.Get(category);
                Assert.IsNotNull(entry.BinModel, $"{category} has no 3D bin.");
                Assert.IsNotNull(entry.BinPicture, $"{category} has no bin picture.");
            }
        }

        // Bins v3 (10 Nov 2026): each bin has a dirty and a full model (D64 shows them as it fills), each with the lid
        // hinge the game opens, and a logo: an image on the label, kept next to the models so it can be swapped.
        [Test]
        public void EveryBin_HasItsDirtyAndFullModels_AndALogo()
        {
            var catalog = LoadAll<CategoryCatalog>(ConfigFolder).Single();
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
            {
                var entry = catalog.Get(category);
                foreach (var model in new[] { entry.BinModel, entry.BinModelDirty, entry.BinModelFull })
                {
                    Assert.IsNotNull(model, $"{category} is missing a bin model (clean, dirty or full).");
                    var parts = model.GetComponentsInChildren<UnityEngine.Transform>(true);
                    Assert.IsTrue(parts.Any(t => t.name.EndsWith("_LidHinge")), $"{model.name} has no LidHinge (the lid couldn't open).");
                    var logo = model.GetComponentsInChildren<UnityEngine.Renderer>(true).FirstOrDefault(r => r.name.EndsWith("_Logo"));
                    Assert.IsNotNull(logo, $"{model.name} has no logo on its label.");
                    Assert.IsNotNull(logo.sharedMaterial.mainTexture, $"{model.name}'s logo has no image (BinLabel_*.png next to the model).");
                }
            }
        }

        // 13 Nov 2026: the still pictures of the bins (How to Play cards, the menu without 3D) are made by Recreo →
        // Tools → Render bin still pictures, which overwrites the PNG behind each category's Bin Picture.
        [Test]
        public void EveryBin_HasAStillPicture_TheToolCanRenderAgain()
        {
            var catalog = LoadAll<CategoryCatalog>(ConfigFolder).Single();
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
            {
                var picture = catalog.Get(category).BinPicture;
                Assert.IsNotNull(picture, $"{category} has no Bin Picture.");
                StringAssert.EndsWith(".png", UnityEditor.AssetDatabase.GetAssetPath(picture), $"{category}'s Bin Picture is not a PNG file.");
                Assert.AreEqual(512, picture.texture.width, $"{category}'s still picture is not 512 wide.");
                Assert.AreEqual(512, picture.texture.height, $"{category}'s still picture is not 512 high.");
            }
        }

        // D88 (2 Dec 2026): the bin's name and picture are on the label printed on the 3D bin itself, in two looks the
        // Configuration swaps (PlayFieldConfig → Bin Label Style). The UI sticker and name tag of D67 are gone.
        [Test]
        public void TheBinLabels_AreOnThe3DBins_InTwoLooks()
        {
            var catalog = LoadAll<CategoryCatalog>(ConfigFolder).Single();
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
            {
                var entry = catalog.Get(category);
                var marker = entry.BinLabel(BinLabelStyle.MarkerSticker);
                var stencil = entry.BinLabel(BinLabelStyle.StencilSpray);
                Assert.IsNotNull(marker, $"{category} has no Bin Label Marker (CategoryCatalog).");
                Assert.IsNotNull(stencil, $"{category} has no Bin Label Stencil (CategoryCatalog).");
                StringAssert.StartsWith("Assets/_Project/Art/Models/Bins/BinLabel_", AssetDatabase.GetAssetPath(marker));
                Assert.AreEqual(marker.name + "_Stencil", stencil.name, $"{category}'s two label pictures don't belong together.");
                foreach (var picture in new[] { marker, stencil })
                {
                    Assert.AreEqual(640, picture.width, $"{picture.name} is not 640 wide (the label's shape).");
                    Assert.AreEqual(880, picture.height, $"{picture.name} is not 880 high (the label's shape).");
                }
                // The model's own label is the Marker picture, so Edit Mode and the menu town show the default look.
                foreach (var model in new[] { entry.BinModel, entry.BinModelDirty, entry.BinModelFull })
                {
                    if (model == null) continue;
                    var logo = model.GetComponentsInChildren<UnityEngine.Renderer>(true).FirstOrDefault(r => r.name.EndsWith("_Logo"));
                    Assert.IsNotNull(logo, $"{model.name} has no label face (_Logo).");
                    Assert.AreSame(marker, logo.sharedMaterial.mainTexture, $"{model.name}'s label is not {marker.name}.");
                }
            }

            var look = LoadAll<PlayFieldConfig>(ConfigFolder).Single();
            Assert.AreEqual(BinLabelStyle.MarkerSticker, look.BinLabelStyle, "the Marker Sticker is the default look");

            var bin = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_Bin.prefab");
            var names = bin.GetComponentsInChildren<UnityEngine.Transform>(true).Select(t => t.name).ToList();
            CollectionAssert.DoesNotContain(names, "Logo", "UI_Bin still has the D67 sticker (Body/Logo).");
            CollectionAssert.DoesNotContain(names, "NameTag", "UI_Bin still has the name tag.");
        }

        // D92 (10 Dec 2026, beta feedback F5): the bin's name in the game's language on a torn paper strip under the lid,
        // a child of the 3D bin's picture (Body/Model/NameChip), filled in by BinView.Setup; it catches no taps, so drops
        // and holds still reach the bin. Made by Recreo → Tools → Build bin name chips. Settings → Bin names hides it, so
        // the switch must be wired in the MainMenu scene's Settings screen (SettingsView's Awake needs it).
        [Test]
        public void TheBinNameChips_AreUnderTheLid_AndWired()
        {
            const string hint = " Run Recreo → Tools → Build bin name chips (UI_Bin prefab, Gameplay and Challenge).";
            var bin = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_Bin.prefab");
            var view = new SerializedObject(bin.GetComponentInChildren<Gameplay.BinView>(true));
            // (this test assembly doesn't reference uGUI or TextMeshPro, so their fields are read as serialized properties)
            var model = view.FindProperty("model").objectReferenceValue as UnityEngine.Component;
            Assert.IsNotNull(model, "UI_Bin → BinView → Model is empty.");
            var chip = model.transform.Find("NameChip");
            Assert.IsNotNull(chip, "UI_Bin has no Body/Model/NameChip." + hint);
            var text = view.FindProperty("nameChip").objectReferenceValue as UnityEngine.Component;
            Assert.IsNotNull(text, "UI_Bin → BinView → Name Chip is empty." + hint);
            Assert.AreSame(chip, text.transform.parent, "BinView → Name Chip is not the NameChip's text.");
            Assert.IsFalse(new SerializedObject(text).FindProperty("m_RaycastTarget").boolValue, "The chip's text must not catch drops.");
            var card = chip.GetComponents<UnityEngine.Component>().FirstOrDefault(c => c.GetType().Name == "Image");
            Assert.IsNotNull(card, "The NameChip has no Image (its paper).");
            var cardSo = new SerializedObject(card);
            Assert.IsFalse(cardSo.FindProperty("m_RaycastTarget").boolValue, "The chip's paper must not catch drops.");
            Assert.AreEqual("Assets/_Project/Art/UI/Paper_Strip_Thin.png", AssetDatabase.GetAssetPath(cardSo.FindProperty("m_Sprite").objectReferenceValue),
                "The NameChip's picture is not the paper strip." + hint);
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
                AssertKeyInBothTables(TextKeys.CategoryName(category));

            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            StringAssert.IsMatch(@"\n  binNamesToggle: \{fileID: [1-9]\d*\}", yaml, "Settings → Bin names isn't wired (SettingsView → Bin Names Toggle).");
            AssertKeyInBothTables("settings.binNames");
        }

        // D105 (22 Dec 2026): Settings' graphics quality and 60 fps.
        [Test]
        public void Settings_HasGraphicsQualityAndSixtyFps()
        {
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            StringAssert.IsMatch(@"\n  graphicsButtons:(\n  - \{fileID: [1-9]\d*\}){3}\n  graphicsLabels:(\n  - \{fileID: [1-9]\d*\}){3}\n  sixtyFpsToggle: \{fileID: [1-9]\d*\}", yaml,
                "Settings → Graphics isn't wired (Recreo → Tools → Graphics quality → Build the Settings controls).");
            foreach (var key in new[] { "settings.graphics", "settings.graphics.low", "settings.graphics.medium", "settings.graphics.high", "settings.sixtyFps" })
                AssertKeyInBothTables(key);
        }

        // Fix of 3 Dec 2026 (the developer: the label text was too pixelated): the label pictures have mipmaps so
        // their thin strokes shrink cleanly, and with Crisp Bin Labels on the Recreo toon shaders mark the label so
        // PixelSample draws it smoothly while the rest of the bin keeps its blocks.
        [Test]
        public void TheBinLabels_StayReadable_InThePixelLook()
        {
            Assert.IsTrue(PlayField().CrispBinLabels, "Crisp Bin Labels is on by default (PlayFieldConfig).");

            var catalog = LoadAll<CategoryCatalog>(ConfigFolder).Single();
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
            {
                var entry = catalog.Get(category);
                foreach (var picture in new[] { entry.BinLabel(BinLabelStyle.MarkerSticker), entry.BinLabel(BinLabelStyle.StencilSpray) })
                {
                    if (picture == null) continue; // TheBinLabels_AreOnThe3DBins_InTwoLooks reports a missing one.
                    var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(picture)) as TextureImporter;
                    Assert.IsNotNull(importer, $"{picture.name} has no texture importer.");
                    Assert.IsTrue(importer.mipmapEnabled, $"{picture.name} has no mipmaps (its text breaks up when the bin is drawn small).");
                    Assert.AreEqual(UnityEngine.FilterMode.Trilinear, importer.filterMode, $"{picture.name} is not Trilinear.");
                }
            }

            foreach (var file in new[] { "Toon", "ToonCelInk", "ToonPixelCel" })
            {
                var shader = AssetDatabase.LoadAssetAtPath<UnityEngine.Shader>($"Assets/_Project/Art/Shaders/{file}.shader");
                Assert.IsNotNull(shader, $"{file}.shader is missing.");
                Assert.GreaterOrEqual(shader.FindPropertyIndex("_RecreoCrisp"), 0, $"{file}.shader can't mark a crisp label (_RecreoCrisp).");
            }
            StringAssert.Contains("250.0 / 255.0", File.ReadAllText("Assets/_Project/Art/Shaders/PixelSample.shader"),
                "PixelSample doesn't look for the crisp label's mark.");
        }

        [Test]
        public void EveryItem_IsInALevel()
        {
            var inLevels = LoadAll<LevelData>(LevelsFolder).SelectMany(l => l.Items).Distinct().ToList();
            var items = LoadAll<WasteItemData>(ItemsFolder);

            CollectionAssert.AreEquivalent(items, inLevels);
        }

        [Test]
        public void ItemCatalog_HasEveryItemOnce()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<WasteItemCatalog>($"{ConfigFolder}/WasteItemCatalog.asset");
            Assert.IsNotNull(catalog, "WasteItemCatalog.asset is missing.");

            CollectionAssert.AreEquivalent(LoadAll<WasteItemData>(ItemsFolder), catalog.Items);
        }

        // The Configuration values (PlayFieldConfig) can be changed by hand; these catch a value that would break the game.
        [Test]
        public void PlayFieldConfig_Exists_AndItsValuesWork()
        {
            var look = PlayField();
            Assert.IsNotNull(look, "PlayFieldConfig.asset is missing.");
            Assert.Greater(look.ItemSize, 0f, "item size");
            Assert.GreaterOrEqual(look.ModelOverhang, 0f, "model overhang");
            Assert.GreaterOrEqual(look.ItemTextureSize, 64, "item texture size");
            Assert.GreaterOrEqual(look.ItemPadding, 1f, "item padding below 1 lets a spinning item leave its picture");
            Assert.Greater(look.BinSize.x, 0f, "bin width");
            Assert.Greater(look.BinSize.y, 0f, "bin height");
            Assert.GreaterOrEqual(look.BinTextureSize.x, 64, "bin texture width");
            Assert.IsTrue(look.WhiteUntil >= look.YellowAt && look.YellowAt >= look.OrangeAt && look.OrangeAt >= look.RedAt,
                "The outline's colour shares must go down: white until ≥ yellow ≥ orange ≥ red.");
            Assert.GreaterOrEqual(look.LidHoldSeconds, look.LidSeconds, "the lid should finish opening before it closes after a drop");
            Assert.GreaterOrEqual(UnityEngine.LayerMask.NameToLayer(look.LayerName), 0, $"there is no '{look.LayerName}' layer");
        }

        // The visual effects (D58) can also be changed by hand in the Configuration window.
        [Test]
        public void VisualEffectsConfig_Exists_HasTheToonShader_AndTheShadowsAreWired()
        {
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>($"{ConfigFolder}/VisualEffectsConfig.asset");
            Assert.IsNotNull(effects, "VisualEffectsConfig.asset is missing.");
            Assert.IsNotNull(effects.ToonShader, "VisualEffectsConfig has no toon shader: toon shading would silently stay off.");
            Assert.AreEqual("Recreo/3D/Toon", effects.ToonShader.name);
            Assert.GreaterOrEqual(effects.ToonBands, 2, "toon bands");
            Assert.GreaterOrEqual(effects.PictureScale, 1f, "picture scale");

            var look = PlayField();
            Assert.LessOrEqual(look.ItemTextureSize * effects.PictureScale, 2048f, "an item picture this big is clamped to 2048");
            Assert.LessOrEqual(look.BinTextureSize.y * effects.PictureScale, 2048f, "a bin picture this big is clamped to 2048");

            foreach (var path in new[] { "Assets/_Project/Prefabs/UI/UI_ItemCard.prefab", "Assets/_Project/Prefabs/UI/UI_Bin.prefab" })
            {
                var prefab = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
                Assert.IsNotNull(prefab, path);
                var shadow = prefab.GetComponentInChildren<Gameplay.ModelShadowView>(true);
                Assert.IsNotNull(shadow, $"{path} has no Body/Shadow (ModelShadowView).");
                var so = new SerializedObject(shadow);
                Assert.IsNotNull(so.FindProperty("source").objectReferenceValue, $"{path}: the shadow has no source RawImage.");
                Assert.IsNotNull(so.FindProperty("shadowMaterial").objectReferenceValue, $"{path}: the shadow has no material.");
            }
        }

        // The menu look (D59): the config, the Systems service, and every menu scene set up by Recreo → Tools → Apply
        // menu look to open scene. Checked in the scene files, so no scene has to be opened.
        [Test]
        public void MenuLook_ConfigServiceAndEveryMenuSceneAreSetUp()
        {
            var look = AssetDatabase.LoadAssetAtPath<UiLookConfig>($"{ConfigFolder}/UiLookConfig.asset");
            Assert.IsNotNull(look, "UiLookConfig.asset is missing.");
            Assert.IsNotNull(new SerializedObject(look).FindProperty("postProfile").objectReferenceValue,
                "UiLookConfig has no post-processing profile.");

            var systems = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Resources/Systems.prefab");
            var installer = systems.GetComponentInChildren<Systems.SystemsInstaller>(true);
            Assert.IsNotNull(new SerializedObject(installer).FindProperty("uiLook").objectReferenceValue,
                "Systems.prefab → SystemsInstaller → Ui Look is empty: the menus would show no effects.");

            static string Guid(string script) =>
                AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets($"t:MonoScript {script}")
                    .Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith($"/{script}.cs")));
            var post = Guid("MenuPostView");
            var backdrop = Guid("BackdropView");
            foreach (var scene in new[] { "MainMenu" }) // every menu screen is in MainMenu since D70 and D115
            {
                var yaml = File.ReadAllText($"Assets/_Project/Scenes/{scene}.unity");
                StringAssert.Contains(post, yaml, $"{scene} has no MenuPostView on its camera.");
                StringAssert.Contains(backdrop, yaml, $"{scene} has no Backdrop.");
                // Only Canvas blocks (class 223): a Light also has an m_RenderMode.
                var canvasModes = Regex.Matches(yaml, @"--- !u!223 &\d+\r?\nCanvas:(?:\r?\n(?!---).*)*?\r?\n  m_RenderMode: (\d)")
                    .Cast<Match>().Select(m => m.Groups[1].Value).ToList();
                Assert.IsNotEmpty(canvasModes, $"{scene}: no canvas found; the pattern may be out of date.");
                Assert.IsTrue(canvasModes.All(mode => mode == "1"),
                    $"{scene} still has a canvas that isn't drawn by its camera (Screen Space – Camera), so post-processing can't reach it.");
            }

            var menu = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            Assert.AreEqual(4, Regex.Matches(menu, Guid("MenuBinView")).Count, "The main menu needs its four MenuBinViews.");
        }

        // D60: the toon style dropdown's list.
        [Test]
        public void ToonStyles_EveryTemplateUsesAWorkingShader_AndThePickIsInTheList()
        {
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>($"{ConfigFolder}/VisualEffectsConfig.asset");
            Assert.IsNotEmpty(effects.Styles, "VisualEffectsConfig has no toon styles.");
            foreach (var style in effects.Styles)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(style.Name), "a style has no name");
                if (style.Template == null) continue; // "None": the models' own materials
                Assert.IsTrue(style.Template.shader != null && style.Template.shader.isSupported,
                    $"{style.Name}: its template's shader doesn't work on this machine.");
                StringAssert.StartsWith("Assets/_Project/Art/Materials/ToonStyles/", AssetDatabase.GetAssetPath(style.Template),
                    $"{style.Name}: its template belongs in Art/Materials/ToonStyles.");
            }
            var picked = new SerializedObject(effects).FindProperty("selectedStyle").intValue;
            Assert.IsTrue(picked >= 0 && picked < effects.Styles.Count, "The picked style isn't in the list.");
        }

        // D61: Recreo Pixel Cel is in the list, uses its shader, and has a pixel size; every pixel size is at least 1.
        [Test]
        public void ToonStyles_PixelCelIsThere_AndPixelSizesWork()
        {
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>($"{ConfigFolder}/VisualEffectsConfig.asset");
            var pixel = effects.Styles.FirstOrDefault(s => s.Name == "Recreo Pixel Cel");
            Assert.IsNotNull(pixel, "The Recreo Pixel Cel style is missing.");
            Assert.IsNotNull(pixel.Template, "Recreo Pixel Cel has no template.");
            Assert.AreEqual("Recreo/3D/Pixel Cel", pixel.Template.shader.name);
            Assert.Greater(pixel.PixelSize, 1f, "Recreo Pixel Cel should draw the models in coarse pixels.");
            foreach (var style in effects.Styles) Assert.GreaterOrEqual(style.PixelSize, 1f, style.Name);

            foreach (var path in new[] { "Assets/_Project/Art/Materials/M_PixelSample.mat", "Assets/_Project/Art/Materials/M_LiquidFill.mat" })
            {
                var material = AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(path);
                Assert.IsNotNull(material, path);
                Assert.IsTrue(material.shader != null && material.shader.isSupported, $"{path}: its shader doesn't work.");
            }
        }

        // D64: full bins in Levels 2–3 and Challenge only, and every bin prefab wired for them and for the glows (D63).
        [TestCase(1, 0)]
        [TestCase(2, 6)] // D118: 20 items instead of 12 (was 4)
        [TestCase(3, 6)]
        public void Levels_BinCapacity(int number, int capacity)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);
            Assert.AreEqual(capacity, level.BinCapacity, $"Level {number} bin capacity");
        }

        [Test]
        public void FullBins_ChallengeCapacity_Timings_AndTheBinPrefabAreSetUp()
        {
            var challenge = AssetDatabase.LoadAssetAtPath<ChallengeConfig>($"{ConfigFolder}/ChallengeConfig.asset");
            Assert.AreEqual(8, challenge.BinCapacity, "Challenge bin capacity");

            var look = PlayField();
            Assert.Greater(look.EmptyHoldSeconds, 0f, "empty hold seconds");
            Assert.Greater(look.EmptySweepSeconds, 0f, "empty sweep seconds");
            Assert.That(look.EmptyZoneDegrees, Is.InRange(5f, 180f), "empty zone degrees");
            Assert.That(look.MaxDirt, Is.InRange(0f, 1f), "max dirt");
            Assert.Greater(look.WrongFlashSeconds, 0f, "wrong flash seconds");
            Assert.Greater(look.HintPulseSeconds, 0f, "hint pulse seconds");
            Assert.IsFalse(look.MissesFillBins, "Since 4 Nov 2026 only sorted items fill bins (Misses Fill Bins off).");

            var bin = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_Bin.prefab");
            var view = new SerializedObject(bin.GetComponentInChildren<Gameplay.BinView>(true));
            foreach (var field in new[] { "glow", "fullTag", "holdRing", "emptiedBurst" })
                Assert.IsNotNull(view.FindProperty(field).objectReferenceValue, $"UI_Bin → BinView → {field} is empty.");

            foreach (var key in new[] { TextKeys.BinFullTag, TextKeys.BinEmptyTitle, TextKeys.BinEmptied, TextKeys.BinStillFull,
                         TextKeys.FeedbackBinFull })
                AssertKeyInBothTables(key);
        }

        // D94 (12 Dec 2026, the beta's F2): a heads-up before every skill check round (0.3 s, the warning sound from
        // ElevenLabs, the ring's flash) after a 0.2 s gap (shortened the same day: "it took too long" at 0.6 s + 0.4 s),
        // a slower needle (2.0 s to 1.1 s a turn), and Challenge's slower start (items stay 11 s, 1.2 s apart).
        [Test]
        public void SkillCheck_HasAHeadsUp_ASlowerNeedle_AndChallengeStartsSlower()
        {
            var look = PlayField();
            Assert.AreEqual(0.3f, look.SkillWarnSeconds, 1e-4f, "PlayFieldConfig → Skill Warn Seconds");
            Assert.AreEqual(0.2f, look.SkillGapSeconds, 1e-4f, "PlayFieldConfig → Skill Gap Seconds");
            Assert.AreEqual(2f, look.SkillFirstSweepSeconds, 1e-4f, "PlayFieldConfig → Skill First Sweep Seconds");
            Assert.AreEqual(1.1f, look.SkillLastSweepSeconds, 1e-4f, "PlayFieldConfig → Skill Last Sweep Seconds");

            var audio = AssetDatabase.LoadAssetAtPath<AudioConfig>($"{ConfigFolder}/AudioConfig.asset");
            Assert.IsNotNull(audio.SkillWarning, "AudioConfig → Skill Warning is empty (Audio/SFX/SFX_SkillWarning).");

            var challenge = AssetDatabase.LoadAssetAtPath<ChallengeConfig>($"{ConfigFolder}/ChallengeConfig.asset");
            Assert.AreEqual(13f, challenge.StartLifetimeSeconds, 1e-4f, "ChallengeConfig → Start Lifetime Seconds (D118; 11 s in D94)");
            Assert.AreEqual(1.2f, challenge.SpawnDelaySeconds, 1e-4f, "ChallengeConfig → Spawn Delay Seconds");
            Assert.Greater(challenge.StartLifetimeSeconds, challenge.MinLifetimeSeconds, "Challenge still speeds up");
        }

        // D128: the hint card and the mistake rows are saved and wired; Challenge has no hint card, so its run never stops.
        [Test]
        public void HintCardAndMistakeRow_AreWired()
        {
            void AssertSlots(string prefab, System.Type type, params string[] fields)
            {
                var view = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>($"Assets/_Project/Prefabs/UI/{prefab}.prefab").GetComponent(type);
                foreach (var field in fields)
                    Assert.IsNotNull(new SerializedObject(view).FindProperty(field).objectReferenceValue, $"{prefab} → {field} is empty.");
            }
            AssertSlots("UI_HintPanel", typeof(Gameplay.HintView), "itemPicture", "itemLabel", "binPicture", "binLabel", "reasonLabel", "okButton");
            AssertSlots("UI_MistakeRow", typeof(Gameplay.MistakeRowView), "itemPicture", "itemLabel", "binLabel", "binPicture");
            AssertKeyInBothTables("hint.ok");
            var panel = AssetDatabase.AssetPathToGUID("Assets/_Project/Prefabs/UI/UI_HintPanel.prefab");
            StringAssert.Contains(panel, File.ReadAllText("Assets/_Project/Scenes/Gameplay.unity"));
            StringAssert.DoesNotContain(panel, File.ReadAllText("Assets/_Project/Scenes/Challenge.unity"));
        }

        // D89 (3 Dec 2026): batch contamination is off in Level 1 and comes after 3 wrong sorts in Levels 2–3; its look,
        // sounds and text are set, the results card's collection report is saved and wired (editor-first), and How to Play
        // mentions it.
        [Test]
        public void Contamination_LevelsLookSoundsTextAndReportAreSet()
        {
            const string fix = " (Recreo → Tools → Contamination → Build).";
            for (var n = 1; n <= 3; n++)
            {
                var level = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelsFolder}/Level_{n}.asset");
                Assert.IsNotNull(level, $"Level_{n} is missing.");
                Assert.AreEqual(n == 1 ? 0 : 3, level.ContaminateAfter, $"Level {n}'s Contaminate After" + fix);
            }

            var look = PlayField();
            Assert.That(look.MaxGrime, Is.InRange(0.05f, 1f), "PlayFieldConfig → Max Grime");
            Assert.Greater(look.ContaminatedGlowStrength, 0f, "PlayFieldConfig → Contaminated Glow Strength");

            var audio = AssetDatabase.LoadAssetAtPath<AudioConfig>($"{ConfigFolder}/AudioConfig.asset");
            Assert.IsNotNull(audio.BinContaminated, "AudioConfig → Bin Contaminated is empty" + fix);
            Assert.IsNotNull(audio.BinCleaned, "AudioConfig → Bin Cleaned is empty" + fix);

            var results = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab");
            var view = new SerializedObject(results.GetComponent<Gameplay.ResultsView>());
            foreach (var field in new[] { "card", "reportColumn", "verdictLabel", "mistakesList", "mistakeRowPrefab", "noMistakesLabel" })
                Assert.IsNotNull(view.FindProperty(field).objectReferenceValue, $"UI_ResultsPanel → ResultsView → {field} is empty" + fix);
            var column = (UnityEngine.GameObject)view.FindProperty("reportColumn").objectReferenceValue;
            Assert.IsFalse(column.activeSelf, "Card/Report is saved switched off (the results card turns it on).");

            foreach (var key in new[] { TextKeys.BinContaminatedTag, TextKeys.BinCleanTitle, TextKeys.BinCleaned,
                         TextKeys.BinStillContaminated, TextKeys.FeedbackBinContaminated, TextKeys.FeedbackBatchLost,
                         TextKeys.ResultsReportTitle, TextKeys.ResultsVerdictClean, TextKeys.ResultsVerdictOne,
                         TextKeys.ResultsVerdictMany, TextKeys.ResultsVerdictNoLoss, TextKeys.ResultsMistakesTitle, TextKeys.ResultsNoMistakes })
                AssertKeyInBothTables(key);
            AssertKeyInBothTables(TextKeys.HowToClean); // How to Play's note about a contaminated bin

            // The tutorial: "A dirty bin" starts one wrong sort short of the limit, "Clean it" starts contaminated.
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(TutorialConfigPath);
            var dirty = config.Lessons.Single(l => l.Goal == TutorialGoal.BinContaminated);
            Assert.AreEqual(config.ContaminateAfter - 1, dirty.SoilSteps, $"{dirty.name} starts one wrong sort short of contaminated.");
            Assert.That(dirty.Items.Any(i => i.Category != dirty.SoilBin), $"{dirty.name} needs an item that is wrong for {dirty.SoilBin}.");
            var clean = config.Lessons.Single(l => l.Goal == TutorialGoal.BinCleaned);
            Assert.GreaterOrEqual(clean.SoilSteps, config.ContaminateAfter, $"{clean.name} starts with its bin contaminated.");
            Assert.Less(config.Lessons.ToList().IndexOf(dirty), config.Lessons.ToList().IndexOf(clean), "The dirty bin comes before cleaning it.");
        }

        // D66: the main menu's diorama is saved and wired, and its pieces exist and work.
        [Test]
        public void MainMenu_HasItsDioramaRig_AndItsAssetsWork()
        {
            static string ScriptGuid(string script) =>
                AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets($"t:MonoScript {script}")
                    .Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith($"/{script}.cs")));
            var menu = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.Contains(ScriptGuid("DioramaRig"), menu, "The main menu has no DioramaRig (Recreo → Tools → Rebuild diorama rigs).");
            StringAssert.Contains(ScriptGuid("DioramaMotion"), menu, "The main menu's diorama has no DioramaMotion.");
            foreach (var path in new[]
                     {
                         // D71 B2: the town is drawn live (no RT_Diorama_Menu, no M_DioramaView in the menu scene).
                         "Assets/_Project/Art/PostProcessing/DioramaPost_Menu.asset",
                         "Assets/_Project/Art/PostProcessing/DioramaCalm_Menu.asset",
                         "Assets/_Project/Data/Config/DioramaConfig.asset",
                     })
            {
                Assert.IsTrue(File.Exists(path), $"{path} is missing.");
                StringAssert.Contains(AssetDatabase.AssetPathToGUID(path), menu, $"The main menu doesn't use {path}.");
            }
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Art/Models/Dioramas/Diorama_Menu.fbx"),
                "Diorama_Menu.fbx is missing (exported from BlenderSource/Dioramas/Diorama_Menu.blend).");
            foreach (var kind in new[] { "DIO_Solid", "DIO_Foliage", "DIO_Glow", "DIO_Sky" })
            {
                var material = AssetDatabase.LoadAssetAtPath<UnityEngine.Material>($"Assets/_Project/Art/Materials/Dioramas/Menu/{kind}.mat");
                Assert.IsNotNull(material, $"{kind} is missing.");
                Assert.AreEqual("Recreo/3D/Diorama", material.shader.name, $"{kind} isn't on the diorama shader.");
                Assert.IsTrue(material.shader.isSupported, $"{kind}'s shader doesn't work.");
            }
            Assert.IsTrue(AssetDatabase.LoadAssetAtPath<UnityEngine.Material>("Assets/_Project/Art/Materials/M_DioramaView.mat").shader.isSupported);
            Assert.GreaterOrEqual(UnityEngine.LayerMask.NameToLayer("Diorama3D"), 8, "The Diorama3D layer is missing.");
            var renderer = File.ReadAllText("Assets/Settings/RendererDiorama.asset");
            Assert.IsFalse(Regex.IsMatch(renderer, @"postProcessData: \{fileID: 0\}"), "The diorama renderer has no post-processing data (no bloom).");
            StringAssert.Contains(AssetDatabase.AssetPathToGUID("Assets/Settings/RendererDiorama.asset"),
                File.ReadAllText("Assets/Settings/UniversalRP.asset"), "The diorama renderer isn't in the URP asset's list.");
            StringAssert.Contains("m_Sun: {fileID: 0}", menu, "The main menu should leave RenderSettings.sun empty (as committed).");
        }

        // D66: each level's 3D diorama is saved in Gameplay with its own assets, and SceneryView knows it by level.
        [TestCase("Campus")]
        [TestCase("Kitchen")]
        [TestCase("GotongRoyong")]
        public void Gameplay_HasEachLevelsDiorama_AndItsAssetsWork(string name)
        {
            var yaml = File.ReadAllText("Assets/_Project/Scenes/Gameplay.unity");
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>($"Assets/_Project/Art/Models/Dioramas/Diorama_{name}.fbx"),
                $"Diorama_{name}.fbx is missing (exported from BlenderSource/Dioramas/Diorama_{name}.blend).");
            foreach (var path in new[]
                     {
                         $"Assets/_Project/Art/RenderTextures/RT_Diorama_{name}.renderTexture",
                         $"Assets/_Project/Art/PostProcessing/DioramaPost_{name}.asset",
                         $"Assets/_Project/Art/Models/Dioramas/Diorama_{name}.fbx",
                     })
            {
                Assert.IsTrue(File.Exists(path), $"{path} is missing.");
                StringAssert.Contains(AssetDatabase.AssetPathToGUID(path), yaml,
                    $"Gameplay doesn't use {path} (Recreo → Tools → Rebuild diorama rigs with Gameplay open).");
            }
            foreach (var kind in new[] { "DIO_Solid", "DIO_Foliage", "DIO_Glow", "DIO_Sky" })
            {
                var material = AssetDatabase.LoadAssetAtPath<UnityEngine.Material>($"Assets/_Project/Art/Materials/Dioramas/{name}/{kind}.mat");
                Assert.IsNotNull(material, $"{name}/{kind} is missing.");
                Assert.IsTrue(material.shader.isSupported && material.shader.name == "Recreo/3D/Diorama", $"{name}/{kind} isn't on a working diorama shader.");
            }
        }

        [Test]
        public void Gameplay_SceneryKnowsTheThreeLevelDioramas()
        {
            var yaml = File.ReadAllText("Assets/_Project/Scenes/Gameplay.unity");
            var rigScript = AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets("t:MonoScript DioramaRig")
                .Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith("/DioramaRig.cs")));
            // one per level, plus the tutorial's practice room (D81, SceneryView.practiceDiorama)
            Assert.AreEqual(4, Regex.Matches(yaml, rigScript).Count, "Gameplay needs one DioramaRig per level and the practice room's.");
            var list = Regex.Match(yaml, @"levelDioramas:\s*\n((?:\s*- \{fileID: \d+\}\s*\n)+)");
            Assert.IsTrue(list.Success, "SceneryView.levelDioramas is empty.");
            Assert.AreEqual(3, Regex.Matches(list.Groups[1].Value, @"fileID: [1-9]\d*").Count,
                "SceneryView.levelDioramas should list Levels 1–3's rigs.");
            StringAssert.Contains("m_Sun: {fileID: 0}", yaml, "Gameplay should leave RenderSettings.sun empty.");
        }

        // 22 Dec 2026, the developer: "Don't make it have the dot in between text".
        [Test]
        public void Texts_HaveNoMiddleDots()
        {
            foreach (var language in Languages)
                foreach (var entry in Table(language).ToDictionary())
                    Assert.IsFalse(entry.Value.Contains("\u00B7"), $"{entry.Key} ({language}) joins its words with a middle dot: {entry.Value}");
        }

        // D69/D70 (v1.8): the menu scene holds the five screens over one town, each with its shot; switching screens loads
        // nothing (Recreo → Tools → Menu screens → Merge, then Rebuild diorama rigs with MainMenu open).
        [Test]
        public void MenuScene_HasTheFiveScreens_OverOneTown()
        {
            static string Guid(string script) =>
                AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets($"t:MonoScript {script}")
                    .Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith($"/{script}.cs")));
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            const string hint = " (Recreo → Tools → Rebuild diorama rigs with MainMenu open).";
            Assert.AreEqual(1, Regex.Matches(yaml, Guid("DioramaRig")).Count, "The menu scene needs exactly one town" + hint);
            StringAssert.Contains("drawsToScreen: 1", yaml, "The menu's town must be drawn straight to the screen (D71 B2)" + hint);
            StringAssert.Contains(Guid("MenuScreens"), yaml, "The menu scene has no MenuScreens" + hint);
            StringAssert.Contains(Guid("CinemachineBrain"), yaml, "The town camera has no CinemachineBrain" + hint);
            // five menu screens, the walkable town's follow shot (Town/TownShot, 28 Nov 2026) and the tutorial's sky island
            // (SkyIsland/Shot_SkyIsland, D86, 3 Dec 2026)
            Assert.AreEqual(9, Regex.Matches(yaml, Guid("CinemachineCamera")).Count, "One shot for each of the eight screens, and one for the talk with Amy" + hint);
            Assert.IsTrue(Regex.IsMatch(yaml, @"\bUpdateMethod: 3\b"),
                "The brain must be on Manual Update, so the rig places the camera just before drawing" + hint);
            // The flat Background (shown only with dioramas off since D71 B2) must not be on a canvas that fades: at alpha 0
            // Unity stops drawing that whole canvas.
            StringAssert.Contains("m_Name: BackgroundCanvas", yaml, "The flat background needs its own canvas behind the screens" + hint);
            foreach (var id in new[] { "MainMenu", "RecyclingGuide", "Achievements", "Leaderboard", "Settings", "Town", "HowToPlay" })
            {
                StringAssert.Contains($"m_Name: Screen_{id}", yaml, $"Screen_{id} is missing" + hint);
                StringAssert.Contains($"m_Name: {id}Canvas", yaml, $"{id}Canvas is missing from the menu scene.");
                StringAssert.Contains($"m_Name: {id}Installer", yaml, $"{id}Installer is missing from the menu scene.");
            }
            Assert.AreEqual(8, Regex.Matches(yaml, @"\n\s*screens: \{fileID: [1-9]").Count, // the seven above and SkyIslandInstaller
                "Every screen's installer needs MenuScreens in its Screens slot" + hint);
            foreach (var gone in new[] { "RecyclingGuide", "Achievements", "Leaderboard", "Settings", "HowToPlay" })
            {
                Assert.IsFalse(File.Exists($"Assets/_Project/Scenes/{gone}.unity"),
                    $"{gone}.unity is a panel of MainMenu since D70: archive the old scene (Archive/2026-11-14_menu_scenes/).");
                Assert.IsFalse(EditorBuildSettings.scenes.Any(s => s.path.EndsWith($"/{gone}.unity")),
                    $"{gone} is still in Build Settings.");
            }
        }

        // Editor-first (8 Nov 2026): the play scenes show their real look in Edit Mode too.
        [TestCase("Gameplay")]
        [TestCase("Challenge")]
        public void PlayScenes_HaveBinRigs_AndTheFreezeButtonSavedOn(string scene)
        {
            var yaml = File.ReadAllText($"Assets/_Project/Scenes/{scene}.unity");
            var rigScript = AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets("t:MonoScript ModelRig")
                .Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith("/ModelRig.cs")));
            Assert.AreEqual(6, // four bins, the stray cat (D116) and the passer-by (D120)
                Regex.Matches(yaml, rigScript).Count,
                $"{scene} needs its four bin rigs (Recreo → Tools → Rebuild play field bin rigs) and two obstacle rigs (Recreo → Tools → Obstacles).");
            Assert.AreEqual(4, Regex.Matches(yaml, @"propertyPath: rig\r?\n\s*value: \r?\n\s*objectReference: \{fileID: [1-9]").Count,
                $"{scene}: every bin's BinView → Rig must point at its rig.");
            for (var i = 0; i < 4; i++)
            {
                var path = $"Assets/_Project/Art/RenderTextures/RT_PlayBin_{(WasteCategory)i}.renderTexture";
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<UnityEngine.RenderTexture>(path), $"{path} is missing.");
                StringAssert.Contains(AssetDatabase.AssetPathToGUID(path), yaml, $"{scene} doesn't use RT_PlayBin_{(WasteCategory)i}.");
            }
            Assert.IsTrue(Regex.IsMatch(yaml, @"m_Name: FreezeButton\r?\n(?:.*\r?\n){0,5}?\s*m_IsActive: 1"),
                $"{scene}: HUD/FreezeButton must be saved switched on (HudView hides it in Play until the meter shows).");
        }

        [Test]
        public void Gameplay_SavesLevelOnesScenery_AndListPrefabsHaveCanvasGroups()
        {
            var yaml = File.ReadAllText("Assets/_Project/Scenes/Gameplay.unity");
            var level1 = AssetDatabase.LoadAssetAtPath<LevelData>("Assets/_Project/Data/Levels/Level_1.asset");
            var background = new SerializedObject(level1).FindProperty("background").objectReferenceValue;
            Assert.IsNotNull(background, "Level 1 has no background picture.");
            StringAssert.Contains(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(background)), yaml,
                "Gameplay's Scenery/Picture should show Level 1's background in Edit Mode.");

            foreach (var prefab in new[] { "UI_AchievementRow", "UI_LeaderboardRow", "UI_GuideCard" })
            {
                var go = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>($"Assets/_Project/Prefabs/UI/{prefab}.prefab");
                Assert.IsNotNull(go, $"{prefab} is missing.");
                Assert.IsNotNull(go.GetComponent<UnityEngine.CanvasGroup>(),
                    $"{prefab} needs a CanvasGroup (ListStagger fades it in; it shouldn't add one at run time).");
            }
        }

        // D60: the main menu shows its real look in Edit Mode.
        [Test]
        public void MainMenu_HasItsBinRigs_TheVersion_AndNoBlankRawImages()
        {
            static string Guid(string script) =>
                AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets($"t:MonoScript {script}")
                    .Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith($"/{script}.cs")));
            var menu = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            Assert.AreEqual(4, Regex.Matches(menu, Guid("ModelRig")).Count, "The main menu needs its four bin rigs.");
            for (var i = 0; i < 4; i++)
            {
                var texture = AssetDatabase.LoadAssetAtPath<UnityEngine.RenderTexture>(
                    $"Assets/_Project/Art/RenderTextures/RT_MenuBin_{(WasteCategory)i}.renderTexture");
                Assert.IsNotNull(texture, $"RT_MenuBin_{(WasteCategory)i} is missing from Art/RenderTextures.");
                StringAssert.Contains(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(texture)), menu,
                    $"The main menu doesn't use RT_MenuBin_{(WasteCategory)i}.");
            }
            StringAssert.Contains($"m_text: v{PlayerSettings.bundleVersion}", menu,
                "The main menu's saved version text doesn't match Player Settings → Version: update VersionLabel.");

            var backdrop = AssetDatabase.AssetPathToGUID("Assets/_Project/Art/Materials/M_Backdrop.mat");
            const string rawImageScript = "1344c3c82d62a2a41a3576d8abb8e3ea"; // UnityEngine.UI.RawImage
            foreach (var scene in new[] { "MainMenu" }) // every menu screen is in MainMenu since D70 and D115
            {
                var yaml = File.ReadAllText($"Assets/_Project/Scenes/{scene}.unity");
                StringAssert.Contains(backdrop, yaml, $"{scene}: the Backdrop has no saved M_Backdrop material (it would draw white).");

                // An enabled RawImage on an active object with no texture and no material draws a white box.
                var blocks = Regex.Split(yaml, @"\r?\n--- ");
                var activeObjects = new HashSet<string>(blocks
                    .Select(b => Regex.Match(b, @"^!u!1 &(\d+)\r?\nGameObject:(?:.|\n)*?m_IsActive: 1"))
                    .Where(m => m.Success).Select(m => m.Groups[1].Value));
                foreach (var block in blocks.Where(b => b.Contains(rawImageScript)))
                {
                    var owner = Regex.Match(block, @"m_GameObject: \{fileID: (\d+)\}").Groups[1].Value;
                    var blank = block.Contains("m_Enabled: 1") && Regex.IsMatch(block, @"m_Material: \{fileID: 0\}") &&
                                Regex.IsMatch(block, @"m_Texture: \{fileID: 0\}");
                    Assert.IsFalse(blank && activeObjects.Contains(owner),
                        $"{scene}: an active RawImage (GameObject {owner}) has no texture and no material, so it draws a white box in Edit Mode.");
                }
            }
        }

        // D60: everything in its folder.
        [Test]
        public void Folders_NoRetiredOrWorkingFilesInAssets_MaterialsInArtMaterials()
        {
            Assert.IsFalse(Directory.Exists("Assets/_Project/Data/_Retired"), "Retired assets go to Archive/ at the project root.");
            Assert.IsFalse(Directory.Exists("Assets/_Project/Recreo3DAsset"), "The Blender working files live in BlenderSource/, outside Assets.");
            Assert.IsEmpty(Directory.GetFiles("Assets/_Project/Art/Shaders", "*.mat"), "Materials belong in Art/Materials, shaders in Art/Shaders.");
            Assert.IsEmpty(Directory.GetFiles("Assets/_Project/Data/Config", "*.asset")
                .Where(p => AssetDatabase.GetMainAssetTypeAtPath(p.Replace('\\', '/'))?.Name == "VolumeProfile"),
                "Volume profiles belong in Art/PostProcessing.");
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

        // The UI kit: since D72 (23 Nov 2026) the cardboard kit, direction V; until then the v1.8 pixel kit (D68). The
        // fonts, the bold weight, nothing left on the pixel fonts, and the chalkboard skill check overlay (kept, D72).
        [Test]
        public void UiKit_FontsAndSkillCheckAreWired()
        {
            const string fonts = "Assets/_Project/Art/Fonts/";
            var body = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fonts + "Archivo Medium SDF.asset");
            var bold = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fonts + "Archivo Bold SDF.asset");
            var button = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fonts + "Archivo ExtraBold SDF.asset");
            var title = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fonts + "SairaStencilOne SDF.asset");
            Assert.IsNotNull(body, "Archivo Medium SDF is missing (Recreo → Tools → UI kit → Create font assets).");
            Assert.IsNotNull(bold, "Archivo Bold SDF is missing.");
            Assert.IsNotNull(button, "Archivo ExtraBold SDF is missing.");
            Assert.IsNotNull(title, "SairaStencilOne SDF is missing.");
            var weight700 = new SerializedObject(body).FindProperty("m_FontWeightTable").GetArrayElementAtIndex(7)
                .FindPropertyRelative("regularTypeface").objectReferenceValue;
            Assert.AreSame(bold, weight700, "Archivo's bold text must use the real Bold face.");

            // No scene or prefab may still point at the v1.8 pixel fonts (they are archived).
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*.unity")
                .Concat(Directory.GetFiles("Assets/_Project/Prefabs", "*.prefab", SearchOption.AllDirectories));
            foreach (var old in new[] { "PixelifySans SDF", "PixelifySans Bold SDF", "PressStart2P SDF" })
            {
                var guid = AssetDatabase.AssetPathToGUID(fonts + old + ".asset");
                if (string.IsNullOrEmpty(guid)) continue; // archived: nothing can point at it
                foreach (var file in files)
                    StringAssert.DoesNotContain(guid, File.ReadAllText(file),
                        $"{file} still uses {old} (Recreo → Tools → UI kit → Apply the cardboard look).");
            }

            var panel = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_SkillCheckPanel.prefab");
            Assert.IsNotNull(panel, "UI_SkillCheckPanel is missing.");
            var card = panel.transform.Find("Card")?.GetComponent<UnityEngine.UI.Image>();
            Assert.IsNotNull(card, "UI_SkillCheckPanel has no Card image.");
            Assert.AreEqual("Px_Chalkboard", card.sprite != null ? card.sprite.name : null, "The skill check card is the chalkboard (v1.8).");
            var view = new SerializedObject(panel.GetComponent<Recreo.Gameplay.SkillCheckPanelView>());
            Assert.IsNotNull(view.FindProperty("valueLabel").objectReferenceValue, "The ring's middle (valueLabel) is not wired.");
            var titleLabel = view.FindProperty("titleLabel").objectReferenceValue as UnityEngine.Component;
            Assert.IsTrue(titleLabel == null || !titleLabel.gameObject.activeSelf, "The \"Skill check!\" title must be saved off (shown only for a bin check).");
        }

        // D82 (2 Dec 2026): the main menu's "i" button opens the credits, a pop-up saved switched off. The two CC BY 4.0
        // models must be credited in the game (title, creator, source, licence and that they were modified), so their
        // lines can't quietly disappear from the string tables.
        [Test]
        public void MainMenu_HasTheCredits_WithTheRequiredCcByCredits()
        {
            const string hint = " (Recreo → Tools → Credits → Build credits with MainMenu open).";
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.Contains("m_Name: InfoButton", yaml, "The main menu has no \"i\" button" + hint);
            Assert.IsTrue(Regex.IsMatch(yaml, @"m_Name: CreditsPanel\r?\n(?:\s+m_\w+:.*\r?\n){0,8}?\s+m_IsActive: 0"),
                "CreditsPanel must be in the scene and saved switched off" + hint);
            foreach (var slot in new[] { "creditsButton", "creditsPanel", "creditsCloseButton", "creditsScroll" })
                Assert.IsTrue(Regex.IsMatch(yaml, $@"\n\s*{slot}: \{{fileID: [1-9]"), $"MainMenuView.{slot} is not wired" + hint);

            foreach (var language in Languages)
            {
                var map = Table(language).ToDictionary();
                Assert.IsTrue(map.TryGetValue("credits.models.body", out var models), $"credits.models.body is missing in {language}" + hint);
                foreach (var must in new[] { "Free Low Poly Forest", "purepoly", "skfb.ly/oq6IA", "Old red bicycle", "patrakeevasveta",
                             "old-red-bicycle-577376dfd2f142359dbac143a49a2489", "CC BY 4.0", "creativecommons.org/licenses/by/4.0" })
                    StringAssert.Contains(must, models, $"The {language} credits lost \"{must}\", a required CC BY 4.0 credit.");
                Assert.AreEqual(2, Regex.Matches(models, language == "ms" ? "diubah suai" : "modified").Count,
                    $"Both CC BY models were changed, so the {language} credits must say \"modified\" for each.");
                Assert.IsTrue(map.TryGetValue("credits.motion.body", out var motion) && motion.Contains("Mixamo") && motion.Contains("Adobe"),
                    $"The {language} credits don't name Mixamo (the talking movements)" + hint);
            }
        }

        // D93 (10 Dec 2026): Play goes straight to the town. The mode card is gone; an icon-only Play, and in its place once
        // Level 3 is finished, the Journey and Challenge tiles (prefab copies of UI_Button, so their names are overrides).
        [Test]
        public void MainMenu_PlayGoesToTheTown_WithJourneyAndChallengeTiles_AndNoModeCard()
        {
            const string hint = " (Recreo → Tools → UI kit → Main menu: Play, Journey and Challenge with MainMenu open).";
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.DoesNotContain("m_Name: ModePanel", yaml, "The mode card was removed by D93" + hint);
            foreach (var name in new[] { "JourneyButton", "ChallengeButton" })
                Assert.IsTrue(Regex.IsMatch(yaml, $@"propertyPath: m_Name\r?\n\s+value: {name}\r?\n"), $"MenuButtons/{name} is missing" + hint);
            foreach (var slot in new[] { "playButton", "journeyButton", "challengeButton" })
                Assert.IsTrue(Regex.IsMatch(yaml, $@"\n\s*{slot}: \{{fileID: [1-9]"), $"MainMenuView.{slot} is not wired" + hint);
            var level3 = Regex.Match(File.ReadAllText("Assets/_Project/Data/Levels/Level_3.asset.meta"), @"guid: (\w+)").Groups[1].Value;
            StringAssert.Contains($"lastJourneyLevel: {{fileID: 11400000, guid: {level3}", yaml,
                "MainMenuInstaller.lastJourneyLevel must be Level_3 (Journey and Challenge show once it is finished)" + hint);
            foreach (var language in Languages)
            {
                var map = Table(language).ToDictionary();
                foreach (var key in new[] { "menu.play", "menu.journey", "menu.challenge" })
                    Assert.IsTrue(map.TryGetValue(key, out var value) && value.Length > 0, $"{key} is missing in {language}" + hint);
            }
        }

        // D84 (2 Dec 2026): a tap that sends the player walking in the town shows a click ripple there (a ring that grows
        // while four chevrons close in), from a saved pool of prefab copies, and plays the town tap sound.
        [Test]
        public void Town_HasTheClickRipple_SavedPoolPrefabAndSound()
        {
            const string hint = " (Recreo → Tools → Town → Build tap ripples with MainMenu open).";
            const string prefabPath = "Assets/_Project/Prefabs/Town/Town_TapRipple.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(prefabPath);
            Assert.IsNotNull(prefab, "The ripple prefab is missing" + hint);
            var view = prefab.GetComponent<Recreo.Town.TapRippleView>();
            Assert.IsNotNull(view, "The ripple prefab has no TapRippleView" + hint);
            var so = new SerializedObject(view);
            Assert.IsNotNull(so.FindProperty("ring").objectReferenceValue, "The ripple's ring slot is empty" + hint);
            var chevrons = so.FindProperty("chevrons");
            Assert.AreEqual(4, chevrons.arraySize, "The ripple needs four chevrons" + hint);
            for (var i = 0; i < 4; i++)
            {
                Assert.IsNotNull(chevrons.GetArrayElementAtIndex(i).objectReferenceValue, $"Chevron {i} is empty" + hint);
                // the texture's V points down (the quad's -y): once laid flat it must point at the middle
                var dir = new[] { UnityEngine.Vector3.forward, UnityEngine.Vector3.right, UnityEngine.Vector3.back, UnityEngine.Vector3.left }[i];
                Assert.Greater(UnityEngine.Vector3.Dot(Recreo.Town.TapRippleView.ChevronRotation(i) * UnityEngine.Vector3.down, -dir), 0.99f,
                    $"Chevron {i} doesn't point at the middle");
            }
            Assert.IsEmpty(prefab.GetComponentsInChildren<UnityEngine.Collider>(true), "The ripple must not catch taps (no colliders)" + hint);
            Assert.AreEqual(UnityEngine.LayerMask.NameToLayer("Diorama3D"), prefab.layer, "The ripple must be on the town's Diorama3D layer" + hint);
            // NavMeshModifier read by name: this test assembly doesn't reference the AI Navigation package
            var modifier = prefab.GetComponents<UnityEngine.Component>().FirstOrDefault(c => c != null && c.GetType().Name == "NavMeshModifier");
            Assert.IsNotNull(modifier, "The ripple needs a NavMeshModifier" + hint);
            Assert.IsTrue(new SerializedObject(modifier).FindProperty("m_IgnoreFromBuild").boolValue,
                "The ripple must stay out of the NavMesh bake (Ignore From Build)" + hint);
            foreach (var texture in new[] { "TOWN_ClickRing", "TOWN_ClickChevron" })
            {
                var importer = AssetImporter.GetAtPath($"Assets/_Project/Art/Models/Town/{texture}.png") as TextureImporter;
                Assert.IsNotNull(importer, $"{texture}.png is missing" + hint);
                Assert.AreEqual(TextureImporterType.Default, importer.textureType, $"{texture} must be a plain texture, not a UI sprite" + hint);
                Assert.IsTrue(importer.mipmapEnabled, $"{texture} needs mipmaps (seen at a slant on the ground)" + hint);
            }

            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.Contains("m_Name: TapRipples", yaml, "The town has no ripple pool (Town/TapRipples)" + hint);
            var copies = Regex.Matches(yaml, @"m_SourcePrefab: \{fileID: 100100000, guid: " + AssetDatabase.AssetPathToGUID(prefabPath)).Count;
            Assert.GreaterOrEqual(copies, 3, "The pool needs at least three saved ripples (quick taps leave two or three)" + hint);

            var audio = AssetDatabase.LoadAssetAtPath<AudioConfig>("Assets/_Project/Data/Config/AudioConfig.asset");
            Assert.IsNotNull(audio.TownTap, "AudioConfig → Town Tap is empty" + hint);
            Assert.That(audio.TownTapVolume, Is.InRange(0.05f, 1f), "The town tap's volume should be heard, and no louder than full");
        }

        // 23 Dec 2026: the litter piles were baked into the town's walking area, so a clean spot kept an invisible step
        // where its pile had been.
        [Test]
        public void TownWalk_HasNoStepsToClimb()
        {
            const string hint = " (Recreo → Tools → Town → Place walk models)";
            var data = AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>("Assets/_Project/Scenes/MainMenu/NavMesh_Town.asset");
            Assert.IsNotNull(data, "The town has no baked walking area" + hint);
            // far below the open scene, where a pile's obstacle would cut its hole into this copy too
            var away = new UnityEngine.Vector3(0f, -5000f, 0f);
            var walk = UnityEngine.AI.NavMesh.AddNavMeshData(data, away, UnityEngine.Quaternion.identity);
            try
            {
                // the middle of each spot (TownTool.Spots)
                foreach (var spot in new[] { new UnityEngine.Vector3(-11f, 0.185f, 8f), new UnityEngine.Vector3(4.5f, 0.22f, -5.6f),
                             new UnityEngine.Vector3(11f, 0.185f, 9f), new UnityEngine.Vector3(-3.9f, 0.18f, 9.9f) })
                    for (var x = -1f; x <= 1f; x += 0.5f)
                        for (var z = -1f; z <= 1f; z += 0.5f)
                        {
                            var ground = away + spot + new UnityEngine.Vector3(x, 0f, z);
                            Assert.IsTrue(UnityEngine.AI.NavMesh.SamplePosition(ground, out var hit, 0.3f, UnityEngine.AI.NavMesh.AllAreas),
                                $"No flat ground to walk on at {spot} + ({x}, {z})" + hint);
                            Assert.AreEqual(ground.y, hit.position.y, 0.1f, $"A step in the walking area at {spot} + ({x}, {z})" + hint);
                        }
                // nor up on the kopitiam's tables and stools (NavMeshAreas → Humanoid → Step Height 0.3; it was 0.75)
                for (var x = 6.5f; x <= 11.5f; x += 0.25f)
                    for (var z = -6.5f; z <= -4.5f; z += 0.25f)
                        Assert.IsFalse(UnityEngine.AI.NavMesh.SamplePosition(away + new UnityEngine.Vector3(x, 0.9f, z), out _, 0.4f, UnityEngine.AI.NavMesh.AllAreas),
                            $"The player can climb the kopitiam's furniture at ({x}, {z})" + hint);
            }
            finally { UnityEngine.AI.NavMesh.RemoveNavMeshData(walk); }
        }

        // D126: the bench can be reached (his feet stop beside the walking area) and the player model has every pose
        [Test]
        public void TownBench_CanBeSatOn()
        {
            var clips = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Art/Models/Characters/Player.fbx")
                .OfType<UnityEngine.AnimationClip>().Select(c => c.name).ToList();
            CollectionAssert.IsSubsetOf(Town.CharacterWalkMotion.SitClips, clips);

            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/MainMenu.unity");
            var walk = default(UnityEngine.AI.NavMeshDataInstance);
            try
            {
                var seat = scene.GetRootGameObjects()
                    .SelectMany(r => r.GetComponentsInChildren<Town.TownSeatView>(true)).Single();
                var away = new UnityEngine.Vector3(0f, -5000f, 0f);
                walk = UnityEngine.AI.NavMesh.AddNavMeshData(AssetDatabase.LoadAssetAtPath<UnityEngine.AI.NavMeshData>(
                    "Assets/_Project/Scenes/MainMenu/NavMesh_Town.asset"), away, UnityEngine.Quaternion.identity);
                Assert.IsTrue(UnityEngine.AI.NavMesh.SamplePosition(away + seat.transform.localPosition, out _, 1f,
                    UnityEngine.AI.NavMesh.AllAreas), "The bench's seat is too far from the walking area");
            }
            finally
            {
                walk.Remove();
                UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        // Iteration 65 (2 Dec 2026): each town spot's tap areas hug what can be seen (the developer's bug: a click on the
        // paving behind a pile walked the player to the front of it, through one tall box round the pile and sign).
        // D91 (9 Dec 2026): the signposts are gone, and their board and pole areas with them.
        [Test]
        public void Town_SpotTapAreas_HugThePile_AndNoMarker()
        {
            const string hint = " (Recreo → Tools → Town → Fit spot tap areas with MainMenu open).";
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            Assert.AreEqual(4, Regex.Matches(yaml, "m_Name: TapArea_Pile\n").Count, "Each of the four spots needs one TapArea_Pile" + hint);
            foreach (var name in new[] { "TapArea_SignBoard", "TapArea_SignPole" })
                Assert.AreEqual(0, Regex.Matches(yaml, "m_Name: " + name + "\n").Count, $"{name} belongs to the removed signposts (D91)" + hint);
            Assert.AreEqual(7, Regex.Matches(yaml, @"\n  tapArea: \{fileID: [1-9]\d*\}").Count, "A spot's, the bench's, Amy's or her talk's Tap Area slot is empty" + hint);
            // 22 Dec 2026: no green "!" over a spot
            var spots = yaml.Split(new[] { "--- !u!" }, StringSplitOptions.None).Where(b => b.StartsWith("1 &") && b.Contains("m_Name: Marker\n")).ToArray();
            Assert.IsEmpty(spots, "A spot still has its \"!\" (Recreo → Tools → Town → Add finding aids)");
            // the pile areas are convex mesh triggers made from the pile's mesh (class 64 is MeshCollider)
            var hulls = yaml.Split(new[] { "--- !u!" }, StringSplitOptions.None)
                .Count(block => block.StartsWith("64 &") && block.Contains("m_IsTrigger: 1") && block.Contains("m_Convex: 1"));
            Assert.GreaterOrEqual(hulls, 4, "The pile tap areas must be convex trigger mesh colliders" + hint);

            // Owns: a spot answers for its own areas only
            var spot = new UnityEngine.GameObject("Spot").AddComponent<Recreo.Town.TownSpotView>();
            var pile = new UnityEngine.GameObject("Pile").AddComponent<UnityEngine.BoxCollider>();
            var street = new UnityEngine.GameObject("Street").AddComponent<UnityEngine.BoxCollider>();
            try
            {
                var so = new SerializedObject(spot);
                so.FindProperty("tapArea").objectReferenceValue = pile;
                so.ApplyModifiedPropertiesWithoutUndo();
                Assert.IsTrue(spot.Owns(pile), "A spot must answer for its pile's tap area");
                Assert.IsFalse(spot.Owns(street), "A spot must not answer for the street");
                Assert.IsFalse(spot.Owns(null), "A spot must not answer for nothing");
            }
            finally
            {
                foreach (var part in new UnityEngine.Component[] { spot, pile, street })
                    UnityEngine.Object.DestroyImmediate(part.gameObject);
            }
        }

        // D91 (9 Dec 2026): each town spot has a name chip on the town screen instead of a 3D signpost, wired to the spot
        // and kept over the spot's ChipAnchor by a WorldPointFollower that draws through the town camera.
        [Test]
        public void Town_SpotNameChips_AreSavedAndWired()
        {
            const string hint = " (Recreo → Tools → Town → Build spot name chips with MainMenu open).";
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            string Guid(string script) => AssetDatabase.AssetPathToGUID("Assets/_Project/Scripts/Features/" + script);
            var blocks = yaml.Split(new[] { "--- !u!" }, StringSplitOptions.None);
            var chipGuid = Guid("Town/View/TownSpotChipView.cs");
            var followGuid = Guid("Common/WorldPointFollower.cs");
            Assert.IsNotEmpty(chipGuid, "TownSpotChipView.cs is missing");
            Assert.IsNotEmpty(followGuid, "WorldPointFollower.cs is missing");
            var chips = blocks.Where(b => b.Contains("guid: " + chipGuid)).ToArray();
            // Amy's chip (D129) shows a speech bubble in place of the stars and the best score.
            var spotChips = chips.Where(b => !Regex.IsMatch(b, @"\n  starRow: \{fileID: 0\}")).ToArray();
            Assert.AreEqual(4, spotChips.Length, "The town needs one name chip per spot" + hint);
            Assert.AreEqual(5, chips.Length, "Amy needs a name chip (Recreo → Tools → Town → Build the talk with Amy).");
            foreach (var chip in spotChips)
                foreach (var slot in new[] { "button", "nameLabel", "starRow", "bestRow", "bestScore" })
                    StringAssert.IsMatch(@"\n  " + slot + @": \{fileID: [1-9]\d*\}", chip, $"A chip's {slot} slot is empty" + hint);
            var followers = blocks.Where(b => b.Contains("guid: " + followGuid)).ToArray();
            Assert.AreEqual(5, followers.Length, "Each chip needs a WorldPointFollower" + hint);
            foreach (var follower in followers)
                foreach (var slot in new[] { "target", "worldCamera", "group" })
                    StringAssert.IsMatch(@"\n  " + slot + @": \{fileID: [1-9]\d*\}", follower, $"A chip's follower has no {slot}" + hint);
            Assert.AreEqual(5, Regex.Matches(yaml, @"\n  chip: \{fileID: [1-9]\d*\}").Count, "A spot's Chip slot is empty" + hint);
            Assert.AreEqual(5, Regex.Matches(yaml, "m_Name: ChipAnchor\n").Count, "Each spot, and Amy, needs a ChipAnchor" + hint);
            Assert.AreEqual(0, Regex.Matches(yaml, @"\n  signLabel: ").Count, "A spot still has its old sign label slot (D91 removed the signs)" + hint);
        }

        // D85 (2 Dec 2026): the kraft cursor set, imported as cursors, in CursorConfig, shown by CursorService in Systems.
        [Test]
        public void Cursors_AreImportedConfiguredAndInTheSystemsPrefab()
        {
            const string hint = " (Recreo → Tools → UI kit → Cursor set).";
            const string configPath = "Assets/_Project/Data/Config/CursorConfig.asset";
            var config = AssetDatabase.LoadAssetAtPath<CursorConfig>(configPath);
            Assert.IsNotNull(config, "CursorConfig is missing" + hint);
            foreach (CursorKind kind in Enum.GetValues(typeof(CursorKind)))
            {
                var look = config.Get(kind);
                Assert.IsNotNull(look.Texture, $"CursorConfig → {kind} has no picture" + hint);
                var path = AssetDatabase.GetAssetPath(look.Texture);
                StringAssert.StartsWith("Assets/_Project/Art/UI/Cursors/Cursor_", path,
                    $"The {kind} cursor must live in Art/UI/Cursors (not Art/UI/Px_*, which become sprites)");
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.AreEqual(TextureImporterType.Cursor, importer.textureType, $"{path} must be imported as Texture Type Cursor" + hint);
                Assert.IsTrue(importer.isReadable, $"{path} must be readable (Cursor.SetCursor reads its pixels)" + hint);
                Assert.IsFalse(importer.mipmapEnabled, $"{path} must have no mipmaps" + hint);
                Assert.That(look.Hotspot.x, Is.InRange(0f, look.Texture.width - 1f), $"The {kind} hotspot is outside its picture");
                Assert.That(look.Hotspot.y, Is.InRange(0f, look.Texture.height - 1f), $"The {kind} hotspot is outside its picture");
            }
            var systems = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Resources/Systems.prefab");
            var service = systems.GetComponent<Recreo.Cursors.CursorService>();
            Assert.IsNotNull(service, "The Systems prefab has no CursorService" + hint);
            Assert.AreEqual(config, new SerializedObject(service).FindProperty("config").objectReferenceValue,
                "CursorService → Config is not CursorConfig" + hint);
        }

        // D95 (12 Dec 2026): the loading card lives on the Systems prefab's dark fade layer, saved switched off in place,
        // the paper only, with every slot filled and SceneLoader pointing at it; its strings are in both tables.
        [Test]
        public void LoadingCard_IsOnTheFadeLayer_SavedOff_AndWired()
        {
            const string hint = " (Recreo → Tools → UI kit → Loading card).";
            var systems = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Resources/Systems.prefab");
            Assert.IsNotNull(systems, "Resources/Systems.prefab is missing");
            var loader = systems.GetComponent<SceneLoader>();
            Assert.IsNotNull(loader, "The Systems prefab has no SceneLoader");
            var card = systems.transform.Find("Overlay/SceneFade/LoadingCard");
            Assert.IsNotNull(card, "Systems/Overlay/SceneFade/LoadingCard is missing" + hint);
            Assert.IsFalse(card.gameObject.activeSelf, "The loading card must be saved switched off (SceneLoader shows it)" + hint);
            var view = card.GetComponent<Recreo.Common.LoadingCardView>();
            Assert.IsNotNull(view, "LoadingCard has no LoadingCardView" + hint);
            Assert.AreEqual(view, new SerializedObject(loader).FindProperty("loadingCard").objectReferenceValue,
                "SceneLoader → Loading Card is not the card's view" + hint);
            var slots = new SerializedObject(view);
            foreach (var slot in new[] { "paper", "nameText", "bar", "line", "tapHint", "tapArea" })
                Assert.IsNotNull(slots.FindProperty(slot).objectReferenceValue, $"LoadingCardView → {slot} is empty" + hint);
            // the developer, 12 Dec 2026: "Can we remove the cardbox UI in loading screen? Just the paper UI."
            Assert.IsNull(card.Find("TitlePlate"), "The loading card still has its cardboard plate" + hint);
            var tap = (UnityEngine.Component)slots.FindProperty("tapHint").objectReferenceValue;
            var localized = tap.GetComponent<Recreo.Common.LocalizedText>();
            Assert.IsNotNull(localized, "Tap to start has no LocalizedText" + hint);
            Assert.AreEqual(TextKeys.LoadingTap, localized.Key, "Tap to start shows the wrong text key" + hint);
            // the developer, 12 Dec 2026: no Archivo on the card ("Strictly don't use this AI-looking font")
            var font = new SerializedObject(tap).FindProperty("m_fontAsset").objectReferenceValue;
            Assert.IsNotNull(font, "Tap to start has no font" + hint);
            StringAssert.StartsWith("PermanentMarker", font.name, "Tap to start must be in Permanent Marker" + hint);
            // a CanvasGroup that isn't interactable switches off every button under it: the tap would never register
            Assert.IsTrue(card.parent.GetComponent<UnityEngine.CanvasGroup>().interactable,
                "SceneFade's CanvasGroup must be interactable, or the card's tap does nothing" + hint);
            AssertKeyInBothTables(TextKeys.LoadingTap);
            AssertKeyInBothTables(TextKeys.LoadingTown);
            AssertKeyInBothTables(TextKeys.LoadingTutorial);
            // the developer, 12 Dec 2026: the tape bar was "too generic"; a pencil line draws itself instead
            var line = card.Find("PencilLine")?.GetComponent<UnityEngine.UI.Image>();
            Assert.IsNotNull(line, "The loading card has no PencilLine" + hint);
            Assert.AreEqual(UnityEngine.UI.Image.Type.Filled, line.type, "The pencil line must be a Filled image" + hint);
            Assert.IsNotNull(line.sprite, "The pencil line has no scribble picture" + hint);
            Assert.IsNull(card.Find("Bar"), "The loading card still has its tape bar" + hint);
        }

        // 12 Dec 2026 (with D95): the main menu's hover labels in Patrick Hand (a pencil-like hand, SIL OFL, with its
        // licence in ThirdParty), and Play without its "Play" tooltip.
        [Test]
        public void MenuHoverLabels_AreInPatrickHand_AndPlayHasNoTooltip()
        {
            const string hint = " (Recreo → Tools → UI kit → Main menu: hover labels, with MainMenu open, then save).";
            FileAssert.Exists("Assets/ThirdParty/PatrickHand/PatrickHand-Regular.ttf");
            FileAssert.Exists("Assets/ThirdParty/PatrickHand/OFL.txt", "Patrick Hand needs its SIL OFL licence beside it");
            FileAssert.Exists("Assets/ThirdParty/PatrickHand/SOURCE.md");
            var handGuid = AssetDatabase.AssetPathToGUID("Assets/_Project/Art/Fonts/PatrickHand SDF.asset");
            Assert.IsNotEmpty(handGuid, "The Patrick Hand font asset is missing" + hint);
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            // seven since D97 (13 Dec 2026): How to Play became the "?" alone, with its name in a hover label
            Assert.AreEqual(7, Regex.Matches(yaml, "m_Name: Tooltip\n").Count,
                "The main menu should have seven hover labels (Credits, Recycling Guide, Achievements, Leaderboard, Settings, Quit, How to Play) and none on Play" + hint);
            Assert.GreaterOrEqual(Regex.Matches(yaml, "m_fontAsset: \\{fileID: \\d+, guid: " + handGuid).Count, 7,
                "The hover labels aren't in Patrick Hand" + hint);
        }

        // D96 (13 Dec 2026): Patrick Hand replaces Archivo Medium and Bold in every text; only the ExtraBold button labels
        // stay in Archivo. Patrick Hand has no fallback font (one made every bold text draw in the fallback's bold face),
        // the credits' headings are in marker pen, the mistake row has a colon (Patrick Hand has no "→"), and changing
        // numbers use even-width digits.
        [Test]
        public void BodyText_IsPatrickHand()
        {
            const string hint = " (Recreo → Tools → UI kit → Body text in Patrick Hand (D96)).";
            string Guid(string file) => AssetDatabase.AssetPathToGUID("Assets/_Project/Art/Fonts/" + file);
            var medium = Guid("Archivo Medium SDF.asset");
            var bold = Guid("Archivo Bold SDF.asset");
            var hand = Guid("PatrickHand SDF.asset");
            var marker = Guid("PermanentMarker SDF.asset");
            Assert.IsNotEmpty(medium); Assert.IsNotEmpty(bold); Assert.IsNotEmpty(hand); Assert.IsNotEmpty(marker);

            var files = Directory.GetFiles("Assets/_Project/Scenes", "*.unity", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles("Assets/_Project", "*.prefab", SearchOption.AllDirectories));
            foreach (var file in files)
            {
                var yaml = File.ReadAllText(file);
                foreach (var (guid, name) in new[] { (medium, "Archivo Medium"), (bold, "Archivo Bold") })
                {
                    Assert.IsFalse(yaml.Contains("m_fontAsset: {fileID: 11400000, guid: " + guid),
                        $"{file} still has a text in {name}" + hint);
                    Assert.IsFalse(yaml.Contains("m_GlobalFontAsset: {fileID: 11400000, guid: " + guid),
                        $"{file} still has an input field in {name}" + hint);
                }
            }

            var fallbacks = new SerializedObject(AssetDatabase.LoadMainAssetAtPath("Assets/_Project/Art/Fonts/PatrickHand SDF.asset"))
                .FindProperty("m_FallbackFontAssetTable");
            Assert.AreEqual(0, fallbacks.arraySize,
                "Patrick Hand must have no fallback font: TextMeshPro would draw bold text in the fallback's bold face" + hint);

            // the seven credits headings in Permanent Marker (each heading's text follows its GameObject in the scene file)
            var menu = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            var headings = Regex.Matches(menu, "m_Name: (credits\\.\\w+\\.heading)\n").Count;
            Assert.AreEqual(7, headings, "The credits should have seven headings.");
            Assert.GreaterOrEqual(Regex.Matches(menu, "m_fontAsset: \\{fileID: 11400000, guid: " + marker).Count, headings,
                "The credits' headings aren't in Permanent Marker" + hint);

            Assert.AreEqual("Skor: <mspace=0.5em>{0}</mspace>", Recreo.Common.EvenDigits.InFormat("Skor: {0}"));
            Assert.AreEqual("<mspace=0.5em>1</mspace>:<mspace=0.5em>05</mspace>", Recreo.Common.EvenDigits.InText("1:05"));
        }

        // D97 (13 Dec 2026): icon buttons. The 20 icons are cut from the developer's hand-drawn sheet (Nano Banana 3); the
        // pause card's and the Results' buttons show an icon left of one short word, laid out side by side, one width per
        // group and shorter than before; the Results' Next button has its four icons wired; the shortened words are one
        // word each in both languages.
        [Test]
        public void IconButtons_ShowAHandDrawnIconBesideOneShortWord()
        {
            const string hint = " (ArtSource/UI/cut_icon_sheet.ps1, then Recreo → Tools → UI kit → Icon buttons (D97)).";
            FileAssert.Exists("ArtSource/UI/Icon_Sheet_NanoBanana.jpg", "The hand-drawn sheet the icons are cut from is missing");
            foreach (var n in new[] { "Play", "Pause", "Skip", "Back", "Next", "Restart", "Check", "Cross", "Help", "Info", "Gear",
                         "House", "Door", "Bin", "Menu", "Star", "Trophy", "Podium", "Book", "SnowflakeLine" })
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<UnityEngine.Sprite>($"Assets/_Project/Art/UI/Px_Icon{n}.png"), $"Px_Icon{n} is missing" + hint);

            float Row(string prefab, string parent, params string[] names)
            {
                var root = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(prefab);
                Assert.IsNotNull(root, prefab + " is missing");
                var width = -1f;
                foreach (var name in names)
                {
                    var button = root.transform.Find(parent + "/" + name) as UnityEngine.RectTransform;
                    Assert.IsNotNull(button, $"{prefab}: {parent}/{name} is missing");
                    var icon = button.Find("Icon");
                    var label = button.Find("Label");
                    Assert.IsTrue(icon != null && icon.gameObject.activeSelf, $"{name} has no icon" + hint);
                    Assert.IsTrue(label != null && label.gameObject.activeSelf, $"{name} has no word" + hint);
                    var layout = button.GetComponent("HorizontalLayoutGroup");
                    Assert.IsNotNull(layout, $"{name}: the icon and the word aren't laid out side by side" + hint);
                    // the icon stays the last child (Unity moves an object added to a prefab instance there) and the row
                    // runs right to left, so it is drawn first: on the left
                    var reversed = (bool)layout.GetType().GetProperty("reverseArrangement").GetValue(layout);
                    Assert.IsTrue(reversed == icon.GetSiblingIndex() > label.GetSiblingIndex(), $"{name}: the icon should come before the word" + hint);
                    if (width < 0f) width = button.sizeDelta.x;
                    else Assert.AreEqual(width, button.sizeDelta.x, 0.5f, $"{prefab}: the buttons of a group share one width" + hint);
                }
                return width;
            }

            Assert.Less(Row("Assets/_Project/Prefabs/UI/UI_PausePanel.prefab", "Card", "ResumeButton", "RestartButton", "SettingsButton", "EndButton"),
                440f, "The pause card's buttons should be shorter than before (440)" + hint);
            Assert.LessOrEqual(Row("Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab", "Card/Buttons", "MenuButton", "RetryButton", "NextButton"),
                326f, "Three Results buttons and their gaps must fit the 1040-wide row" + hint);
            Row("Assets/_Project/Prefabs/UI/UI_PausePanel.prefab", "SettingsCard", "BackButton");

            // At the look check the developer asked for a hand-drawn font ("replace it with a hand-drawn font"): the words
            // are Permanent Marker as written (no capitals, no drawn bold), and no scene or prefab text is left in Archivo
            // ExtraBold. (The tests can't see TextMeshPro's types, so the label is read through reflection.)
            const string kitHint = " (Recreo → Tools → UI kit → Apply the cardboard look, then Icon buttons (D97)).";
            var marker = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/_Project/Art/Fonts/PermanentMarker SDF.asset");
            var pause = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_PausePanel.prefab");
            foreach (var name in new[] { "Card/ResumeButton", "Card/RestartButton", "Card/SettingsButton", "Card/EndButton", "SettingsCard/BackButton" })
            {
                var label = pause.transform.Find(name + "/Label").GetComponent("TextMeshProUGUI");
                Assert.IsNotNull(label, $"{name} has no word" + kitHint);
                var type = label.GetType();
                Assert.AreSame(marker, type.GetProperty("font").GetValue(label), $"{name}'s word isn't in Permanent Marker" + kitHint);
                var style = Convert.ToInt32(type.GetProperty("fontStyle").GetValue(label));
                Assert.AreEqual(0, style & (1 | 16), $"{name}'s word should be as written, not capitals or drawn bold" + kitHint);
            }
            var archivo = AssetDatabase.AssetPathToGUID("Assets/_Project/Art/Fonts/Archivo ExtraBold SDF.asset");
            Assert.IsNotEmpty(archivo, "Archivo ExtraBold SDF should stay as an asset (archived fonts are not deleted)");
            foreach (var file in Directory.GetFiles("Assets/_Project/Scenes", "*.unity", SearchOption.AllDirectories)
                         .Concat(Directory.GetFiles("Assets/_Project", "*.prefab", SearchOption.AllDirectories)))
                Assert.IsFalse(File.ReadAllText(file).Contains("guid: " + archivo), $"{file} still has a text in Archivo ExtraBold" + kitHint);

            // The town's name chips: the stars, and the trophy with the best score, sit on the paper (the ink pill went:
            // "remove the black ui, it doesn't look nice"), so each row holds only its RectTransform and its layout.
            var town = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity").Replace("\r\n", "\n");
            var rows = town.Split(new[] { "--- !u!" }, StringSplitOptions.None)
                .Where(b => b.StartsWith("1 ") && (b.Contains("\n  m_Name: Stars\n") || b.Contains("\n  m_Name: Best\n"))).ToArray();
            Assert.AreEqual(8, rows.Length, "Each of the four chips should have a Stars and a Best row (Recreo → Tools → Town → Build spot name chips)");
            foreach (var row in rows)
                Assert.AreEqual(2, Regex.Matches(row, @"\n  - component: ").Count,
                    "A chip's star or best row still has its ink pill (Recreo → Tools → Town → Build spot name chips)");

            var results =AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab")
                .GetComponentInChildren<Recreo.Gameplay.ResultsView>(true);
            var so = new SerializedObject(results);
            foreach (var field in new[] { "nextButtonIcon", "nextIcon", "finishIcon", "townIcon", "againIcon" })
                Assert.IsNotNull(so.FindProperty(field).objectReferenceValue, $"ResultsView → {field} is empty" + hint);

            foreach (var language in Languages)
            {
                var map = Table(language).ToDictionary();
                foreach (var key in new[] { "pause.restart", "pause.end", "results.retry", "results.next", "results.backToTown",
                             "challenge.playAgain", "settings.reset", "settings.clearLeaderboard", "howto.tutorial" })
                    Assert.IsFalse(map[key].Trim().Contains(" "), $"{key} ({language}) should be one short word, not \"{map[key]}\"" + hint);
            }
        }

        // D83 (2 Dec 2026): the main menu logo is "Recreo" in Permanent Marker on the kraft plate, tilted, with two tapes
        // and the "this side up" arrows; the font is Apache 2.0, so the credits must name it.
        [Test]
        public void MainMenu_Logo_IsTheMarkerPlate_AndItsFontIsCredited()
        {
            const string hint = " (Recreo → Tools → UI kit → Main menu logo with MainMenu open).";
            const string fontPath = "Assets/_Project/Art/Fonts/PermanentMarker SDF.asset";
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fontPath), "PermanentMarker SDF is missing" + hint);
            Assert.IsTrue(File.Exists("Assets/ThirdParty/PermanentMarker/LICENSE.txt"), "Permanent Marker's Apache licence must stay with the font.");
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.Contains(AssetDatabase.AssetPathToGUID(fontPath), yaml, "The main menu title doesn't use Permanent Marker" + hint);
            foreach (var piece in new[] { "TapeLeft", "TapeRight", "Arrows" })
                StringAssert.Contains("m_Name: " + piece, yaml, $"The logo's {piece} is missing" + hint);
            StringAssert.Contains(AssetDatabase.AssetPathToGUID("Assets/_Project/Art/UI/Px_TitleArrows.png"), yaml,
                "The logo's arrows don't use Px_TitleArrows" + hint);
            foreach (var language in Languages)
            {
                var map = Table(language).ToDictionary();
                Assert.IsTrue(map.TryGetValue("credits.fonts.body", out var fonts), $"credits.fonts.body is missing in {language}");
                foreach (var must in new[] { "Permanent Marker", "Font Diner", "Apache License 2.0" })
                    StringAssert.Contains(must, fonts, $"The {language} credits must name the logo's font: \"{must}\" (Recreo → Tools → Credits → Build credits).");
            }
        }

        // D71 phase B2 (21 Nov 2026): the main menu draws its town live, straight to the screen, with the UI's camera
        // stacked on top; the tilt-shift is Depth of Field and the four screens' blur and wash are a second Volume.
        [Test]
        public void MainMenu_DrawsItsTownLive_WithTheUiStackedOnTop()
        {
            const string hint = " (Recreo → Tools → Rebuild diorama rigs with MainMenu open).";
            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.Contains("drawsToScreen: 1", yaml, "The town's rig must draw to the screen" + hint);
            StringAssert.Contains("m_CameraType: 1", yaml, "The Main Camera (the UI) must be an Overlay camera" + hint);
            Assert.IsTrue(Regex.IsMatch(yaml, @"m_Cameras:\s*\r?\n\s*- \{fileID: [1-9]"),
                "The town's camera must have the UI camera in its stack" + hint);
            Assert.IsFalse(Regex.IsMatch(yaml, @"m_Name: Diorama\r?\n"), "The old town picture (Diorama RawImage) is still in the scene" + hint);
            StringAssert.DoesNotContain(AssetDatabase.AssetPathToGUID("Assets/_Project/Art/RenderTextures/RT_Diorama_Menu.renderTexture"),
                yaml, "The menu's town no longer draws into RT_Diorama_Menu" + hint);
            StringAssert.Contains(AssetDatabase.AssetPathToGUID("Assets/_Project/Art/PostProcessing/DioramaCalm_Menu.asset"),
                yaml, "The calm Volume (DioramaCalm_Menu) is missing" + hint);
            string[] Overrides(string path) => AssetDatabase.LoadAllAssetsAtPath(path).Where(o => o != null).Select(o => o.GetType().Name).ToArray();
            CollectionAssert.Contains(Overrides("Assets/_Project/Art/PostProcessing/DioramaPost_Menu.asset"), "DepthOfField",
                "The town's profile needs its Depth of Field (the tilt-shift)" + hint);
            var calm = Overrides("Assets/_Project/Art/PostProcessing/DioramaCalm_Menu.asset");
            CollectionAssert.Contains(calm, "DepthOfField", "DioramaCalm_Menu needs a Depth of Field (the blur)" + hint);
            CollectionAssert.Contains(calm, "ColorAdjustments", "DioramaCalm_Menu needs Color Adjustments (the wash)" + hint);
        }

        // D71 phase B0 (21 Nov 2026): every camera draws with a Universal Renderer. The main cameras use RendererMain
        // (index 0, the default), which needs post-processing data for the menus' bloom; indexes 1 and 2 must stay
        // where they are, because PlayFieldConfig and MenuLookTool.EnsureDioramaRenderer rely on them.
        [Test]
        public void Urp_MainCamerasUseTheUniversalRenderer_AndIndexesOneAndTwoStay()
        {
            var urp = AssetDatabase.LoadMainAssetAtPath("Assets/Settings/UniversalRP.asset");
            Assert.IsNotNull(urp, "Assets/Settings/UniversalRP.asset is missing.");
            var settings = new SerializedObject(urp);
            Assert.AreEqual(0, settings.FindProperty("m_DefaultRendererIndex").intValue, "The default renderer must be index 0 (RendererMain).");
            var list = settings.FindProperty("m_RendererDataList");
            string[] expected = { "RendererMain", "Renderer3D", "RendererDiorama" };
            Assert.AreEqual(expected.Length, list.arraySize, "The URP asset should list exactly three renderers.");
            for (int i = 0; i < expected.Length; i++)
            {
                var data = list.GetArrayElementAtIndex(i).objectReferenceValue;
                Assert.IsNotNull(data, $"Renderer index {i} is empty.");
                Assert.AreEqual(expected[i], data.name, $"Renderer index {i} should be {expected[i]}.");
                Assert.AreEqual("UniversalRendererData", data.GetType().Name, $"{data.name} must be a Universal Renderer, not a 2D Renderer.");
            }
            var main = new SerializedObject(list.GetArrayElementAtIndex(0).objectReferenceValue);
            Assert.IsNotNull(main.FindProperty("postProcessData").objectReferenceValue,
                "RendererMain has no post-processing data, so the menus' bloom and colour adjustments would stop.");
            Assert.AreEqual(1, PlayField().RendererIndex, "The item and bin cameras use renderer index 1 (Renderer3D).");
            Assert.IsFalse(File.Exists("Assets/Settings/Renderer2D.asset"), "Renderer2D was archived in B0 (Archive/2026-11-21_renderer2d/).");
        }

        // D71 phase B0: the 2D Renderer's Global Light 2D did nothing under the Universal Renderer, so it was removed.
        [Test]
        public void BuildScenes_HaveNoLight2D()
        {
            const string light2DScriptGuid = "073797afb82c5a1438f328866b10b3f0"; // URP's Light2D.cs
            Assert.IsNotEmpty(EditorBuildSettings.scenes, "No scenes in Build Settings.");
            foreach (var scene in EditorBuildSettings.scenes)
                StringAssert.DoesNotContain(light2DScriptGuid, File.ReadAllText(scene.path),
                    $"{scene.path} still has a Light2D (a 2D Renderer light; remove it).");
        }

        // ---------------------------------------------------------------- the tutorial (D81)

        const string TutorialConfigPath = "Assets/_Project/Data/Tutorial/TutorialConfig.asset";

        static string TutorialScriptGuid(string script) =>
            AssetDatabase.AssetPathToGUID(AssetDatabase.FindAssets(script + " t:MonoScript")
                .Select(AssetDatabase.GUIDToAssetPath).First(p => Path.GetFileNameWithoutExtension(p) == script));

        /// Every mechanic has a lesson (a new mechanic needs its lesson: the developer's rule, 14 Nov 2026), and every
        /// lesson's bubble text is in both languages.
        [Test]
        public void Tutorial_EveryMechanicHasALessonWithItsTextInBothLanguages()
        {
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(TutorialConfigPath);
            Assert.IsNotNull(config, "TutorialConfig is missing (Recreo → Tools → Tutorial → Build tutorial).");
            Assert.That(config.Lessons, Has.None.Null, "TutorialConfig lists an empty lesson slot.");
            Assert.That(config.SkyIslandLessons, Has.None.Null, "TutorialConfig lists an empty sky island lesson slot.");
            var all = config.SkyIslandLessons.Concat(config.Lessons).ToList();
            foreach (TutorialMechanic mechanic in Enum.GetValues(typeof(TutorialMechanic)))
                Assert.That(all.Any(l => l.Mechanic == mechanic), $"No tutorial lesson teaches {mechanic}.");
            foreach (var lesson in all)
            {
                AssertKeyInBothTables(lesson.TitleKey);
                AssertKeyInBothTables(lesson.BodyKey);
                if (!string.IsNullOrEmpty(lesson.RetryKey)) AssertKeyInBothTables(lesson.RetryKey);
            }
            foreach (var key in new[] { TextKeys.TutorialStep, TextKeys.TutorialHud, TextKeys.TutorialSetting, TextKeys.TutorialNext,
                         TextKeys.TutorialSkip, TextKeys.TutorialDoor, TextKeys.HowToTutorial })
                AssertKeyInBothTables(key);
            Assert.That(config.Lessons.Last().Goal, Is.EqualTo(TutorialGoal.Door), "The tutorial ends at the door to the town.");
        }

        /// D86 (3 Dec 2026): the tutorial starts on the sky island: walk first, then the tower door's card, which leads
        /// into the practice room; the island's pieces are saved in MainMenu (editor-first) and its text is in both
        /// languages; How to Play's sixth step tells about walking on a Journey.
        [Test]
        public void Tutorial_SkyIsland_WalkThenDoor_SavedInTheMainMenu()
        {
            const string hint = " (Recreo → Tools → Tutorial → Rebuild lessons and text only, then Build sky island with MainMenu open).";
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(TutorialConfigPath);
            Assert.IsNotNull(config);
            Assert.That(config.SkyIslandLessons.Select(l => l.Goal), Is.EqualTo(new[] { TutorialGoal.Walked, TutorialGoal.Door }),
                "The island's lessons: walk, then the door" + hint);
            Assert.That(config.SkyIslandLessons[0].GoalCount, Is.GreaterThanOrEqualTo(2), "The walking lesson asks for two walks" + hint);
            foreach (var key in new[] { TextKeys.IslandCardTitle, TextKeys.IslandCardBody, TextKeys.IslandSign, TextKeys.IslandCardEnter })
                AssertKeyInBothTables(key);

            var yaml = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            foreach (var script in new[] { "SkyIslandView", "SkyIslandInstaller" })
                StringAssert.Contains(TutorialScriptGuid(script), yaml, $"MainMenu has no {script}" + hint);
            foreach (var name in new[] { "m_Name: SkyIsland", "m_Name: Screen_SkyIsland", "m_Name: Shot_SkyIsland", "m_Name: IslandCanvas" })
                StringAssert.Contains(name, yaml, $"MainMenu has no {name.Substring(8)}" + hint);
            // the handheld wobble on the island's and the town's shots: Cinemachine's mild handheld noise
            var noise = AssetDatabase.AssetPathToGUID("Packages/com.unity.cinemachine/Presets/Noise/Handheld_normal_mild.asset");
            Assert.IsNotEmpty(noise, "Cinemachine's Handheld_normal_mild noise profile is missing.");
            Assert.That(Regex.Matches(yaml, noise).Count, Is.GreaterThanOrEqualTo(2), "The island's and the town's shots need the handheld wobble" + hint);
            foreach (var asset in new[] { "Assets/_Project/Art/Models/Dioramas/Diorama_SkyIsland.fbx",
                         "Assets/_Project/Scenes/MainMenu/NavMesh_SkyIsland.asset", "Assets/_Project/Audio/Ambience/amb_wind_sky_island.wav" })
            {
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(asset), asset + " is missing" + hint);
                StringAssert.Contains(AssetDatabase.AssetPathToGUID(asset), yaml, $"MainMenu doesn't use {Path.GetFileName(asset)}" + hint);
            }
            Assert.IsTrue(File.Exists("Assets/ThirdParty/PolyHaven/SOURCE.md"), "The Poly Haven pictures need their SOURCE.md (CC0).");
            foreach (var language in Languages)
                StringAssert.Contains("Amal Kumar", Table(language).ToDictionary()["credits.models.body"],
                    $"The {language} credits should thank the sky island's texture authors (Recreo → Tools → Credits → Build credits).");
        }

        /// A lesson's items can only be sorted into bins that have already arrived.
        [Test]
        public void Tutorial_EachLessonsItemsHaveTheirBinByThen()
        {
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(TutorialConfigPath);
            Assert.IsNotNull(config);
            var bins = new HashSet<WasteCategory>();
            foreach (var lesson in config.Lessons)
            {
                foreach (var bin in lesson.AddBins) bins.Add(bin);
                foreach (var item in lesson.Items)
                {
                    Assert.IsNotNull(item, $"{lesson.name} has an empty item slot.");
                    Assert.That(bins, Does.Contain(item.Category), $"{lesson.name}: {item.Id} needs the {item.Category} bin, which hasn't arrived yet.");
                }
                if (lesson.FillsBin) Assert.That(bins, Does.Contain(lesson.FillBin), $"{lesson.name} fills a bin that isn't there.");
            }
        }

        /// The tutorial's pieces are saved in the scenes (editor-first): the overlay, the practice room's door and the bins'
        /// row in Gameplay, and the replay button in How to Play.
        [Test]
        public void Tutorial_ScenesHoldItsSavedPieces()
        {
            var gameplay = File.ReadAllText("Assets/_Project/Scenes/Gameplay.unity");
            foreach (var script in new[] { "TutorialOverlayView", "PracticeRoomView", "BinRowMotion" })
                StringAssert.Contains(TutorialScriptGuid(script), gameplay, $"Gameplay has no {script} (Recreo → Tools → Tutorial → Build tutorial).");
            StringAssert.Contains("Diorama_Practice", gameplay, "Gameplay has no practice room rig.");
            var menu = File.ReadAllText("Assets/_Project/Scenes/MainMenu.unity");
            StringAssert.Contains("m_Name: TutorialButton", menu, "How to Play has no tutorial button (Recreo → Tools → Menu screens → Build How to Play).");
        }

        /// D90 (the beta's F7): the tutorial's Skip is a hold-to-skip button at the top left, saved in both tutorial
        /// overlays (the practice room's in Gameplay, the sky island's in MainMenu), with its text in both languages.
        [Test]
        public void Tutorial_SkipIsHoldToSkip_SavedInBothOverlays()
        {
            const string hint = " (Recreo → Tools → Tutorial → Rebuild Skip, with Gameplay and then MainMenu open).";
            var guid = TutorialScriptGuid("HoldButtonView");
            foreach (var scene in new[] { "Gameplay", "MainMenu" })
            {
                var yaml = File.ReadAllText($"Assets/_Project/Scenes/{scene}.unity");
                StringAssert.Contains(guid, yaml, $"{scene}'s tutorial overlay has no HoldButtonView" + hint);
                StringAssert.Contains("m_Name: SkipHold", yaml, $"{scene} has no SkipHold" + hint);
            }
            AssertKeyInBothTables(TextKeys.TutorialSkip);
            foreach (var language in Languages)
                StringAssert.Contains(language == "ms" ? "Tahan" : "Hold", Table(language).ToDictionary()[TextKeys.TutorialSkip],
                    $"The {language} Skip text should say to hold it" + hint);
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(TutorialConfigPath);
            Assert.That(config.SkipHoldSeconds, Is.InRange(0.5f, 2f), "Skip should need a deliberate hold, not a tap.");
        }
    }
}
