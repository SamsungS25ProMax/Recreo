using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// The game's UI kit. v1.8 (D68, 14 Nov 2026) was the pixel kit (direction H "Piksel"); since 23 Nov 2026 (D72) it is
    /// the cardboard kit, direction V "Kotak Stensil" (CardboardKitTool applies its colours and fonts).
    /// - The sprites are drawn by ArtSource/UI/make_cardboard_ui.py into Art/UI/Px_*.png (the chalkboard still by the
    ///   archived make_pixel_ui.py); PixelUiImport (below) gives them their import settings and 9-slice borders
    ///   automatically, so re-running the script needs nothing by hand.
    /// - Recreo → Tools → UI kit → Create font assets: TextMeshPro font assets from the fonts in Assets/ThirdParty.
    /// - Recreo → Tools → UI kit → Apply pixel UI to prefabs and scenes: the first swap (v1.8) of the PH_ placeholder
    ///   sprites and the LiberationSans font for the kit; still safe to run (it only touches placeholders).
    public static class UiKitTool
    {
        internal const string UiFolder = "Assets/_Project/Art/UI/";
        internal const string FontFolder = "Assets/_Project/Art/Fonts/";
        const string PlaceholderFolder = "Assets/_Project/Art/Placeholder/";
        // D72: Archivo (text, three weights) and Saira Stencil One (titles), both SIL OFL, in Assets/ThirdParty.
        // Since D96 (13 Dec 2026) only Archivo ExtraBold was still on screen (the button labels), and since D97 (13 Dec
        // 2026, the developer at the look check: "replace it with a hand-drawn font") none of Archivo is: the three stay
        // as assets (Medium's bold weight is Bold) but no text uses them.
        public const string ArchivoMediumFont = FontFolder + "Archivo Medium SDF.asset";
        public const string ArchivoBoldFont = FontFolder + "Archivo Bold SDF.asset";
        public const string ArchivoExtraBoldFont = FontFolder + "Archivo ExtraBold SDF.asset";
        // D97: the button words are hand-written in Permanent Marker, as written (no capitals, no drawn bold), the font of
        // the town's name chips, the bin names and the loading card (MenuLogoTool.LogoFont, the same asset).
        public const string ButtonFont = FontFolder + "PermanentMarker SDF.asset";
        /// Permanent Marker's small letters stand lower than Archivo's capitals at one size: a word moved from Archivo
        /// ExtraBold is 1.15 × its old size (about the same height, a little narrower).
        public const float ButtonMarkerScale = 1.15f;
        public const string TitleFont = FontFolder + "SairaStencilOne SDF.asset";
        // Patrick Hand (12 Dec 2026): first the main menu's hover labels (MenuTooltipTool); the text font since D96.
        public const string HandFont = FontFolder + "PatrickHand SDF.asset";
        public const string HandFontTtf = "Assets/ThirdParty/PatrickHand/PatrickHand-Regular.ttf";
        // D96: the text font is Patrick Hand. It has one weight, so bold text is the same font with FontStyles.Bold
        // (TextMeshPro draws it thicker); a tool that made a text in BodyBoldFont also sets that style. Patrick Hand reads
        // smaller than Archivo at the same size and its lines are taller, so the sizes are Archivo's × BodyScale and the
        // line spacing BodyLineSpacing (BodyFontTool, the developer's choice on 13 Dec 2026).
        public const string BodyFont = HandFont;
        public const string BodyBoldFont = HandFont;
        public const float BodyScale = 1.15f;
        public const float BodyLineSpacing = -30f;

        /// An Archivo-era size for Patrick Hand: × BodyScale, to the nearest half point.
        public static float BodySize(float archivoSize) => Mathf.Round(archivoSize * BodyScale * 2f) / 2f;

        /// The grey of Px_Box's body (235 / 255): a tint is divided by it, so a tinted box keeps its old colour.
        const float BoxBody = 235f / 255f;

        // Every character the game's string tables use, plus a margin, baked into the atlases ahead of time.
        internal const string Characters =" !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
                                  "×·–—…‘’“”•éÉèàâçñöüÖÜ";

        [MenuItem("Recreo/Tools/UI kit/Create font assets")]
        static void CreateFontsMenu() => Debug.Log("UI kit fonts: " + CreateFontAssets());

        /// Makes the four TextMeshPro font assets (skips any that exist): Archivo Medium (text), Archivo Bold (used by
        /// the Medium asset for bold text, weight 700), Archivo ExtraBold (button labels) and Saira Stencil One (titles).
        /// SDF, so outlines and shadows still work.
        public static string CreateFontAssets()
        {
            Directory.CreateDirectory(FontFolder);
            var regular = MakeFont("Assets/ThirdParty/Archivo/Archivo-Medium.ttf", ArchivoMediumFont);
            var bold = MakeFont("Assets/ThirdParty/Archivo/Archivo-Bold.ttf", ArchivoBoldFont);
            var button = MakeFont("Assets/ThirdParty/Archivo/Archivo-ExtraBold.ttf", ArchivoExtraBoldFont);
            var title = MakeFont("Assets/ThirdParty/SairaStencilOne/SairaStencilOne-Regular.ttf", TitleFont);
            if (regular == null || bold == null || button == null || title == null) return "a font file is missing in Assets/ThirdParty";
            // Weight 700 (bold) of the regular asset is the real Bold face, not a thickened Medium.
            var table = regular.fontWeightTable;
            if (table != null && table.Length > 7 && table[7].regularTypeface != bold)
            {
                table[7].regularTypeface = bold;
                EditorUtility.SetDirty(regular);
            }
            AssetDatabase.SaveAssets();
            return $"{regular.name}, {bold.name}, {button.name}, {title.name} in {FontFolder}";
        }

        internal static TMP_FontAsset MakeFont(string ttfPath, string outPath)
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(outPath);
            if (existing != null) return existing;
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (font == null) return null;
            // Dynamic: any character the atlas lacks is added when it is first shown; the game's characters are added now.
            var asset = TMP_FontAsset.CreateFontAsset(font, 72, 7, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            asset.name = Path.GetFileNameWithoutExtension(outPath);
            AssetDatabase.CreateAsset(asset, outPath);
            asset.atlasTextures[0].name = asset.name + " Atlas";
            AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
            asset.material.name = asset.name + " Material";
            AssetDatabase.AddObjectToAsset(asset.material, asset);
            asset.TryAddCharacters(Characters, out _);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }

        // The placeholder → kit map. PH_Glow, PH_ItemIcon and PH_Bin stay (fallbacks only; ASSET_TRACKER marks them ➖).
        static readonly (string from, string to)[] Icons =
        {
            ("PH_Star", "Px_IconStar"), ("PH_Pause", "Px_IconPause"), ("PH_Gear", "Px_IconGear"),
            ("PH_Question", "Px_IconBook"), ("PH_Trophy", "Px_IconTrophy"), ("PH_Podium", "Px_IconPodium"),
            ("PH_Cross", "Px_IconCross"), ("PH_Check", "Px_IconCheck"), ("PH_Lock", "Px_IconLock"),
            ("PH_Snowflake", "Px_IconSnowflake"), ("PH_Ring", "Px_Ring"),
        };

        class Kit
        {
            public Sprite rounded, circle, box, card, round;
            public readonly Dictionary<Sprite, Sprite> icons = new();
            public TMP_FontAsset body, title;
            public TMP_FontAsset oldFont;
            public string Missing()
            {
                var gaps = new List<string>();
                if (rounded == null) gaps.Add("PH_RoundedRect"); if (circle == null) gaps.Add("PH_Circle");
                if (box == null) gaps.Add("Px_Box"); if (card == null) gaps.Add("Px_Card"); if (round == null) gaps.Add("Px_Circle");
                if (body == null || title == null) gaps.Add("the font assets (run Create font assets first)");
                if (oldFont == null) gaps.Add("LiberationSans SDF");
                return string.Join(", ", gaps);
            }
        }

        internal static Sprite LoadSprite(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();

        static Kit LoadKit()
        {
            var k = new Kit
            {
                rounded = LoadSprite(PlaceholderFolder + "PH_RoundedRect.png"), circle = LoadSprite(PlaceholderFolder + "PH_Circle.png"),
                box = LoadSprite(UiFolder + "Px_Box.png"), card = LoadSprite(UiFolder + "Px_Card.png"), round = LoadSprite(UiFolder + "Px_Circle.png"),
                body = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyFont), title = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TitleFont),
                oldFont = TMP_Settings.defaultFontAsset != null && TMP_Settings.defaultFontAsset.name == "LiberationSans SDF"
                    ? TMP_Settings.defaultFontAsset
                    : AssetDatabase.FindAssets("LiberationSans SDF t:TMP_FontAsset").Select(AssetDatabase.GUIDToAssetPath)
                        .Select(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>).FirstOrDefault(f => f != null && f.name == "LiberationSans SDF"),
            };
            foreach (var (from, to) in Icons)
            {
                var a = LoadSprite(PlaceholderFolder + from + ".png");
                var b = LoadSprite(UiFolder + to + ".png");
                if (a != null && b != null) k.icons[a] = b;
            }
            return k;
        }

        [MenuItem("Recreo/Tools/UI kit/Apply pixel UI to prefabs and scenes")]
        static void ApplyMenu() => Debug.Log("Pixel UI: " + ApplyAll());

        /// Swaps the kit into every prefab under Assets/_Project and every scene in Assets/_Project/Scenes, then reopens the
        /// scene that was open. Changes a value only where it differs, so prefab instances in scenes keep inheriting.
        public static string ApplyAll()
        {
            var kit = LoadKit();
            var missing = kit.Missing();
            if (missing.Length > 0) return "missing: " + missing;
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();

            foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var n = ApplyTo(root, kit);
                    if (n > 0) { PrefabUtility.SaveAsPrefabAsset(root, path); report.Add($"{Path.GetFileNameWithoutExtension(path)} {n}"); }
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            foreach (var path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var n = scene.GetRootGameObjects().Sum(r => ApplyTo(r, kit));
                if (n > 0) { EditorSceneManager.SaveScene(scene); report.Add($"{Path.GetFileNameWithoutExtension(path)} {n}"); }
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return report.Count == 0 ? "nothing to change" : "changed " + string.Join(", ", report);
        }

        static int ApplyTo(GameObject root, Kit kit)
        {
            var changes = 0;
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                var s = image.sprite;
                if (s == null) continue;
                if (s == kit.rounded)
                {
                    // White panels become the cream card; tinted ones the neutral box, tinted a little brighter so its body
                    // keeps the old colour (the box's body is light grey, its top row white, its bottom row darker).
                    var white = image.color.r > 0.97f && image.color.g > 0.97f && image.color.b > 0.97f;
                    changes += SetBox(image, white ? kit.card : kit.box, !white);
                }
                else if (s == kit.circle)
                {
                    // Round icon buttons become square pixel buttons (as in the mockup); tokens, knobs and meters stay round,
                    // and so does the Freeze button (its icy liquid is a circle, as in the mockup).
                    if (image.GetComponent<Button>() != null && image.name != "FreezeButton") changes += SetBox(image, kit.box, true);
                    else { image.sprite = kit.round; image.preserveAspect = true; Mark(image); changes++; }
                }
                else if (kit.icons.TryGetValue(s, out var icon)) { image.sprite = icon; Mark(image); changes++; }
            }
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.font != kit.oldFont) continue;
                var isTitle = text.fontSharedMaterial != null && text.fontSharedMaterial.name.Contains("Title");
                var font = isTitle ? kit.title : kit.body;
                text.font = font;
                text.fontSharedMaterial = font.material;
                Mark(text);
                changes++;
            }
            // An input field also keeps a font of its own (applied to its texts when set from code).
            foreach (var input in root.GetComponentsInChildren<TMP_InputField>(true))
            {
                if (input.fontAsset != kit.oldFont) continue;
                var so = new SerializedObject(input);
                so.FindProperty("m_GlobalFontAsset").objectReferenceValue = kit.body;
                so.ApplyModifiedPropertiesWithoutUndo();
                changes++;
            }
            return changes;
        }

        [MenuItem("Recreo/Tools/UI kit/Put titles on cardboard (all scenes)")]
        static void TitlesMenu() => Debug.Log("Cardboard titles: " + PutTitlesOnCardboard());

        /// Every title (a text in the title font) gets a cardboard plate (the developer, 14 Nov 2026: "Recycled Cardboard
        /// UI for the game title", then for the screen titles too): a TitlePlate object takes the title's place, and the
        /// title becomes its child. The plate grows with the text (a layout group and a size fitter), so the Malay and the
        /// English names both fit. Dark lettering, no soft text shadow. The main menu's idle motion floats the plate.
        /// Running it again only restyles the titles that already have a plate.
        public static string PutTitlesOnCardboard()
        {
            var plate = LoadSprite(UiFolder + "Px_Cardboard.png");
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TitleFont);
            if (plate == null || font == null) return "missing Px_Cardboard or the title font (run the other UI kit commands first)";
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();
            foreach (var path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                // Fresh references: opening a scene unloads the assets the closed one used.
                plate = LoadSprite(UiFolder + "Px_Cardboard.png");
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TitleFont);
                var roots = scene.GetRootGameObjects();
                var titles = roots.SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)).Where(t => t.font != null && t.font.name == font.name).ToList();
                if (titles.Count == 0) continue;
                foreach (var text in titles)
                {
                    var main = text.fontSize >= 100f;
                    if (text.transform.parent == null || text.transform.parent.name != "TitlePlate") Wrap(text, plate, roots);
                    StylePlate((RectTransform)text.transform.parent, plate, main);
                    StyleTitle(text, font, main);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                report.Add($"{Path.GetFileNameWithoutExtension(path)} {titles.Count}");
            }
            // D72: the in-game panels' headings are printed on plates too, as in the V mockup (Pause, Results, the
            // nickname card). They live in prefabs; the scenes' instances follow.
            foreach (var (prefab, child) in PanelTitles)
            {
                var path = "Assets/_Project/Prefabs/UI/" + prefab + ".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var cut = child.LastIndexOf('/');
                    var t = root.transform.Find(child) ?? root.transform.Find(child.Substring(0, cut) + "/TitlePlate" + child.Substring(cut));
                    var text = t != null ? t.GetComponent<TMP_Text>() : null;
                    if (text == null) { report.Add($"{prefab}: {child} not found"); continue; }
                    plate = LoadSprite(UiFolder + "Px_Cardboard.png");
                    font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TitleFont);
                    text.font = font;
                    if (text.transform.parent == null || text.transform.parent.name != "TitlePlate") Wrap(text, plate, new GameObject[0]);
                    StylePlate((RectTransform)text.transform.parent, plate, false);
                    StyleTitle(text, font, false);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    report.Add($"{prefab} {child}");
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return report.Count == 0 ? "no titles found" : string.Join(", ", report);
        }

        // (prefab, path of the heading inside it, or of its plate once wrapped: Find matches either way below)
        static readonly (string prefab, string child)[] PanelTitles =
        {
            ("UI_PausePanel", "Card/Title"), ("UI_PausePanel", "SettingsCard/Title"),
            ("UI_ResultsPanel", "Card/Title"), ("UI_NicknamePanel", "Card/Title"),
        };

        static void Wrap(TMP_Text text, Sprite sprite, GameObject[] roots)
        {
            var rt = text.rectTransform;
            var parent = (RectTransform)rt.parent;
            var inLayout = parent.GetComponent<LayoutGroup>() != null;
            // Where the title's middle is, kept by anchoring the plate to the same point of the parent.
            var center = (Vector2)parent.InverseTransformPoint(rt.TransformPoint(rt.rect.center));
            var anchor = (rt.anchorMin + rt.anchorMax) / 2f;
            var reference = parent.rect.min + Vector2.Scale(anchor, parent.rect.size);

            var go = new GameObject("TitlePlate", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            go.layer = text.gameObject.layer;
            var prt = (RectTransform)go.transform;
            prt.SetParent(parent, false);
            prt.SetSiblingIndex(rt.GetSiblingIndex());
            prt.anchorMin = prt.anchorMax = anchor;
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.anchoredPosition = center - reference;
            go.GetComponent<Image>().raycastTarget = false;
            var layout = go.GetComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            if (!inLayout)
            {
                var fit = go.AddComponent<ContentSizeFitter>();
                fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            rt.SetParent(prt, false);
            // The main menu's title float now moves the plate (a child of a layout group can't be moved by hand).
            foreach (var motion in roots.SelectMany(r => r.GetComponentsInChildren<MainMenu.MenuIdleMotion>(true)))
            {
                var so = new SerializedObject(motion);
                var p = so.FindProperty("title");
                if (p != null && p.objectReferenceValue == rt) { p.objectReferenceValue = prt; so.ApplyModifiedPropertiesWithoutUndo(); }
            }
        }

        /// The plate's look (D72, the cardboard kit): the kraft board, tiled so its dashed cut line keeps its rhythm, and
        /// padding: Saira Stencil's line box already has room above and below the capitals, so the top and bottom
        /// padding is about the 9-slice borders (22 on top, 27 at the bottom with the board's lip) less that room.
        static void StylePlate(RectTransform plate, Sprite sprite, bool main)
        {
            var image = plate.GetComponent<Image>();
            if (image != null)
            {
                image.sprite = sprite; image.type = Image.Type.Tiled; image.color = Color.white; image.pixelsPerUnitMultiplier = 1f;
                EditorUtility.SetDirty(image);
            }
            var layout = plate.GetComponent<HorizontalLayoutGroup>();
            if (layout != null)
            {
                layout.padding = main ? new RectOffset(64, 64, 14, 22) : new RectOffset(48, 48, 8, 16);
                EditorUtility.SetDirty(layout);
            }
        }

        static void StyleTitle(TMP_Text text, TMP_FontAsset font, bool main)
        {
            text.enableAutoSizing = false;
            text.fontSize = main ? 128f : 56f;
            text.color = new Color32(42, 29, 17, 255); // V's ink (2A1D11): stencil print on the kraft
            // Printed like the marks on a shipping box: capitals, a little spaced (the string tables stay as written).
            text.fontStyle = FontStyles.UpperCase;
            text.characterSpacing = main ? 4f : 6f;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.alignment = TextAlignmentOptions.Center;
            // Saira Stencil's line box is about 1.55 em tall for capitals of 0.7 em: trim it so the plate hugs the word.
            text.margin = main ? new Vector4(0f, -22f, 0f, -18f) : new Vector4(0f, -10f, 0f, -8f);
            text.fontSharedMaterial = font.material;
            var shadow = text.GetComponent<Common.UiTextShadow>();
            if (shadow != null) shadow.enabled = false; // a soft shadow smudges dark lettering on cardboard
            EditorUtility.SetDirty(text);
        }

        const string SkillPanelPath = "Assets/_Project/Prefabs/UI/UI_SkillCheckPanel.prefab";
        static readonly Color32 Chalk = new(244, 241, 232, 255), ChalkYellow = new(247, 226, 122, 255),
            ChalkGreen = new(168, 230, 161, 255), ChalkPink = new(245, 163, 181, 255), BoardDark = new(31, 50, 39, 255),
            BoardPip = new(62, 92, 74, 255), KeyText = new(42, 36, 32, 255);

        [MenuItem("Recreo/Tools/UI kit/Restyle the skill check overlay (chalkboard)")]
        static void SkillMenu() => Debug.Log("Skill check overlay: " + RestyleSkillCheck());

        /// The developer, 14 Nov 2026: "Skill check also need redesign UI, remove "Skill Check!" and make the UI cleaner
        /// and compact", then "for skill check I want the chalkboard UI" with a pixel frame and the pixel fonts.
        /// Restyles UI_SkillCheckPanel in place (every object and reference kept): a 520 x 640 chalkboard card, a pixel
        /// ring with a chalk marker riding it instead of the long needle, the multiplier earned so far in the middle,
        /// square pips, a "Space" keycap with "atau ketik", the title hidden unless a check passes one (D64), and the two
        /// new strings. Safe to run again.
        public static string RestyleSkillCheck()
        {
            var board = LoadSprite(UiFolder + "Px_Chalkboard.png");
            var ringSprite = LoadSprite(UiFolder + "Px_Ring.png");
            var box = LoadSprite(UiFolder + "Px_Box.png");
            var card = LoadSprite(UiFolder + "Px_Card.png");
            var body = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyFont);
            var bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyBoldFont);
            if (board == null || ringSprite == null || box == null || card == null || body == null || bold == null)
                return "missing a kit sprite or font (run the other UI kit commands first)";

            var strings = SetStrings(new Dictionary<string, (string ms, string en)>
            {
                { "skill.orTap", ("atau ketik", "or tap") },
                { "skill.key", ("Space", "Space") },
                // The multiplier is in the ring now, so the result line only says how long it lasts.
                { "skill.result", ("untuk {3} isihan seterusnya", "for the next {3} sorts") },
                { "skill.resultTime", ("untuk {3} isihan seterusnya · +{4} s", "for the next {3} sorts · +{4} s") },
            });
            if (strings != null) return strings;

            var root = PrefabUtility.LoadPrefabContents(SkillPanelPath);
            try
            {
                var cardRt = root.transform.Find("Card") as RectTransform;
                var ring = cardRt != null ? cardRt.Find("Ring") as RectTransform : null;
                var panel = root.GetComponent<Gameplay.SkillCheckPanelView>();
                if (cardRt == null || ring == null || panel == null) return "UI_SkillCheckPanel: Card, Card/Ring or SkillCheckPanelView not found";

                var cardImage = cardRt.GetComponent<Image>();
                cardImage.sprite = board; cardImage.type = Image.Type.Tiled; cardImage.color = Color.white; cardImage.pixelsPerUnitMultiplier = 1f;
                cardRt.sizeDelta = new Vector2(520f, 640f);

                if (cardRt.Find("Title") is RectTransform title)
                {
                    title.anchoredPosition = new Vector2(0f, -62f);
                    Style(title.GetComponent<TMP_Text>(), bold, 40f, ChalkYellow);
                    title.gameObject.SetActive(false);
                }

                ring.sizeDelta = new Vector2(300f, 300f);
                ring.anchoredPosition = new Vector2(0f, 34f);
                foreach (var (name, color, filled) in new[] { ("Track", (Color)BoardDark, false), ("Zone", (Color)ChalkGreen, true) })
                {
                    if (!(ring.Find(name) is RectTransform part)) continue;
                    part.sizeDelta = new Vector2(300f, 300f);
                    var image = part.GetComponent<Image>();
                    image.sprite = ringSprite; image.color = color;
                    if (!filled) image.type = Image.Type.Simple;
                }
                if (ring.Find("Hub") is Transform hub) hub.gameObject.SetActive(false);
                if (ring.Find("Needle") is RectTransform needle)
                {
                    // The needle stays the rotating holder (SkillRingView turns it); only a short marker on the ring shows.
                    needle.anchorMin = needle.anchorMax = new Vector2(0.5f, 0.5f);
                    needle.pivot = new Vector2(0.5f, 0f);
                    needle.anchoredPosition = Vector2.zero;
                    needle.sizeDelta = new Vector2(16f, 154f);
                    var holder = needle.GetComponent<Image>();
                    if (holder != null) holder.enabled = false;
                    var marker = Child(needle, "Marker", typeof(Image));
                    marker.anchorMin = marker.anchorMax = new Vector2(0.5f, 1f);
                    marker.pivot = new Vector2(0.5f, 1f);
                    marker.anchoredPosition = new Vector2(0f, 4f);
                    marker.sizeDelta = new Vector2(20f, 62f);
                    var mi = marker.GetComponent<Image>();
                    mi.sprite = box; mi.type = Image.Type.Sliced; mi.color = ChalkYellow; mi.raycastTarget = false;
                }
                var value = Child(ring, "Value", typeof(TextMeshProUGUI));
                value.anchorMin = value.anchorMax = value.pivot = new Vector2(0.5f, 0.5f);
                value.anchoredPosition = Vector2.zero;
                value.sizeDelta = new Vector2(220f, 110f);
                var valueText = value.GetComponent<TMP_Text>();
                Style(valueText, bold, 70f, Chalk);
                valueText.text = "×1.4"; // what Edit Mode shows; the game writes the real value when a check opens
                valueText.raycastTarget = false;

                if (cardRt.Find("Pips") is RectTransform pips)
                {
                    pips.anchoredPosition = new Vector2(0f, -196f);
                    foreach (Transform p in pips)
                    {
                        ((RectTransform)p).sizeDelta = new Vector2(34f, 34f);
                        var image = p.GetComponent<Image>();
                        if (image != null) { image.sprite = box; image.type = Image.Type.Sliced; }
                    }
                }
                if (cardRt.Find("Hint") is RectTransform hint)
                {
                    hint.anchoredPosition = new Vector2(0f, -262f);
                    hint.sizeDelta = new Vector2(290f, 50f);
                    var ht = hint.GetComponent<TMP_Text>();
                    Style(ht, body, 28f, Chalk);
                    ht.alignment = TextAlignmentOptions.MidlineLeft;
                    ht.margin = new Vector4(116f, 0f, 0f, 0f);
                    SetKey(hint.gameObject, "skill.orTap");
                    var key = Child(hint, "Key", typeof(Image));
                    key.anchorMin = key.anchorMax = key.pivot = new Vector2(0f, 0.5f);
                    key.anchoredPosition = Vector2.zero;
                    key.sizeDelta = new Vector2(104f, 46f);
                    var ki = key.GetComponent<Image>();
                    ki.sprite = card; ki.type = Image.Type.Sliced; ki.color = Color.white; ki.raycastTarget = false;
                    var keyText = Child(key, "Label", typeof(TextMeshProUGUI));
                    keyText.anchorMin = Vector2.zero; keyText.anchorMax = Vector2.one; keyText.offsetMin = new Vector2(0f, 4f); keyText.offsetMax = Vector2.zero;
                    var kt = keyText.GetComponent<TMP_Text>();
                    Style(kt, bold, 22f, KeyText);
                    kt.text = "Space"; kt.raycastTarget = false;
                    if (keyText.GetComponent<Common.LocalizedText>() == null) keyText.gameObject.AddComponent<Common.LocalizedText>();
                    SetKey(keyText.gameObject, "skill.key");
                }
                if (cardRt.Find("Result") is RectTransform result)
                {
                    result.anchoredPosition = new Vector2(0f, -262f);
                    result.sizeDelta = new Vector2(460f, 60f);
                    Style(result.GetComponent<TMP_Text>(), body, 26f, Chalk);
                }

                var so = new SerializedObject(panel);
                so.FindProperty("valueLabel").objectReferenceValue = valueText;
                so.FindProperty("pipWaiting").colorValue = BoardPip;
                so.FindProperty("pipHit").colorValue = ChalkGreen;
                so.FindProperty("pipMiss").colorValue = ChalkPink;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, SkillPanelPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            return "UI_SkillCheckPanel restyled; strings skill.orTap, skill.key added, skill.result and skill.resultTime shortened";
        }

        [MenuItem("Recreo/Tools/UI kit/Add hearts to the Challenge HUD")]
        static void HeartsMenu() => Debug.Log("Challenge hearts: " + AddChallengeHearts());

        /// The developer, 14 Nov 2026: "I want heart icons for lives instead of just number". In Challenge, a HUD/Lives row
        /// of three pixel hearts takes the place of the lives text (the level label, saved off: HudView hides it anyway
        /// once it has hearts), and HudView gets the hearts and the full and empty sprites. Safe to run again.
        public static string AddChallengeHearts()
        {
            const string scenePath = "Assets/_Project/Scenes/Challenge.unity";
            var full = LoadSprite(UiFolder + "Cardboard/Cb_HeartFilled.png") ?? LoadSprite(UiFolder + "Px_HeartFull.png");
            var empty = LoadSprite(UiFolder + "Cardboard/Cb_HeartEmpty.png") ?? LoadSprite(UiFolder + "Px_HeartEmpty.png");
            if (full == null || empty == null) return "missing heart sprites";
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            try
            {
                var hud = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Gameplay.HudView>(true)).FirstOrDefault();
                if (hud == null) return "no HudView in Challenge";
                var so = new SerializedObject(hud);
                var label = so.FindProperty("levelLabel").objectReferenceValue as TMP_Text;
                if (label == null) return "HudView has no level label";
                var parent = label.rectTransform.parent;
                var row = Child(parent, "Lives", typeof(HorizontalLayoutGroup));
                row.SetSiblingIndex(label.rectTransform.GetSiblingIndex());
                var lr = label.rectTransform;
                row.anchorMin = row.anchorMax = (lr.anchorMin + lr.anchorMax) / 2f;
                row.pivot = new Vector2(0f, 0.5f);
                var left = (Vector2)parent.InverseTransformPoint(lr.TransformPoint(new Vector2(lr.rect.xMin, lr.rect.center.y)));
                var reference = ((RectTransform)parent).rect.min + Vector2.Scale(row.anchorMin, ((RectTransform)parent).rect.size);
                row.anchoredPosition = left - reference;
                row.sizeDelta = new Vector2(3 * 72f + 2 * 10f, 66f);
                var layout = row.GetComponent<HorizontalLayoutGroup>();
                layout.spacing = 10f; layout.childAlignment = TextAnchor.MiddleLeft;
                layout.childControlWidth = layout.childControlHeight = false;
                layout.childForceExpandWidth = layout.childForceExpandHeight = false;
                var hearts = new Image[3];
                for (var i = 0; i < 3; i++)
                {
                    var h = Child(row, "Heart" + (i + 1), typeof(Image));
                    h.sizeDelta = new Vector2(72f, 66f);
                    hearts[i] = h.GetComponent<Image>();
                    hearts[i].sprite = full; hearts[i].preserveAspect = true; hearts[i].raycastTarget = false;
                }
                var list = so.FindProperty("lifeHearts");
                list.arraySize = 3;
                for (var i = 0; i < 3; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = hearts[i];
                so.FindProperty("heartFull").objectReferenceValue = full;
                so.FindProperty("heartEmpty").objectReferenceValue = empty;
                so.ApplyModifiedPropertiesWithoutUndo();
                label.gameObject.SetActive(false);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                return $"Challenge HUD: {row.name} with 3 hearts at the lives label's place; HudView wired; label saved off";
            }
            finally
            {
                if (!string.IsNullOrEmpty(openScene) && openScene != scenePath) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            }
        }

        [MenuItem("Recreo/Tools/UI kit/Round Freeze buttons (Gameplay, Challenge)")]
        static void FreezeMenu() => Debug.Log("Freeze buttons: " + RoundFreezeButtons());

        /// The Freeze button keeps the round pixel base (its liquid meter is a circle): sets HudView's freeze button image
        /// in Gameplay and Challenge to Px_Circle, Simple, aspect kept. Safe to run again.
        public static string RoundFreezeButtons()
        {
            var round = LoadSprite(UiFolder + "Px_Circle.png");
            if (round == null) return "missing Px_Circle";
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();
            foreach (var path in new[] { "Assets/_Project/Scenes/Gameplay.unity", "Assets/_Project/Scenes/Challenge.unity" })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var hud = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Gameplay.HudView>(true)).FirstOrDefault();
                var button = hud != null ? new SerializedObject(hud).FindProperty("freezeButton").objectReferenceValue as Button : null;
                var image = button != null ? button.GetComponent<Image>() : null;
                if (image == null) { report.Add(Path.GetFileNameWithoutExtension(path) + " (no freeze button)"); continue; }
                image.sprite = round; image.type = Image.Type.Simple; image.preserveAspect = true;
                EditorUtility.SetDirty(image);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                report.Add(Path.GetFileNameWithoutExtension(path));
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return string.Join(", ", report);
        }

        static RectTransform Child(Transform parent, string name, System.Type component)
        {
            var found = parent.Find(name);
            if (found != null) return (RectTransform)found;
            var go = new GameObject(name, typeof(RectTransform), component) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static void Style(TMP_Text text, TMP_FontAsset font, float size, Color color)
        {
            if (text == null) return;
            text.font = font; text.fontSharedMaterial = font.material;
            text.enableAutoSizing = false; text.fontSize = size; text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
        }

        static void SetKey(GameObject go, string key)
        {
            var localized = go.GetComponent<Common.LocalizedText>();
            if (localized == null) return;
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// Adds or updates entries in both string tables (Malay values are drafts for the developer). Null when done.
        public static string SetStrings(Dictionary<string, (string ms, string en)> entries)
        {
            foreach (var (code, pick) in new (string, System.Func<(string ms, string en), string>)[] { ("ms", e => e.ms), ("en", e => e.en) })
            {
                var table = AssetDatabase.LoadAssetAtPath<ScriptableObject>($"Assets/_Project/Data/Localization/StringTable_{code}.asset");
                if (table == null) return "missing StringTable_" + code;
                var so = new SerializedObject(table);
                var list = so.FindProperty("entries");
                foreach (var pair in entries)
                {
                    SerializedProperty slot = null;
                    for (var i = 0; i < list.arraySize; i++)
                        if (list.GetArrayElementAtIndex(i).FindPropertyRelative("key").stringValue == pair.Key) { slot = list.GetArrayElementAtIndex(i); break; }
                    if (slot == null)
                    {
                        list.InsertArrayElementAtIndex(list.arraySize);
                        slot = list.GetArrayElementAtIndex(list.arraySize - 1);
                        slot.FindPropertyRelative("key").stringValue = pair.Key;
                    }
                    slot.FindPropertyRelative("value").stringValue = pick(pair.Value);
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(table);
            }
            AssetDatabase.SaveAssets();
            return null;
        }

        static int SetBox(Image image, Sprite sprite, bool lift)
        {
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.fillCenter = true;
            image.pixelsPerUnitMultiplier = 1f;
            if (lift)
            {
                var c = image.color;
                image.color = new Color(Mathf.Min(1f, c.r / BoxBody), Mathf.Min(1f, c.g / BoxBody), Mathf.Min(1f, c.b / BoxBody), c.a);
            }
            Mark(image);
            return 1;
        }

        internal static void Mark(Object o)
        {
            EditorUtility.SetDirty(o);
            if (PrefabUtility.IsPartOfPrefabInstance(o)) PrefabUtility.RecordPrefabInstancePropertyModifications(o);
        }
    }

    /// Import settings for the UI kit's sprites (Art/UI/Px_*.png), applied whenever one is imported.
    /// Since 23 Nov 2026 (D72) the files hold the cardboard kit (ArtSource/UI/make_cardboard_ui.py); only Px_Chalkboard
    /// is still the v1.8 pixel art. The pixel versions are in Archive/2026-11-23_pixel_ui_kit/.
    class PixelUiImport : AssetPostprocessor
    {
        // 9-slice borders in texture pixels: left, bottom, right, top (Unity's order). Must match make_cardboard_ui.py
        // (and make_pixel_ui.py for the chalkboard).
        static readonly Dictionary<string, Vector4> Borders = new()
        {
            { "Px_Box", new Vector4(22, 27, 22, 22) },
            { "Px_Card", new Vector4(22, 27, 22, 22) },
            { "Px_Chalkboard", new Vector4(24, 30, 24, 24) },
            { "Px_Cardboard", new Vector4(22, 27, 22, 22) },
            { "Px_Paper", new Vector4(22, 27, 22, 22) },
        };

        void OnPreprocessTexture()
        {
            // D108 (16 Dec 2026): the crumpled cardboard pictures (Art/UI/Cardboard/Cb_*.png, one per size, drawn Simple,
            // so no borders) take the same settings
            if (!assetPath.StartsWith("Assets/_Project/Art/UI/Px_") && !assetPath.StartsWith("Assets/_Project/Art/UI/Cardboard/Cb_")) return;
            var importer = (TextureImporter)assetImporter;
            var name = Path.GetFileNameWithoutExtension(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            // The cardboard sprites are smooth (drawn 4x and scaled down): bilinear. The chalkboard is still pixel art: point.
            importer.filterMode = name == "Px_Chalkboard" ? FilterMode.Point : FilterMode.Bilinear;
            importer.spriteBorder = Borders.TryGetValue(name, out var b) ? b : Vector4.zero;
            // Tiled images (the dashed cut lines repeat) need a full-rect mesh, or Unity warns and tiles wrongly.
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}
