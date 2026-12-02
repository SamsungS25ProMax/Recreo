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

        // Items on screen (D27): harder levels have more items at once and shorter lifetimes.
        [TestCase(1, 2, 10f)]
        [TestCase(2, 3, 8f)]
        [TestCase(3, 4, 6f)]
        public void Levels_SpawnSettingsGetHarder(int number, int maxOnScreen, float lifetime)
        {
            var level = LoadAll<LevelData>(LevelsFolder).Single(l => l.LevelNumber == number);

            Assert.AreEqual(maxOnScreen, level.MaxOnScreen, "items on screen");
            Assert.AreEqual(lifetime, level.ItemLifetimeSeconds, "item lifetime");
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
                    Assert.IsNotNull(logo.sharedMaterial.mainTexture, $"{model.name}'s logo has no image (BinLogo_*.png next to the model).");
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

        // D67 (13 Nov 2026): in play each bin shows its picture logo as a big sticker on its front, and the name tag is
        // off; both are settings in PlayFieldConfig, and the bins saved in the scenes already carry their own logo.
        [Test]
        public void TheBinLogoSticker_IsSetUp_InTheCatalogThePrefabAndTheScenes()
        {
            var catalog = LoadAll<CategoryCatalog>(ConfigFolder).Single();
            foreach (WasteCategory category in System.Enum.GetValues(typeof(WasteCategory)))
                Assert.IsNotNull(catalog.Get(category).BinLogo, $"{category} has no Bin Logo (CategoryCatalog).");

            var look = LoadAll<PlayFieldConfig>(ConfigFolder).Single();
            Assert.IsTrue(look.BinLogoSticker, "the logo sticker is on");
            Assert.IsTrue(look.BinNameTags, "the bin's name is written on the sticker's band");
            Assert.That(look.BinLogoSize, Is.InRange(100f, 160f), "big enough to recognise, not wider than the bin");

            var bin = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/_Project/Prefabs/UI/UI_Bin.prefab");
            var view = new SerializedObject(bin.GetComponentInChildren<Gameplay.BinView>(true));
            foreach (var field in new[] { "logo", "nameTag" })
                Assert.IsNotNull(view.FindProperty(field).objectReferenceValue, $"UI_Bin → BinView → {field} is empty.");
            var sticker = view.FindProperty("logo").objectReferenceValue as UnityEngine.UI.Image;
            Assert.IsNotNull(sticker.sprite, "UI_Bin's Logo has no picture (it would draw a white box in Edit Mode).");
            Assert.IsFalse(sticker.raycastTarget, "the sticker must not catch the drop meant for the bin");
            var nameTag = view.FindProperty("nameTag").objectReferenceValue as UnityEngine.RectTransform;
            Assert.AreSame(sticker.transform, nameTag.parent, "the name tag sits on the sticker's band (a child of Body/Logo)");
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

        // The sandbox values (PlayFieldConfig) can be changed by hand; these catch a value that would break the game.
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

        // The visual effects (D58) can also be changed by hand in the Sandbox.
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
            foreach (var scene in new[] { "MainMenu", "HowToPlay" }) // the four icon screens are in MainMenu since D70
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
        [TestCase(2, 4)]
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
            // five menu screens plus the walkable town's follow shot (Town/TownShot, 28 Nov 2026)
            Assert.AreEqual(6, Regex.Matches(yaml, Guid("CinemachineCamera")).Count, "One shot for each of the six screens" + hint);
            Assert.IsTrue(Regex.IsMatch(yaml, @"\bUpdateMethod: 3\b"),
                "The brain must be on Manual Update, so the rig places the camera just before drawing" + hint);
            // The flat Background (shown only with dioramas off since D71 B2) must not be on a canvas that fades: at alpha 0
            // Unity stops drawing that whole canvas.
            StringAssert.Contains("m_Name: BackgroundCanvas", yaml, "The flat background needs its own canvas behind the screens" + hint);
            foreach (var id in new[] { "MainMenu", "RecyclingGuide", "Achievements", "Leaderboard", "Settings", "Town" })
            {
                StringAssert.Contains($"m_Name: Screen_{id}", yaml, $"Screen_{id} is missing" + hint);
                StringAssert.Contains($"m_Name: {id}Canvas", yaml, $"{id}Canvas is missing from the menu scene.");
                StringAssert.Contains($"m_Name: {id}Installer", yaml, $"{id}Installer is missing from the menu scene.");
            }
            Assert.AreEqual(6, Regex.Matches(yaml, @"\n\s*screens: \{fileID: [1-9]").Count,
                "Every screen's installer needs MenuScreens in its Screens slot" + hint);
            foreach (var gone in new[] { "RecyclingGuide", "Achievements", "Leaderboard", "Settings" })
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
            Assert.AreEqual(4, Regex.Matches(yaml, rigScript).Count,
                $"{scene} needs its four bin rigs (Recreo → Tools → Rebuild play field bin rigs).");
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
            foreach (var scene in new[] { "MainMenu", "HowToPlay" }) // the four icon screens are in MainMenu since D70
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
            foreach (TutorialMechanic mechanic in Enum.GetValues(typeof(TutorialMechanic)))
                Assert.That(config.Lessons.Any(l => l.Mechanic == mechanic), $"No tutorial lesson teaches {mechanic}.");
            foreach (var lesson in config.Lessons)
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
            var howTo = File.ReadAllText("Assets/_Project/Scenes/HowToPlay.unity");
            StringAssert.Contains("TutorialButton", howTo, "How to Play has no tutorial button (Recreo → Tools → Tutorial → Add tutorial button).");
        }
    }
}
