using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D72 (23 Nov 2026): the cardboard UI, direction V "Kotak Stensil" of the v1.9 Figma set (the developer's pick).
    /// The kit's sprites were redrawn in place (ArtSource/UI/make_cardboard_ui.py), so every box, card and icon already
    /// has the cardboard shape; this tool gives every prefab and scene V's colours and fonts:
    /// - each tinted box gets its role from its v1.8 colour (yellow = go → green, mint = again → blue, coral = stop → red,
    ///   pale blue / grey = everything else → kraft card), with a few buttons named in RoleByName where the mockup differs;
    /// - boxes and cards draw Tiled (the dashed cut line repeats instead of stretching), small ones Sliced;
    /// - Pixelify Sans → Archivo (Medium, Bold), Press Start 2P → Saira Stencil One; button labels Archivo ExtraBold in
    ///   capitals, cream on green / blue / red, ink on kraft; the text colours move to V's ink, muted brown, green and gold;
    /// - since D97 (13 Dec 2026) a button's label and the icon on its face are a light tint of its colour on green, blue
    ///   and red, dark kraft on kraft (LabelColour).
    /// The chalkboard skill check keeps its colours (the developer, 23 Nov 2026: "Keep the chalkboard"), only its fonts
    /// change. Every change is made only where a value differs, so prefab instances keep inheriting, and running it again
    /// changes nothing. Recreo → Tools → UI kit → Apply the cardboard look (D72).
    public static class CardboardKitTool
    {
        // V's palette (Figma, direction V; also in GAME_SYSTEMS §10.11)
        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255), Muted = new(0x6A, 0x56, 0x42, 255),
            Cream = new(0xF6, 0xEB, 0xD6, 255), Green = new(0x2F, 0x6B, 0x3F, 255), Blue = new(0x2F, 0x5F, 0x8A, 255),
            BlueDark = new(0x1D, 0x3E, 0x5C, 255), Red = new(0xB2, 0x3B, 0x2A, 255), Gold = new(0xE8, 0xB2, 0x3E, 255),
            GoldDark = new(0xA9, 0x7C, 0x12, 255), Track = new(0xC1, 0xA4, 0x7E, 255),
            Kraft = new(0xDF, 0xC4, 0x97, 255); // Px_Card's body (make_cardboard_ui.py KRAFT)

        // D97 (13 Dec 2026): button labels and icons. A light tint of the box's own colour (cream mixed with 25 % of it) on
        // green, blue and red, dark kraft on kraft; the developer had asked for "the button colour but darker slightly",
        // which can't be read on green, blue or red (under 3:1), so they agreed the tint (NextUpdate.md 0.0000000, item 7).
        // Contrast: 3.8, 4.0 and 3.5 : 1 on green, blue and red; 6.6 : 1 on kraft.
        internal static readonly Color32 GreenTint = new(0xC4, 0xCB, 0xB0, 255), BlueTint = new(0xC4, 0xC8, 0xC3, 255),
            RedTint = new(0xE5, 0xBF, 0xAB, 255), DarkKraft = new(0x43, 0x3B, 0x2D, 255);

        enum Role { Keep, Primary, Secondary, Danger, Neutral, Gold, Ink, Paper, Track, SliderFill, Handle }

        // The v1.8 tints of Px_Box (RGB hex) and the role each one plays now.
        static readonly Dictionary<string, Role> BoxRoles = new()
        {
            { "FFC703", Role.Primary }, { "FFC803", Role.Primary },     // Play, Resume, Next, Save
            { "9ED9A3", Role.Secondary },                                  // Retry, Restart
            { "F59E94", Role.Danger }, { "FF9824", Role.Danger },        // Clear leaderboard, Confirm
            { "8FC9E6", Role.Neutral }, { "9BDAFA", Role.Neutral }, { "9BDBF9", Role.Neutral }, { "C9D6DF", Role.Neutral },
            { "2CAB9B", Role.SliderFill }, { "EBF1F6", Role.Track },
            { "294252", Role.Ink }, { "2A4253", Role.Ink },              // speech bubbles, the achievement toast
            { "F9FFFF", Role.Paper }, { "FFFFD5", Role.Paper }, { "FFFFFF", Role.Paper }, // fact panel, hint banner, input
            { "FFE80B", Role.Gold },                                       // highlights, the selected guide card
        };

        // Where the mockup gives a button another role than its v1.8 colour family.
        static readonly Dictionary<string, Role> RoleByName = new()
        {
            { "EndButton", Role.Danger },          // Tamatkan permainan: red, as in the Pause mockup
            { "ResetButton", Role.Neutral },       // Set semula kemajuan: kraft, as in the Settings mockup (it asks first)
            { "JourneyButton", Role.Primary },     // D93 (10 Dec 2026): the main menu's Journey tile is green, like Play
            { "ChallengeButton", Role.Neutral },   // and its Challenge tile kraft (the developer's choice; once a mode card)
            { "NewBestBadge", Role.Gold },
            { "HowToPlayButton", Role.Secondary }, // Cara bermain: blue beside the green Main, as in the Main menu mockup
        };

        // Colours the game's views apply at run time (their serialized fields): type.field, its v1.8 value (RGB hex) and
        // V's value. Only a field still holding its v1.8 value is changed. Circles (rank badges, the language buttons'
        // boxes) are lifted like the boxes; icons and text are not. BinView's in-world colours stay.
        static readonly (string type, string field, string from, Color to)[] Fields =
        {
            ("AchievementRowView", "unlockedColor", "42A147", (Color)Green), ("AchievementRowView", "lockedColor", "8C949E", new Color32(0xB3, 0x98, 0x74, 255)),
            ("FeedbackView", "correctColor", "42A147", (Color)Green), ("FeedbackView", "incorrectColor", "DB4236", (Color)Red),
            ("GuideCardView", "lockedBackground", "DBE0E6", new Color32(221, 213, 213, 255)), // × kraft = V's locked board (C1A47E)
            ("GuideCardView", "lockedStrip", "B2B8BF", new Color32(0xAE, 0x8F, 0x62, 255)),
            ("GuideCardView", "unlockedIconColor", "B2BDC7", new Color32(0xB3, 0x98, 0x74, 255)), ("GuideCardView", "lockedIconColor", "737A85", (Color)Muted),
            ("RecyclingGuideView", "placeholderIconColor", "B2BDC7", new Color32(0xB3, 0x98, 0x74, 255)), ("RecyclingGuideView", "lockedIconColor", "737A85", (Color)Muted),
            ("HudView", "timerColor", "263D4C", (Color)Ink), ("HudView", "timerWarningColor", "DB4236", (Color)Red), ("HudView", "lifeLostColor", "DB4236", (Color)Red),
            ("LeaderboardView", "goldColor", "FFC73D", Lift(Gold, 1f)), ("LeaderboardView", "silverColor", "C9D1D9", Lift(new Color32(0xC6, 0xC1, 0xB8, 255), 1f)),
            ("LeaderboardView", "bronzeColor", "D9A36B", Lift(new Color32(0xBC, 0x84, 0x52, 255), 1f)), ("LeaderboardView", "otherColor", "E3E8ED", Lift(Track, 1f)),
            ("ResultsView", "starOnColor", "FFC226", (Color)Gold), ("ResultsView", "starOffColor", "CCCCCC", new Color32(0xB3, 0x98, 0x74, 255)),
            ("SettingsView", "selectedColor", "FFB803", Lift(Green, 1f)), ("SettingsView", "unselectedColor", "D9DEE3", Lift(Track, 1f)),
            // D97: the language buttons' labels, from cream and ink to the green tint and dark kraft
            ("SettingsView", "selectedLabelColor", "F6EBD6", (Color)GreenTint), ("SettingsView", "unselectedLabelColor", "2A1D11", (Color)DarkKraft),
        };

        static readonly Dictionary<string, Role> CircleRoles = new() { { "263D4C", Role.Handle }, { "FFCC33", Role.Gold } };

        // Icon tints (icons are white line art): v1.8 colour → V colour.
        static readonly Dictionary<string, Color32> IconColours = new()
        {
            { "263D4C", Ink }, { "299E8F", Green }, { "FF9E0D", Gold }, { "FFC226", Gold }, { "FFB80D", Gold },
        };

        // Text colours outside buttons: v1.8 → V. Anything not listed keeps its colour (HUD accents, chalk, white on dark).
        static readonly Dictionary<string, Color32> TextColours = new()
        {
            { "263D4C", Ink }, { "2C1E12", Ink }, { "299E8F", Green }, { "4A5D6A", Muted }, { "5B6B76", Muted },
            { "5F6B73", Muted }, { "8A5A00", GoldDark }, { "B07A00", GoldDark }, { "DB4236", Red }, { "CCE6E6", Gold },
        };

        const float BoxBody = 235f / 255f; // Px_Box's grey body: a tint is divided by it so the body shows the tint itself
        const float TiledMinWidth = 70f, TiledMinHeight = 60f; // smaller boxes draw Sliced (a tiled middle would be cut)

        // The v1.8 pixel fonts (D68), matched by name; their assets are archived once nothing uses them.
        const string PixelBody = "PixelifySans SDF", PixelBold = "PixelifySans Bold SDF", PixelTitle = "PressStart2P SDF";
        const string OldButtonFont = "Archivo ExtraBold SDF";   // the button words' font until D97

        class Kit
        {
            public Sprite box, card, paper, circle;
            public TMP_FontAsset body, bold, button, title;
            public readonly List<string> log = new();
        }

        [MenuItem("Recreo/Tools/UI kit/Apply the cardboard look (D72)")]
        static void ApplyMenu() => Debug.Log("Cardboard look: " + ApplyAll(false));

        [MenuItem("Recreo/Tools/UI kit/Report what the cardboard look would change")]
        static void ReportMenu() => Debug.Log("Cardboard look (dry run): " + ApplyAll(true));

        /// Applies V to every prefab under Assets/_Project and every scene in Assets/_Project/Scenes, then reopens the
        /// scene that was open. With dryRun nothing is saved; the report lists what would change.
        public static string ApplyAll(bool dryRun)
        {
            var kit = LoadKit(out var missing);
            if (kit == null) return "missing: " + missing;
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();

            foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var n = ApplyTo(root, kit, Path.GetFileNameWithoutExtension(path));
                    if (n == 0) continue;
                    if (!dryRun) PrefabUtility.SaveAsPrefabAsset(root, path);
                    report.Add($"{Path.GetFileNameWithoutExtension(path)} {n}");
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            foreach (var path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                Reload(kit); // opening a scene unloads assets the closed one used: take fresh references
                var n = scene.GetRootGameObjects().Sum(r => ApplyTo(r, kit, scene.name));
                if (n == 0) continue;
                if (!dryRun) EditorSceneManager.SaveScene(scene);
                report.Add($"{scene.name} {n}");
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            foreach (var line in kit.log) Debug.Log("[Cardboard] " + line);
            return (report.Count == 0 ? "nothing to change" : "changed " + string.Join(", ", report)) + (dryRun ? " (dry run: nothing saved)" : "");
        }

        static Kit LoadKit(out string missing)
        {
            var k = new Kit();
            Reload(k);
            var gaps = new List<string>();
            if (k.box == null) gaps.Add("Px_Box"); if (k.card == null) gaps.Add("Px_Card"); if (k.paper == null) gaps.Add("Px_Paper"); if (k.circle == null) gaps.Add("Px_Circle");
            if (k.body == null || k.bold == null || k.button == null || k.title == null) gaps.Add("the Patrick Hand / Archivo / Saira font assets (run Create font assets first)");
            missing = string.Join(", ", gaps);
            return gaps.Count == 0 ? k : null;
        }

        static void Reload(Kit k)
        {
            TMP_FontAsset Font(string path) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            k.box = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Box.png");
            k.card = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Card.png");
            k.paper = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Paper.png");
            k.circle = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Circle.png");
            k.body = Font(UiKitTool.BodyFont); k.bold = Font(UiKitTool.BodyBoldFont);
            k.button = Font(UiKitTool.ButtonFont); k.title = Font(UiKitTool.TitleFont);
        }

        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        static int ApplyTo(GameObject root, Kit kit, string where)
        {
            var changes = 0;
            // 1. Boxes, cards and circles.
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                var s = image.sprite;
                if (s == null) continue;
                if (s == kit.box)
                {
                    var role = BoxRoles.TryGetValue(Hex(image.color), out var r) ? r : Role.Keep;
                    if (role != Role.Keep && RoleByName.TryGetValue(image.name, out var named)) role = named;
                    // A slider's background is its track and its fill blue; outside a slider those colours are a kraft
                    // card and a green badge (Rank up).
                    var inSlider = image.GetComponentInParent<Slider>(true) != null;
                    if (role == Role.Track && !inSlider) role = Role.Neutral;
                    if (role == Role.SliderFill && !inSlider) role = Role.Primary;
                    if (role != Role.Keep && Board(image, role, kit)) { changes++; kit.log.Add($"{where}:{image.name} box → {role}"); }
                }
                else if (s == kit.card)
                {
                    // Cards were cream; they are kraft now (white tint). Make them tile like the boxes.
                    if (TileMode(image) != image.type) { image.type = TileMode(image); image.pixelsPerUnitMultiplier = 1f; UiKitTool.Mark(image); changes++; }
                }
                else if (s == kit.circle && CircleRoles.TryGetValue(Hex(image.color), out var cr))
                {
                    var c = Lift(cr == Role.Handle ? BlueDark : Gold, image.color.a);
                    if (image.color != c) { image.color = c; UiKitTool.Mark(image); changes++; kit.log.Add($"{where}:{image.name} circle → {cr}"); }
                }
                else if ((s.name.StartsWith("Px_Icon") || s.name == "Px_Ring") && IconColours.TryGetValue(Hex(image.color), out var ic)
                         && image.GetComponentInParent<Gameplay.SkillCheckPanelView>(true) == null)
                {
                    var c = (Color)ic; c.a = image.color.a;
                    if (image.color != c) { image.color = c; UiKitTool.Mark(image); changes++; kit.log.Add($"{where}:{image.name} {s.name} → #{Hex(c)}"); }
                }
            }
            // 2. Text: fonts, then colours (labels follow their button's final look).
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                var button = text.GetComponentInParent<Button>(true);
                var buttonImage = button != null ? button.GetComponent<Image>() : null;
                var onBoard = buttonImage != null && IsBoard(buttonImage.sprite, kit);
                // The main menu's hover labels are hand-written in Patrick Hand, not capitals (MenuTooltipTool, 12 Dec 2026).
                var inTooltip = text.transform.parent != null && text.transform.parent.name == "Tooltip";
                // Since D96 kit.body is Patrick Hand: a hover label in it stays (it is not a button label).
                var isLabel = onBoard && text.name == "Label" && !inTooltip;
                var changed = false;

                // Fonts are matched by name: opening a scene unloads the fonts no open scene uses, so a reference
                // loaded before (kit.pixelTitle) may no longer be the object the next scene's texts point to.
                var current = text.font != null ? text.font.name : "";
                TMP_FontAsset font = null;
                // D97: every text in Archivo ExtraBold (the button words, the guide's tabs, the town's "!", the island's
                // sign) moves to the hand-written button font, 1.15 × bigger on the canvas (a 3D text fits its own box)
                var fromArchivo = current == OldButtonFont;
                if (fromArchivo) font = kit.button;
                else if (current == PixelTitle) font = kit.title;
                else if (current == PixelBold) font = kit.bold;
                else if (current == PixelBody) font = isLabel ? kit.button : text.name == "Name" && onBoard ? kit.bold : kit.body;
                else if (isLabel && current == kit.body.name) font = kit.button;
                if (font != null && current != font.name)
                {
                    var hadDefault = text.fontSharedMaterial == null || text.font == null || text.fontSharedMaterial == text.font.material;
                    if (!hadDefault) kit.log.Add($"{where}:{text.name} had material preset {text.fontSharedMaterial.name}: now the font's own");
                    text.font = font;
                    text.fontSharedMaterial = font.material;
                    if (fromArchivo && text is TextMeshProUGUI)
                    {
                        float Scaled(float size) => Mathf.Round(size * UiKitTool.ButtonMarkerScale * 2f) / 2f;
                        text.fontSize = Scaled(text.fontSize);
                        text.fontSizeMax = Scaled(text.fontSizeMax);
                        text.fontSizeMin = Scaled(text.fontSizeMin);
                    }
                    changed = true;
                }
                // A prefab instance can keep an override of the old font's material while its font now comes from the
                // prefab: the text would draw from the wrong atlas.
                var material = text.fontSharedMaterial != null ? text.fontSharedMaterial.name : "";
                if (text.font != null && (material.StartsWith("PixelifySans") || material.StartsWith("PressStart2P")))
                {
                    text.fontSharedMaterial = text.font.material;
                    changed = true;
                }
                // D97: a word in the marker font is written as it is in the string tables (until then the labels were
                // capitals, spaced 2) and not drawn bold: Permanent Marker is thick already
                const FontStyles Shouting = FontStyles.UpperCase | FontStyles.Bold;
                if ((isLabel || fromArchivo) && text.font != null && text.font.name == kit.button.name && ((text.fontStyle & Shouting) != 0 || text.characterSpacing != 0f))
                {
                    text.fontStyle &= ~Shouting;
                    text.characterSpacing = 0f;
                    changed = true;
                }

                Color32? colour = null;
                // a hover label sits on its own kraft card, not on the button's face: it keeps its ink
                if (onBoard && !inTooltip) colour = LabelColour(buttonImage, kit);
                else if (TextColours.TryGetValue(Hex(text.color), out var tc)) colour = tc;
                if (colour.HasValue)
                {
                    var c = (Color)colour.Value; c.a = text.color.a;
                    if (text.color != c) { text.color = c; changed = true; }
                }
                if (changed) { UiKitTool.Mark(text); changes++; }
            }
            // 2b. D97: an icon on a button's face takes its label's colour (the tint on green, blue and red, dark kraft on
            // kraft). Only an icon that is a direct child of the button: a hover card's or a chip's pictures keep theirs.
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                var s = image.sprite;
                if (s == null || !s.name.StartsWith("Px_Icon")) continue;
                var parent = image.transform.parent;
                var button = parent != null ? parent.GetComponent<Button>() : null;
                var board = button != null ? button.GetComponent<Image>() : null;
                if (board == null || !IsBoard(board.sprite, kit)) continue;
                if (image.GetComponentInParent<Gameplay.SkillCheckPanelView>(true) != null) continue;
                // the Freeze meter (D62) is not a labelled button: HudView tints its snowflake at run time (ready / charging)
                if (button.name == "FreezeButton") continue;
                var c = (Color)LabelColour(board, kit); c.a = image.color.a;
                if (image.color == c) continue;
                image.color = c; UiKitTool.Mark(image); changes++;
                kit.log.Add($"{where}:{parent.name}/{image.name} icon → #{Hex(c)}");
            }
            // 3. The colours the views apply at run time.
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null) continue;
                var typeName = mb.GetType().Name;
                SerializedObject so = null;
                foreach (var (type, field, from, to) in Fields)
                {
                    if (type != typeName) continue;
                    so ??= new SerializedObject(mb);
                    var p = so.FindProperty(field);
                    if (p == null || p.propertyType != SerializedPropertyType.Color || Hex(p.colorValue) != from) continue;
                    p.colorValue = to;
                    changes++;
                    kit.log.Add($"{where}:{typeName}.{field} → #{Hex(to)}");
                }
                if (so != null && so.hasModifiedProperties)
                {
                    so.ApplyModifiedPropertiesWithoutUndo();
                    UiKitTool.Mark(mb);
                }
            }
            // 4. The language buttons' labels: cream on the chosen (green) one, ink on the other (SettingsView swaps them).
            foreach (var settings in root.GetComponentsInChildren<Recreo.Settings.SettingsView>(true))
            {
                var so = new SerializedObject(settings);
                foreach (var (button, label) in new[] { ("malayButton", "malayLabel"), ("englishButton", "englishLabel") })
                {
                    var b = so.FindProperty(button).objectReferenceValue as Button;
                    var l = so.FindProperty(label);
                    if (b == null || l == null || l.objectReferenceValue != null) continue;
                    l.objectReferenceValue = b.GetComponentInChildren<TMP_Text>(true);
                    changes++;
                }
                if (so.hasModifiedProperties) { so.ApplyModifiedPropertiesWithoutUndo(); UiKitTool.Mark(settings); }
            }
            // 5. An input field keeps a font of its own (applied to its texts when set from code).
            foreach (var input in root.GetComponentsInChildren<TMP_InputField>(true))
            {
                if (input.fontAsset == null || (input.fontAsset.name != PixelBody && input.fontAsset.name != PixelBold)) continue;
                var so = new SerializedObject(input);
                so.FindProperty("m_GlobalFontAsset").objectReferenceValue = kit.body;
                so.ApplyModifiedPropertiesWithoutUndo();
                changes++;
            }
            return changes;
        }

        [MenuItem("Recreo/Tools/UI kit/Add HUD chips (Gameplay, Challenge)")]
        static void ChipsMenu() => Debug.Log("HUD chips: " + AddHudChips());

        /// The V mockup puts the HUD's score, timer and level on small kraft chips, so the ink text reads over any part
        /// of the 3D scene. Each chip is a sibling Image just behind its label (not its parent: HudView moves the level
        /// label and hides labels by switching them off), sized for the longest text the label shows in either
        /// language, so it never has to resize at run time. A label that is saved off (Challenge's level label, replaced
        /// by the hearts) gets no chip. Safe to run again: existing chips are resized, not duplicated.
        public static string AddHudChips()
        {
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();
            // field on HudView → the widest texts it shows (both languages)
            var samples = new (string field, string[] texts)[]
            {
                // even-width digits, as HudView shows them since D96
                ("scoreLabel", new[] { Common.EvenDigits.InText("Skor: 8888"), Common.EvenDigits.InText("Score: 8888") }),
                ("timerLabel", new[] { Common.EvenDigits.InText("8:88") }),
                ("levelLabel", new[] { "Tahap 3", "Level 3" }),
            };
            foreach (var path in new[] { "Assets/_Project/Scenes/Gameplay.unity", "Assets/_Project/Scenes/Challenge.unity" })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var card = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Card.png");
                var hud = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Gameplay.HudView>(true)).FirstOrDefault();
                if (hud == null || card == null) { report.Add(scene.name + ": no HudView or Px_Card"); continue; }
                var so = new SerializedObject(hud);
                var made = new List<string>();
                foreach (var (field, texts) in samples)
                {
                    var label = so.FindProperty(field)?.objectReferenceValue as TMP_Text;
                    if (label == null || !label.gameObject.activeSelf) continue;
                    var rt = label.rectTransform;
                    var parent = (RectTransform)rt.parent;
                    var chipName = label.name + "Chip";
                    var chip = parent.Find(chipName) as RectTransform;
                    if (chip == null)
                    {
                        var go = new GameObject(chipName, typeof(RectTransform), typeof(Image)) { layer = label.gameObject.layer };
                        chip = (RectTransform)go.transform;
                        chip.SetParent(parent, false);
                    }
                    // Just behind the label (drawn first). Moving a later sibling to the label's index lands it before the
                    // label, but an earlier one lands after it, so check and move again.
                    chip.SetSiblingIndex(rt.GetSiblingIndex());
                    if (chip.GetSiblingIndex() > rt.GetSiblingIndex()) chip.SetSiblingIndex(rt.GetSiblingIndex());
                    var width = texts.Max(t => label.GetPreferredValues(t).x);
                    var height = label.fontSize * 1.25f;
                    const float padX = 22f, padY = 14f; // 22 = the board's 9-slice border, so the text clears the cut line
                    chip.anchorMin = rt.anchorMin; chip.anchorMax = rt.anchorMax;
                    chip.sizeDelta = new Vector2(width + padX * 2f, height + padY * 2f);
                    // Where the text starts (left-aligned), ends (right-aligned) or sits (centred), in the label's rect.
                    var r = rt.rect;
                    var align = label.alignment;
                    var left = align == TextAlignmentOptions.MidlineLeft || align == TextAlignmentOptions.Left || align == TextAlignmentOptions.TopLeft;
                    var right = align == TextAlignmentOptions.MidlineRight || align == TextAlignmentOptions.Right || align == TextAlignmentOptions.TopRight;
                    var x = left ? r.xMin + label.margin.x - padX : right ? r.xMax - label.margin.z + padX : r.center.x;
                    chip.pivot = new Vector2(left ? 0f : right ? 1f : 0.5f, 0.5f);
                    // the board's lip (5 units) sits below its body: lower the chip a little so the text is centred on the body
                    // (the label's rect is measured from its pivot, which sits at its anchoredPosition; the chip shares its anchors)
                    chip.anchoredPosition = rt.anchoredPosition + new Vector2(x, r.center.y - 3f);
                    var image = chip.GetComponent<Image>();
                    image.sprite = card; image.type = chip.sizeDelta.x >= 70f && chip.sizeDelta.y >= 60f ? Image.Type.Tiled : Image.Type.Sliced;
                    image.color = Color.white; image.raycastTarget = false; image.pixelsPerUnitMultiplier = 1f;
                    // a soft dark text shadow smudges ink lettering on kraft
                    var shadow = label.GetComponent<Common.UiTextShadow>();
                    if (shadow != null && shadow.enabled) { shadow.enabled = false; EditorUtility.SetDirty(shadow); }
                    EditorUtility.SetDirty(chip); EditorUtility.SetDirty(image);
                    made.Add($"{chipName} {chip.sizeDelta.x:F0}x{chip.sizeDelta.y:F0}");
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                report.Add($"{scene.name}: {string.Join(", ", made)}");
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return string.Join("; ", report);
        }

        [MenuItem("Recreo/Tools/UI kit/Version label (MainMenu, open scene)")]
        static void VersionLabelMenu() => Debug.Log("Version label: " + VersionLabel());

        /// D87 (2 Dec 2026, the developer: "Add a version number on bottom left of main menu interface. Use a proper font
        /// to make it look nice.", then "Remove the box interface for the version number, just text would be fine"): the
        /// main menu's version label is plain text in the kit's title font (Saira Stencil One, a little letter spacing) at
        /// the bottom left: cream with an ink outline, like the kit's button labels, so it reads over the pavement and the
        /// dark leaf litter in that corner alike. The outline is a saved material preset (VersionOutlineMaterial). A kraft
        /// chip behind it was tried first and removed the same day; running this again takes the label off an old
        /// "VersionChip" and deletes the chip. Run with MainMenu open; safe to run again.
        public static string VersionLabel()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != "Assets/_Project/Scenes/MainMenu.unity") return "open the MainMenu scene first";
            var view = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MainMenu.MainMenuView>(true)).FirstOrDefault();
            var label = view != null ? new SerializedObject(view).FindProperty("versionLabel").objectReferenceValue as TextMeshProUGUI : null;
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitTool.TitleFont);
            if (label == null || font == null) return "missing MainMenuView.versionLabel or " + UiKitTool.TitleFont;

            var rt = label.rectTransform;
            var removed = "";
            if (rt.parent != null && rt.parent.name == "VersionChip")
            {
                var chip = rt.parent;
                var index = chip.GetSiblingIndex();
                Undo.SetTransformParent(rt, chip.parent, "Version label");
                rt.SetSiblingIndex(index);
                Undo.DestroyObjectImmediate(chip.gameObject);
                removed = ", VersionChip removed";
            }
            Undo.RecordObject(rt, "Version label");
            // bottom left, clear of the screen edge (the Quit button mirrors it at the bottom right)
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.zero;
            rt.anchoredPosition = new Vector2(28f, 24f);
            rt.sizeDelta = new Vector2(300f, 48f);

            Undo.RecordObject(label, "Version label");
            label.font = font; label.fontSharedMaterial = OutlinePreset(font);
            label.fontSize = 34f; label.enableAutoSizing = false; label.fontStyle = FontStyles.Normal;
            label.characterSpacing = 4f; label.color = Cream; label.alignment = TextAlignmentOptions.BottomLeft;
            label.textWrappingMode = TextWrappingModes.NoWrap; label.margin = Vector4.zero; label.raycastTarget = false;

            EditorUtility.SetDirty(rt); EditorUtility.SetDirty(label);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            var missing = label.text.Where(c => !font.HasCharacter(c, false, true)).ToArray();
            return $"'{label.text}' in {font.name} {label.fontSize}{removed}"
                + (missing.Length > 0 ? $"; WARNING: the font lacks '{new string(missing)}'" : "");
        }

        const string VersionOutlineMaterial = "Assets/_Project/Art/Materials/Fonts/SairaStencilOne SDF Version Outline.mat";

        // A TMP material preset: the font's own material with an ink outline. Saved as an asset (not made at run time),
        // so Edit Mode shows it; made once and updated in place when run again.
        static Material OutlinePreset(TMP_FontAsset font)
        {
            var preset = AssetDatabase.LoadAssetAtPath<Material>(VersionOutlineMaterial);
            if (preset == null)
            {
                preset = new Material(font.material) { name = Path.GetFileNameWithoutExtension(VersionOutlineMaterial) };
                AssetDatabase.CreateAsset(preset, VersionOutlineMaterial);
            }
            else preset.CopyPropertiesFromMaterial(font.material);
            preset.SetColor("_OutlineColor", Ink);
            preset.SetFloat("_OutlineWidth", 0.24f);
            preset.SetFloat("_FaceDilate", 0.12f); // keeps the cream face as thick as before the outline ate into it
            preset.EnableKeyword("OUTLINE_ON");
            EditorUtility.SetDirty(preset);
            AssetDatabase.SaveAssets();
            return preset;
        }

        [MenuItem("Recreo/Tools/UI kit/Cardboard Freeze buttons (Gameplay, Challenge)")]
        static void CardboardFreezeMenu() => Debug.Log("Freeze buttons: " + CardboardFreezeButtons());

        /// The Freeze button in the cardboard kit (1 Dec 2026, the developer: the round blue button "look ugly and doesn't
        /// fit the game art style"; designed in Figma beside direction V, frame "Tutorial cursor & Freeze (D81, 1 Dec
        /// 2026)"): the same kraft card as the Pause button (Px_Card, Tiled), the icy liquid rising inside its dashed cut
        /// line (Liquid: Px_FreezeTank, the cut line's rounded square, with M_LiquidFill), a thin ink snowflake
        /// (Px_IconSnowflakeLine, tinted ink: faint while charging, full when ready), the countdown in ink, and a
        /// rounded-square glow when ready (Px_FreezeGlow). Colours: PlayFieldConfig → Freeze liquid, surface and ready
        /// glow, and HudView → Freeze charging/ready icon colours. Replaces UiKitTool's "Round Freeze buttons" (D68).
        /// Safe to run again; saves both scenes and the config.
        public static string CardboardFreezeButtons()
        {
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var card = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Card.png");
            var tank = SpriteAt(UiKitTool.UiFolder + "Px_FreezeTank.png");
            var snow = SpriteAt(UiKitTool.UiFolder + "Px_IconSnowflakeLine.png");
            var glow = SpriteAt(UiKitTool.UiFolder + "Px_FreezeGlow.png");
            if (card == null || tank == null || snow == null || glow == null)
                return "missing sprite: Px_Card, Px_FreezeTank, Px_IconSnowflakeLine or Px_FreezeGlow";

            // The liquid and glow colours (Figma: liquid #8CC4EE to #5E9FD8, surface #DDF1FF)
            var config = AssetDatabase.LoadAssetAtPath<Data.PlayFieldConfig>("Assets/_Project/Data/Config/PlayFieldConfig.asset");
            if (config != null)
            {
                var cso = new SerializedObject(config);
                cso.FindProperty("freezeLiquidColor").colorValue = new Color32(0x78, 0xB4, 0xE6, 0xF5);
                cso.FindProperty("freezeSurfaceColor").colorValue = new Color32(0xDD, 0xF1, 0xFF, 0xFF);
                cso.FindProperty("freezeReadyGlowColor").colorValue = new Color32(0x7C, 0xC8, 0xFF, 0xE6);
                cso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(config);
            }

            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();
            foreach (var path in new[] { "Assets/_Project/Scenes/Gameplay.unity", "Assets/_Project/Scenes/Challenge.unity" })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var hud = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Gameplay.HudView>(true)).FirstOrDefault();
                if (hud == null) { report.Add(scene.name + ": no HudView"); continue; }
                var so = new SerializedObject(hud);
                var button = so.FindProperty("freezeButton")?.objectReferenceValue as Button;
                var liquid = so.FindProperty("freezeLiquid")?.objectReferenceValue as Image;
                var glowImage = so.FindProperty("freezeGlow")?.objectReferenceValue as Image;
                var label = so.FindProperty("freezeLabel")?.objectReferenceValue as TMP_Text;
                var iconGo = so.FindProperty("freezeIcon")?.objectReferenceValue as GameObject;
                var pause = so.FindProperty("pauseButton")?.objectReferenceValue as Button;
                if (button == null || liquid == null) { report.Add(scene.name + ": no Freeze button or liquid"); continue; }

                // the card: as the Pause button (Px_Card, Tiled, white, same size)
                var baseImage = button.GetComponent<Image>();
                baseImage.sprite = card; baseImage.type = Image.Type.Tiled; baseImage.pixelsPerUnitMultiplier = 1f;
                baseImage.color = Color.white; baseImage.fillCenter = true;
                var rect = (RectTransform)button.transform;
                if (pause != null) rect.sizeDelta = ((RectTransform)pause.transform).sizeDelta;
                EditorUtility.SetDirty(baseImage); EditorUtility.SetDirty(rect);

                // the liquid inside the dashed cut line, which sits 7 of 112 px in on each side
                var inset = rect.sizeDelta.x * 7f / 112f;
                liquid.sprite = tank; liquid.type = Image.Type.Simple; liquid.preserveAspect = false;
                var lr = liquid.rectTransform;
                lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.pivot = new Vector2(0.5f, 0.5f);
                lr.offsetMin = new Vector2(inset, inset); lr.offsetMax = new Vector2(-inset, -inset);
                EditorUtility.SetDirty(liquid); EditorUtility.SetDirty(lr);

                // the snowflake: a thin ink line icon, placed like the Pause icon
                var icon = iconGo != null ? iconGo.GetComponent<Image>() : null;
                if (icon != null)
                {
                    icon.sprite = snow; icon.preserveAspect = true;
                    var ir = icon.rectTransform;
                    Image pauseIcon = null;
                    if (pause != null)
                        foreach (var img in pause.GetComponentsInChildren<Image>(true))
                            if (img.gameObject != pause.gameObject) { pauseIcon = img; break; }
                    if (pauseIcon != null)
                    {
                        var pr = pauseIcon.rectTransform;
                        ir.anchorMin = pr.anchorMin; ir.anchorMax = pr.anchorMax; ir.offsetMin = pr.offsetMin; ir.offsetMax = pr.offsetMax;
                    }
                    icon.color = new Color32(0x2A, 0x1D, 0x11, 0xFF);
                    EditorUtility.SetDirty(icon); EditorUtility.SetDirty(ir);
                }
                so.FindProperty("freezeChargingIcon").colorValue = new Color32(0x2A, 0x1D, 0x11, 0x8C);
                so.FindProperty("freezeReadyIcon").colorValue = new Color32(0x2A, 0x1D, 0x11, 0xFF);
                so.ApplyModifiedPropertiesWithoutUndo();

                if (label != null) { label.color = new Color32(0x2A, 0x1D, 0x11, 0xFF); EditorUtility.SetDirty(label); }

                // the ready glow: a soft rounded square round the card (Px_FreezeGlow holds the card's 124 of 176 px)
                if (glowImage != null)
                {
                    glowImage.sprite = glow; glowImage.preserveAspect = true;
                    var gr = glowImage.rectTransform;
                    gr.sizeDelta = rect.sizeDelta * (176f / 112f);
                    gr.anchoredPosition = rect.anchoredPosition;
                    EditorUtility.SetDirty(glowImage); EditorUtility.SetDirty(gr);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                report.Add($"{scene.name}: card {rect.sizeDelta.x:F0}, liquid inset {inset:F1}, icon {(icon != null ? "ink" : "missing")}, glow {(glowImage != null ? "yes" : "none")}");
            }
            AssetDatabase.SaveAssets();
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return string.Join("; ", report);
        }

        // A PNG made into a single, uncompressed-alpha UI sprite (the Figma exports arrive as Default textures).
        static Sprite SpriteAt(string path)
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer &&
                (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        }

        /// A button's label (and, since D97, its icon) colour. D97 (13 Dec 2026): a light tint of the box's colour on green,
        /// blue and red, dark kraft on kraft, paper and the light kraft track (the unchosen language button). Other boxes
        /// as before D97: cream on dark ones (the guide's category tabs, ink), ink on light ones (gold).
        static Color32 LabelColour(Image board, Kit kit) => LabelColour(board, kit.box, kit.card, kit.paper);

        /// For other builders (IconButtonTool): the kit's sprites are loaded here.
        internal static Color32 LabelColourFor(Image board) => LabelColour(board,
            UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Box.png"), UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Card.png"),
            UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Paper.png"));

        static Color32 LabelColour(Image board, Sprite box, Sprite card, Sprite paper)
        {
            if (board.sprite == card || board.sprite == paper) return DarkKraft;
            var crumpled = IsCrumpled(board.sprite);
            if (board.sprite != box && !crumpled) return Ink;
            var rgb = Hex(board.color);
            if (rgb == Hex(Lift(Green, 1f))) return GreenTint;
            if (rgb == Hex(Lift(Blue, 1f))) return BlueTint;
            if (rgb == Hex(Lift(Red, 1f))) return RedTint;
            if (rgb == Hex(Lift(Track, 1f))) return DarkKraft;
            if (crumpled && rgb == Hex(Lift(Kraft, 1f))) return DarkKraft; // a kraft button on D108's grey cardboard
            var c = board.color * BoxBody;
            var luminance = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
            return luminance < 0.45f ? Cream : Ink;
        }

        /// A button face whose words and icon follow LabelColour: the kit's boxes, cards and paper, and since D108
        /// (16 Dec 2026) the crumpled cardboard pictures.
        static bool IsBoard(Sprite s, Kit kit) => s != null && (s == kit.box || s == kit.card || s == kit.paper || IsCrumpled(s));

        /// D108 (16 Dec 2026): the crumpled cardboard pictures (Art/UI/Cardboard/Cb_*.png, CrumpledCardboardTool) are
        /// grey like Px_Box and tinted the same way; a kraft button takes the kraft colour (KraftTint).
        internal static bool IsCrumpled(Sprite s) => s != null && s.name.StartsWith("Cb_");

        /// The kraft card's colour (Px_Card's body, #DFC497) as a tint for the grey crumpled cardboard.
        internal static Color KraftTint(float alpha) => Lift(Kraft, alpha);

        /// Locked card colour (Px_Card's muted board, #C1A47E) as a tint for the grey crumpled cardboard.
        internal static Color TrackTint(float alpha) => Lift(Track, alpha);

        /// Warm cream paper (#F6EBD6) as a tint for the light-grey crumpled paper (median grey 240/255).
        internal static Color PaperTint(float alpha) => new(1f, 235f / 240f, 214f / 240f, alpha);

        /// Any kit colour as a tint for a grey box (divided by the box body).
        internal static Color TintFor(Color32 c, float alpha) => Lift(c, alpha);

        static bool Board(Image image, Role role, Kit kit)
        {
            var alpha = image.color.a;
            Sprite sprite; Color colour;
            switch (role)
            {
                case Role.Primary: sprite = kit.box; colour = Lift(Green, alpha); break;
                case Role.Secondary: sprite = kit.box; colour = Lift(Blue, alpha); break;
                case Role.SliderFill: sprite = kit.box; colour = Lift(Blue, alpha); break;
                case Role.Danger: sprite = kit.box; colour = Lift(Red, alpha); break;
                case Role.Gold: sprite = kit.box; colour = Lift(Gold, alpha); break;
                case Role.Ink: sprite = kit.box; colour = Lift(Ink, alpha); break;
                case Role.Track: sprite = kit.box; colour = Lift(Track, alpha); break;
                case Role.Neutral: sprite = kit.card; colour = new Color(1f, 1f, 1f, alpha); break;
                case Role.Paper: sprite = kit.paper; colour = new Color(1f, 1f, 1f, alpha); break;
                default: return false;
            }
            // Slider parts are thin: Sliced; everything else tiles when it is big enough.
            var type = role == Role.SliderFill || role == Role.Track ? Image.Type.Sliced : TileMode(image);
            if (image.sprite == sprite && image.color == colour && image.type == type) return false;
            image.sprite = sprite; image.color = colour; image.type = type; image.fillCenter = true; image.pixelsPerUnitMultiplier = 1f;
            UiKitTool.Mark(image);
            return true;
        }

        static Image.Type TileMode(Image image)
        {
            var size = image.rectTransform.rect.size;
            return size.x >= TiledMinWidth && size.y >= TiledMinHeight ? Image.Type.Tiled : Image.Type.Sliced;
        }

        static Color Lift(Color32 c, float alpha) =>
            new(Mathf.Min(1f, c.r / 255f / BoxBody), Mathf.Min(1f, c.g / 255f / BoxBody), Mathf.Min(1f, c.b / 255f / BoxBody), alpha);
    }
}
