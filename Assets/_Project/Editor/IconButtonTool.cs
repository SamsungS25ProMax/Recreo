using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Gameplay;
using Recreo.MainMenu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D97 (13 Dec 2026, item 7 of the 9 Dec plan): icon buttons. The developer: "The text inside the button need to be
    /// replaced into icon instead of just plain long text. Don't change the box font" and ""RESET PROGRESS" and "CLEAR
    /// LEADERBOARD" feel too long, it need to be replaced with icon and shorten the button."
    ///
    /// Each button listed below gets an icon on the left and one short word after it, centred together by a
    /// HorizontalLayoutGroup on the button, at one fixed font size. The word is in the kit's button font: Archivo
    /// ExtraBold capitals at first, Permanent Marker as written since the look check (the developer: "replace it with a
    /// hand-drawn font"; CardboardKitTool moves the fonts, so run Apply the cardboard look before this tool). The buttons of a
    /// group (the pause card's four, the Results row, Settings' two) share one width: the longest word of the group, in
    /// either language, plus the icon and the padding (the developer's choice: "One width per group"). The Results' Next
    /// button shows one of four icons, picked by ResultsView from ResultsDisplay.NextIcon. The main menu's How to Play
    /// becomes icon only (the "?") with a hover label like the icon row's. Label and icon colours come from the kit's rule
    /// (CardboardKitTool.LabelColourFor: a light tint of the box's colour on green, blue and red, dark kraft on kraft).
    ///
    /// The pictures: Art/UI/Px_Icon&lt;Name&gt;.png, cut from the developer's hand-drawn sheet (Nano Banana 3) by
    /// ArtSource/UI/cut_icon_sheet.ps1. Safe to run again. It refuses while a scene has unsaved changes, opens MainMenu and HowToPlay itself, saves
    /// what it changed and reopens the scene that was open. Recreo → Tools → UI kit → Icon buttons (D97).
    public static class IconButtonTool
    {
        const string PausePrefab = "Assets/_Project/Prefabs/UI/UI_PausePanel.prefab";
        const string ResultsPrefab = "Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab";
        const string MainMenuScene = "Assets/_Project/Scenes/MainMenu.unity";
        const string HowToPlayScene = "Assets/_Project/Scenes/HowToPlay.unity";

        /// The short words (Malay drafts for the developer to review). The other buttons keep their words: Sambung /
        /// Resume, Tetapan / Settings, Kembali / Back, Menu, Selesai / Finish.
        internal static readonly Dictionary<string, (string ms, string en)> Words = new()
        {
            { "pause.restart", ("Ulang", "Restart") },              // was Mula Semula
            { "pause.end", ("Tamat", "End") },                      // was Tamatkan Permainan / End Game
            { "results.retry", ("Ulang", "Retry") },                // was Ulang Tahap / Retry Level
            { "results.next", ("Lanjut", "Next") },                 // was Tahap Seterusnya / Next Level ("Seterusnya" is too wide)
            { "results.backToTown", ("Bandar", "Town") },           // was Ke Bandar / To Town
            { "challenge.playAgain", ("Lagi", "Again") },           // was Main Lagi / Play Again
            { "settings.reset", ("Kemajuan", "Progress") },         // was Set semula kemajuan / Reset progress
            { "settings.clearLeaderboard", ("Skor", "Scores") },    // was Kosongkan papan pendahulu / Clear leaderboard
            { "howto.tutorial", ("Tutorial", "Tutorial") },         // was Main Tutorial / Play the Tutorial
        };

        /// Buttons that share one width, and how they are laid out.
        class Group
        {
            public string name;
            public float height, fontSize, minFontSize, iconSize, padding, spacing, maxWidth;
            public string[] runtimeKeys = new string[0];   // words the code puts on a button (Results' Next)
        }

        static readonly Group Pause = new() { name = "pause card", height = 120, fontSize = 50, minFontSize = 42, iconSize = 56, padding = 26, spacing = 14, maxWidth = 440 };
        static readonly Group PauseBack = new() { name = "pause settings' Back", height = 110, fontSize = 46, minFontSize = 40, iconSize = 48, padding = 22, spacing = 12, maxWidth = 360 };
        // Three buttons and two 30-unit gaps in the 1040-wide row: at most 326 each.
        static readonly Group Results = new()
        {
            name = "Results row", height = 110, fontSize = 46, minFontSize = 38, iconSize = 48, padding = 22, spacing = 12, maxWidth = 326,
            runtimeKeys = new[] { "results.next", "results.finish", "results.backToTown", "challenge.playAgain" },
        };
        static readonly Group Settings = new() { name = "Settings", height = 110, fontSize = 50, minFontSize = 42, iconSize = 56, padding = 26, spacing = 14, maxWidth = 640 };
        static readonly Group HowTo = new() { name = "How to Play's Tutorial", height = 100, fontSize = 46, minFontSize = 38, iconSize = 48, padding = 22, spacing = 12, maxWidth = 460 };

        /// Settings' two buttons sit under the language buttons' centres (x ±240).
        const float SettingsX = 240f;
        /// How to Play's Tutorial button keeps its right edge 40 in from the screen's.
        const float TutorialRightInset = 40f;
        /// The main menu's How to Play: the "?" as big as Play's triangle, a little above centre (the box's lip).
        const float MenuHelpIconSize = 104f;

        [MenuItem("Recreo/Tools/UI kit/Icon buttons (D97)")]
        static void Menu() => Debug.Log("IconButtonTool: " + Build());

        /// The picture for an icon name: Art/UI/Px_Icon&lt;name&gt;.png.
        internal static Sprite IconSprite(string name) => UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Icon" + name + ".png");

        public static string Build()
        {
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var missing = new[] { "Play", "Restart", "Gear", "Door", "Back", "Menu", "Next", "Check", "House", "Bin", "Help" }
                .Where(n => IconSprite(n) == null).ToList();
            if (missing.Count > 0) return "no Px_Icon picture for: " + string.Join(", ", missing) + " (run ArtSource/UI/cut_icon_sheet.ps1)";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();

            var error = UiKitTool.SetStrings(Words);
            if (error != null) return error;
            report.Add($"{Words.Count} short words in both string tables");

            report.Add(EditPrefab(PausePrefab, root =>
            {
                var card = root.transform.Find("Card");
                var log = Shape(new[]
                {
                    (Find(card, "ResumeButton"), "Play", (string)null),
                    (Find(card, "RestartButton"), "Restart", "pause.restart"),
                    (Find(card, "SettingsButton"), "Gear", (string)null),
                    (Find(card, "EndButton"), "Door", "pause.end"),
                }, Pause);
                return log + "; " + Shape(new[] { (Find(root.transform, "SettingsCard/BackButton"), "Back", (string)null) }, PauseBack);
            }));

            report.Add(EditPrefab(ResultsPrefab, root =>
            {
                var row = root.transform.Find("Card/Buttons");
                var next = Find(row, "NextButton");
                var log = Shape(new[]
                {
                    (Find(row, "MenuButton"), "Menu", (string)null),
                    (Find(row, "RetryButton"), "Restart", "results.retry"),
                    (next, "Next", (string)null),   // its word is set by the code (ResultsDisplay.NextLabel)
                }, Results);
                var view = root.GetComponentInChildren<ResultsView>(true);
                if (view == null || next == null) return log + "; ResultsView or NextButton not found";
                var so = new SerializedObject(view);
                var nextIconT = next.Find("Icon");
                so.FindProperty("nextButtonIcon").objectReferenceValue = nextIconT != null ? nextIconT.GetComponent<Image>() : null;
                so.FindProperty("nextIcon").objectReferenceValue = IconSprite("Next");
                so.FindProperty("finishIcon").objectReferenceValue = IconSprite("Check");
                so.FindProperty("townIcon").objectReferenceValue = IconSprite("House");
                so.FindProperty("againIcon").objectReferenceValue = IconSprite("Restart");
                so.ApplyModifiedPropertiesWithoutUndo();
                return log + "; ResultsView's Next icons wired";
            }));

            report.Add(EditScene(MainMenuScene, scene =>
            {
                var log = new List<string>();
                var settings = FindInScene(scene, "Screen_Settings/SettingsCanvas");
                var reset = Find(settings, "ResetButton");
                var clear = Find(settings, "ClearLeaderboardButton");
                log.Add(Shape(new[] { (reset, "Bin", "settings.reset"), (clear, "Bin", "settings.clearLeaderboard") }, Settings));
                if (reset != null) reset.anchoredPosition = new Vector2(-SettingsX, reset.anchoredPosition.y);
                if (clear != null) clear.anchoredPosition = new Vector2(SettingsX, clear.anchoredPosition.y);
                log.Add(LanguageWords(settings));
                log.Add(MenuHelp(scene));
                return string.Join("; ", log);
            }));

            report.Add(EditScene(HowToPlayScene, scene =>
            {
                var canvas = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "HowToPlayCanvas");
                var tutorial = canvas != null ? Find(canvas.transform, "TutorialButton") : null;
                var log = Shape(new[] { (tutorial, "Play", "howto.tutorial") }, HowTo);
                if (tutorial != null)
                    tutorial.anchoredPosition = new Vector2(-TutorialRightInset - tutorial.sizeDelta.x / 2f, tutorial.anchoredPosition.y);
                return log;
            }));

            if (!string.IsNullOrEmpty(openScene) && EditorSceneManager.GetActiveScene().path != openScene)
                EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return string.Join(" | ", report);
        }

        /// The language buttons keep their words and have no icon, but in the marker font their auto-size let "Bahasa
        /// Melayu" run over the dashed cut line (seen at the look check, 13 Dec 2026). Both words now share one fixed size,
        /// the largest up to the Settings group's that keeps the longer word inside the cut line.
        const float CutLineInset = 30f;
        static string LanguageWords(Transform settings)
        {
            var labels = new[] { "MalayButton", "EnglishButton" }
                .Select(n => Find(settings, n)).Where(b => b != null)
                .Select(b => b.Find("Label")).Where(l => l != null)
                .Select(l => l.GetComponent<TMP_Text>()).Where(t => t != null).ToArray();
            if (labels.Length < 2) return "language buttons: not found";
            var room = labels.Min(l => ((RectTransform)l.transform.parent).rect.width) - CutLineInset * 2f;
            var words = labels.SelectMany(l =>
            {
                var lt = l.GetComponent<LocalizedText>();
                return lt != null && !string.IsNullOrEmpty(lt.Key) ? Both(lt.Key) : new[] { l.text };
            }).ToArray();
            var size = Settings.fontSize;
            while (size > Settings.minFontSize)
            {
                var widest = 0f;
                foreach (var w in words)
                {
                    labels[0].fontSize = size;
                    widest = Mathf.Max(widest, labels[0].GetPreferredValues(w).x);
                }
                if (widest <= room) break;
                size -= 2f;
            }
            foreach (var label in labels)
            {
                label.enableAutoSizing = false;
                label.fontSize = size;
                label.margin = Vector4.zero;
                label.alignment = TextAlignmentOptions.Center;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                UiKitTool.Mark(label);
            }
            return $"language buttons: words at {size:0}, inside the cut line ({room:0} wide)";
        }

        // ---------------------------------------------------------------- one group of buttons

        /// Gives each button its icon and word, measures the group's longest word (both languages, and the words the code
        /// sets) and gives every button that width.
        static string Shape((RectTransform button, string icon, string key)[] buttons, Group g)
        {
            var found = buttons.Where(b => b.button != null).ToArray();
            if (found.Length < buttons.Length) return $"{g.name}: {buttons.Length - found.Length} button(s) not found";

            var fontSize = g.fontSize;
            float width;
            while (true)
            {
                var widest = 0f;
                foreach (var (button, _, key) in found)
                {
                    var labelT = button.Find("Label");
                    var label = labelT != null ? labelT.GetComponent<TMP_Text>() : null;
                    if (label == null) return $"{g.name}: {button.name} has no Label";
                    label.enableAutoSizing = false;
                    label.fontSize = fontSize;
                    var keys = new List<string>();
                    var ownText = labelT.GetComponent<LocalizedText>();
                    var own = key ?? (ownText != null ? ownText.Key : null);
                    if (!string.IsNullOrEmpty(own)) keys.Add(own);
                    if (button.name == "NextButton") keys.AddRange(g.runtimeKeys);
                    foreach (var word in keys.SelectMany(Both))
                        widest = Mathf.Max(widest, label.GetPreferredValues(word).x);
                }
                width = Mathf.Ceil((g.padding * 2f + g.iconSize + g.spacing + widest) / 10f) * 10f;
                if (width <= g.maxWidth || fontSize <= g.minFontSize) break;
                fontSize -= 2f;
            }

            foreach (var (button, icon, key) in found) Button(button, IconSprite(icon), key, g, fontSize, width);
            return $"{g.name}: {found.Length} × {width:0} wide, words at {fontSize:0}";
        }

        static void Button(RectTransform button, Sprite sprite, string key, Group g, float fontSize, float width)
        {
            var board = button.GetComponent<Image>();
            var colour = board != null ? (Color)CardboardKitTool.LabelColourFor(board) : Color.white;

            var labelRect = (RectTransform)button.Find("Label");
            var label = labelRect.GetComponent<TMP_Text>();
            labelRect.gameObject.SetActive(true);
            label.enableAutoSizing = false;
            label.fontSize = fontSize;
            label.margin = Vector4.zero;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            label.color = new Color(colour.r, colour.g, colour.b, label.color.a);
            var localized = labelRect.GetComponent<LocalizedText>();
            if (key != null)
            {
                if (localized == null) localized = labelRect.gameObject.AddComponent<LocalizedText>();
                var lso = new SerializedObject(localized);
                lso.FindProperty("key").stringValue = key;
                lso.ApplyModifiedPropertiesWithoutUndo();
            }
            var shownKey = key ?? (localized != null ? localized.Key : null);
            if (!string.IsNullOrEmpty(shownKey)) label.text = Both(shownKey).First();
            else if (button.name == "NextButton") label.text = Words["results.next"].ms;   // the code sets the real word
            UiKitTool.Mark(label);

            // the icon, left of the word
            var iconRect = (RectTransform)button.Find("Icon");
            if (iconRect == null)
            {
                var go = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.layer = button.gameObject.layer;
                iconRect = (RectTransform)go.transform;
                iconRect.SetParent(button, false);
            }
            iconRect.gameObject.SetActive(true);
            // The icon is an object added to a UI_Button instance, and Unity puts such an object back after the prefab's
            // own children (the Label) whenever UI_Button is saved again (insertIndex -1): an order set here doesn't last
            // (seen on 13 Dec 2026, after the kit moved UI_Button's word to Permanent Marker). So the icon stays last, and
            // the row is laid out right to left (reverseArrangement below), which still draws it left of the word.
            iconRect.SetAsLastSibling();
            iconRect.localScale = Vector3.one;
            iconRect.localRotation = Quaternion.identity;
            var image = iconRect.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = colour;
            UiKitTool.Mark(image);
            Element(iconRect.gameObject, g.iconSize, g.iconSize);
            Element(labelRect.gameObject, -1f, g.height - 20f);

            // anything else on the button (a hover card) stays where it is
            foreach (Transform child in button)
                if (child != iconRect && child != labelRect)
                {
                    var le = child.GetComponent<LayoutElement>();
                    if (le == null) le = child.gameObject.AddComponent<LayoutElement>();
                    le.ignoreLayout = true;
                    UiKitTool.Mark(le);
                }

            var row = button.GetComponent<HorizontalLayoutGroup>();
            if (row == null) row = button.gameObject.AddComponent<HorizontalLayoutGroup>();
            // 6 more at the bottom: the box's 5-unit lip, so the pair sits in the middle of the face
            row.padding = new RectOffset(Mathf.RoundToInt(g.padding), Mathf.RoundToInt(g.padding), 0, 6);
            row.spacing = g.spacing;
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            row.childScaleWidth = row.childScaleHeight = false;
            row.reverseArrangement = true;   // the icon is the last child but comes first, on the left (see above)
            UiKitTool.Mark(row);

            button.sizeDelta = new Vector2(width, g.height);
            UiKitTool.Mark(button);
        }

        static void Element(GameObject go, float width, float height)
        {
            var le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();
            le.ignoreLayout = false;
            le.minWidth = width; le.preferredWidth = width; le.flexibleWidth = 0f;
            le.minHeight = height; le.preferredHeight = height; le.flexibleHeight = 0f;
            UiKitTool.Mark(le);
        }

        // ---------------------------------------------------------------- the main menu's How to Play

        /// How to Play becomes the "?" alone (the plan: "The main menu's Play and How to Play become icon only"), with a
        /// hover label under it, copied from the icon row's Settings card and restyled by MenuTooltipTool.
        static string MenuHelp(UnityEngine.SceneManagement.Scene scene)
        {
            var canvas = FindInScene(scene, "Screen_MainMenu/MainMenuCanvas");
            var button = Find(canvas, "MenuButtons/HowToPlayButton");
            var template = Find(canvas, "IconButtons/SettingsButton/Tooltip");
            if (button == null || template == null) return "MenuButtons/HowToPlayButton or IconButtons/SettingsButton/Tooltip not found";
            var board = button.GetComponent<Image>();
            var colour = board != null ? (Color)CardboardKitTool.LabelColourFor(board) : Color.white;

            var label = button.Find("Label");
            if (label != null) label.gameObject.SetActive(false);
            var icon = (RectTransform)button.Find("Icon");
            if (icon == null)
            {
                var go = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.layer = button.gameObject.layer;
                icon = (RectTransform)go.transform;
                icon.SetParent(button, false);
            }
            icon.anchorMin = icon.anchorMax = icon.pivot = new Vector2(0.5f, 0.5f);
            icon.anchoredPosition = new Vector2(0f, 3f);
            icon.sizeDelta = new Vector2(MenuHelpIconSize, MenuHelpIconSize);
            var image = icon.GetComponent<Image>();
            image.sprite = IconSprite("Help");
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.color = colour;
            UiKitTool.Mark(image);

            var old = button.Find("Tooltip");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var tip = (RectTransform)Object.Instantiate(template.gameObject, button).transform;
            tip.name = "Tooltip";
            // centred under the tile (the icon row's cards hang left from their button's right edge)
            tip.anchorMin = tip.anchorMax = new Vector2(0.5f, 0f);
            tip.pivot = new Vector2(0.5f, 1f);
            tip.anchoredPosition = new Vector2(0f, -10f);
            tip.gameObject.SetActive(false);
            var tipLabel = tip.GetComponentInChildren<LocalizedText>(true);
            if (tipLabel != null)
            {
                var lso = new SerializedObject(tipLabel);
                lso.FindProperty("key").stringValue = "menu.howToPlay";
                lso.ApplyModifiedPropertiesWithoutUndo();
                var tipText = tipLabel.GetComponent<TMP_Text>();
                if (tipText != null) tipText.text = "Cara Bermain";
            }
            var hover = button.GetComponent<HoverFeedback>();
            if (hover != null)
            {
                var hso = new SerializedObject(hover);
                hso.FindProperty("tooltip").objectReferenceValue = tip.gameObject;
                hso.ApplyModifiedPropertiesWithoutUndo();
            }
            return "How to Play: the \"?\" only, with a hover label; " + MenuTooltipTool.Build();
        }

        // ---------------------------------------------------------------- helpers

        /// A key's word in both languages, Malay first (from the string tables).
        static IEnumerable<string> Both(string key)
        {
            foreach (var code in new[] { "ms", "en" })
            {
                var table = AssetDatabase.LoadAssetAtPath<ScriptableObject>($"Assets/_Project/Data/Localization/StringTable_{code}.asset");
                if (table == null) continue;
                var list = new SerializedObject(table).FindProperty("entries");
                for (var i = 0; i < list.arraySize; i++)
                {
                    var e = list.GetArrayElementAtIndex(i);
                    if (e.FindPropertyRelative("key").stringValue == key) { yield return e.FindPropertyRelative("value").stringValue; break; }
                }
            }
        }

        static RectTransform Find(Transform parent, string path) => parent != null ? parent.Find(path) as RectTransform : null;

        static Transform FindInScene(UnityEngine.SceneManagement.Scene scene, string path)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var t = root.transform.Find(path);
                if (t != null) return t;
            }
            return null;
        }

        static string EditPrefab(string path, System.Func<GameObject, string> edit)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var log = edit(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                return System.IO.Path.GetFileNameWithoutExtension(path) + ": " + log;
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static string EditScene(string path, System.Func<UnityEngine.SceneManagement.Scene, string> edit)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var log = edit(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return scene.name + ": " + log;
        }
    }
}
