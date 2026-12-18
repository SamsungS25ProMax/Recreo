using System.Collections.Generic;
using System.IO;
using System.Linq;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Tutorial;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds the tutorial level (D81, 1 Dec 2026) in the open Gameplay scene: Recreo → Tools → Tutorial → Build tutorial.
    /// Safe to run again (it updates what is there). It makes or updates:
    /// - the lesson assets (Data/Tutorial/Lessons/Lesson_NN_*.asset) and Data/Tutorial/TutorialConfig.asset, from the
    ///   table in Lessons() below (edit the assets afterwards in the Inspector; running this again resets them);
    /// - the text of every lesson and button in both string tables (Malay values are drafts for the developer);
    /// - the "tutorial_done" achievement in AchievementCatalog;
    /// - the practice room's rig (Recreo → Tools → Rebuild diorama rigs, with Diorama_Practice.fbx) and its
    ///   PracticeRoomView (the door);
    /// - GameplayCanvas/Tutorial: the bubble and Next, the hold-to-skip button under the score (D90), the cursor and its
    ///   tap ring, and the door button (saved switched off);
    /// - BinRowMotion on PlayArea/Bins, the HUD's timer chip, and the GameplayInstaller's tutorial slots.
    /// Then it saves the scene.
    public static class TutorialTool
    {
        const string DataFolder = "Assets/_Project/Data/Tutorial";
        const string LessonFolder = DataFolder + "/Lessons";
        const string ConfigPath = DataFolder + "/TutorialConfig.asset";
        const string ItemFolder = "Assets/_Project/Data/Items/";
        // The tutorial's cursor and tap ring, designed in Figma (1 Dec 2026, file "Recreo - UI mockup v1.8 (Copy)", frame
        // "Tutorial cursor & Freeze (D81, 1 Dec 2026)"), exported at 2x
        const string CursorPath = "Assets/_Project/Art/UI/Px_Cursor.png";
        const string TapRingPath = "Assets/_Project/Art/UI/Px_TapRing.png";
        const string CatalogPath = "Assets/_Project/Data/Config/AchievementCatalog.asset";

        [MenuItem("Recreo/Tools/Tutorial/Build tutorial (Gameplay, open scene)")]
        static void BuildMenu() => Debug.Log("Tutorial: " + Build());

        /// The lesson assets, the config's list and the tutorial's text only (no scene change): for a lesson added or
        /// edited in Lessons() (D89, 3 Dec 2026).
        [MenuItem("Recreo/Tools/Tutorial/Rebuild lessons and text only")]
        static void LessonsMenu() => Debug.Log("Tutorial lessons: " + BuildLessons());

        public static string BuildLessons()
        {
            var report = new List<string>();
            BuildData(report);
            report.Add(UiKitTool.SetStrings(Strings()) ?? "strings set");
            return string.Join("; ", report);
        }

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "Gameplay") return "open the Gameplay scene first";

            var report = new List<string>();
            var config = BuildData(report);
            var strings = UiKitTool.SetStrings(Strings());
            report.Add(strings ?? "strings set");
            report.Add(AddAchievement());

            report.Add("rigs: " + MenuLookTool.RebuildDioramaRigs());
            scene = EditorSceneManager.GetActiveScene();
            var roots = scene.GetRootGameObjects();
            var canvas = roots.FirstOrDefault(r => r.name == "GameplayCanvas");
            var installer = roots.SelectMany(r => r.GetComponentsInChildren<GameplayInstaller>(true)).FirstOrDefault();
            var dioramas = roots.FirstOrDefault(r => r.name == "Dioramas");
            if (canvas == null || installer == null || dioramas == null) return string.Join("; ", report) + "; GameplayCanvas, GameplayInstaller or Dioramas not found";

            var room = WireRoom(dioramas.transform, report);
            var overlay = BuildOverlay(canvas.transform, room, report);
            var binRow = WireBinRow(canvas.transform, report);
            WireHud(canvas.transform, report);

            var so = new SerializedObject(installer);
            so.FindProperty("tutorial").objectReferenceValue = config;
            so.FindProperty("tutorialOverlay").objectReferenceValue = overlay;
            so.FindProperty("practiceRoom").objectReferenceValue = room;
            so.FindProperty("binRow").objectReferenceValue = binRow;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            return string.Join("; ", report);
        }

        /// How to Play gets a green "Main Tutorial / Play the Tutorial" button at the top right (D81): it plays the
        /// tutorial again. Made from the scene's Back button (same kit, sounds and shadow). Saves the scene.
        /// D90 (6 Dec 2026, the beta's F7): the hold-to-skip button at the top left in the open scene's tutorial overlay
        /// (Gameplay: under the score; MainMenu: the sky island's, in the corner), replacing the bubble's kraft Skip
        /// button, and the bubble anchored to the top left. Also sets the button's text. Saves the scene.
        [MenuItem("Recreo/Tools/Tutorial/Rebuild Skip (open scene)")]
        static void SkipMenu() => Debug.Log("Tutorial Skip: " + RebuildSkip());

        public static string RebuildSkip()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var views = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TutorialOverlayView>(true)).ToList();
            if (views.Count == 0) return "no TutorialOverlayView in the open scene (Gameplay or MainMenu)";
            var report = new List<string> { UiKitTool.SetStrings(Strings()) ?? "strings set" };
            foreach (var view in views)
                report.Add(BuildSkip(view, scene.name == "Gameplay" ? SkipUnderScore : SkipInCorner));
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return string.Join("; ", report);
        }

        // D90: where the hold-to-skip button's top-left corner sits, from the screen's top left (canvas units)
        public static readonly Vector2 SkipUnderScore = new(18f, -140f); // the practice room: under the score chip
        public static readonly Vector2 SkipInCorner = new(32f, -32f);    // the sky island: nothing else up there
        // the bubble's top-left corner (it was centred at (-610, 165) on a 1920 x 1080 canvas: the same spot, 10 px lower)
        static readonly Vector2 BubbleTopLeft = new(40f, -210f);
        const string SkipName = "SkipHold";
        static readonly Color SkipInk = new(0.165f, 0.114f, 0.067f, 0.62f);
        static readonly Color SkipCream = new(0.965f, 0.922f, 0.839f, 1f);
        const string RingPath = "Assets/_Project/Art/UI/Px_Ring.png";
        const string SkipIconPath = "Assets/_Project/Art/UI/Px_IconSkip.png";

        /// Builds (or rebuilds) the overlay's hold-to-skip button at topLeft, removes the bubble's old Skip button,
        /// anchors the bubble to the top left and wires TutorialOverlayView.skipHold. The button is saved switched off:
        /// the controllers show it (TutorialSkipRule).
        public static string BuildSkip(TutorialOverlayView view, Vector2 topLeft)
        {
            var root = (RectTransform)view.transform;
            var bubble = root.Find("Bubble") as RectTransform;
            if (bubble == null) return root.name + ": no Bubble";
            var oldButton = bubble.Find("SkipButton");
            if (oldButton != null) Undo.DestroyObjectImmediate(oldButton.gameObject);
            AnchorTopLeft(bubble, BubbleTopLeft, bubble.sizeDelta);
            var old = root.Find(SkipName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            var boxSource = bubble.Find("NextButton")?.GetComponent<Image>();
            var fontSource = bubble.Find("Body")?.GetComponent<TMP_Text>();
            if (boxSource == null || fontSource == null) return root.name + ": the bubble's NextButton or Body is missing";

            // the chip: a dark, see-through box (quieter than the game's kraft and coloured buttons)
            var go = new GameObject(SkipName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup),
                typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter), typeof(Recreo.Common.HoldButtonView));
            Undo.RegisterCreatedObjectUndo(go, SkipName);
            go.layer = root.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(root, false);
            // above the bubble and the pointer, under the door button
            var door = view.DoorButtonRect;
            if (door != null) rect.SetSiblingIndex(door.GetSiblingIndex());
            AnchorTopLeft(rect, topLeft, new Vector2(260f, 52f));
            var box = go.GetComponent<Image>();
            box.sprite = boxSource.sprite;
            box.type = boxSource.type;
            box.pixelsPerUnitMultiplier = Mathf.Max(2.5f, boxSource.pixelsPerUnitMultiplier);
            box.color = SkipInk;
            box.raycastTarget = true; // the box catches the press
            var row = go.GetComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset(10, 18, 7, 7);
            row.spacing = 10f;
            row.childAlignment = TextAnchor.MiddleLeft;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            var fitter = go.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // the ring: a faint track, the fill that grows while held (like a full bin's hold ring, D64), the skip icon
            var ring = new GameObject("Ring", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
            ring.layer = go.layer;
            ring.transform.SetParent(rect, false);
            var ringSize = ring.GetComponent<LayoutElement>();
            ringSize.minWidth = ringSize.preferredWidth = 38f;
            ringSize.minHeight = ringSize.preferredHeight = 38f;
            var track = ring.GetComponent<Image>();
            track.sprite = SpriteAt(RingPath);
            track.color = new Color(SkipCream.r, SkipCream.g, SkipCream.b, 0.3f);
            track.raycastTarget = false;
            var fillRect = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).transform as RectTransform;
            fillRect.gameObject.layer = go.layer;
            fillRect.SetParent(ring.transform, false);
            Stretch(fillRect);
            var fill = fillRect.GetComponent<Image>();
            fill.sprite = track.sprite;
            fill.color = SkipCream;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Radial360;
            fill.fillOrigin = (int)Image.Origin360.Top;
            fill.fillClockwise = true;
            fill.fillAmount = 0f;
            fill.raycastTarget = false;
            var icon = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).transform as RectTransform;
            icon.gameObject.layer = go.layer;
            icon.SetParent(ring.transform, false);
            Place(icon, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(20f, 20f));
            var iconImage = icon.GetComponent<Image>();
            iconImage.sprite = SpriteAt(SkipIconPath);
            iconImage.preserveAspect = true;
            iconImage.color = SkipCream;
            iconImage.raycastTarget = false;

            // the words: "Hold to skip", quiet (regular weight, sentence case)
            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            labelGo.layer = go.layer;
            labelGo.transform.SetParent(rect, false);
            var label = labelGo.GetComponent<TextMeshProUGUI>();
            label.font = fontSource.font;
            label.fontSharedMaterial = fontSource.fontSharedMaterial;
            label.fontSize = 24f;
            label.fontStyle = FontStyles.Normal;
            label.color = SkipCream;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            label.text = "Tahan untuk langkau";
            SetLocalized(labelGo, TextKeys.TutorialSkip);

            var hold = go.GetComponent<Recreo.Common.HoldButtonView>();
            var hso = new SerializedObject(hold);
            hso.FindProperty("fill").objectReferenceValue = fill;
            hso.FindProperty("group").objectReferenceValue = go.GetComponent<CanvasGroup>();
            hso.ApplyModifiedPropertiesWithoutUndo();

            var so = new SerializedObject(view);
            so.FindProperty("skipHold").objectReferenceValue = hold;
            so.ApplyModifiedPropertiesWithoutUndo();

            // its saved size in Edit Mode, worked out like the layout group does (the overlay may be saved switched off,
            // so no layout runs here); at run time the fitter sizes it to the language shown
            var words = label.GetPreferredValues(label.text);
            rect.sizeDelta = new Vector2(Mathf.Ceil(row.padding.left + 38f + row.spacing + words.x + row.padding.right),
                row.padding.top + 38f + row.padding.bottom);
            go.SetActive(false); // the controllers show it (D90: after the first lesson on the first Journey)
            return $"{root.name}: Skip at {topLeft} ({rect.sizeDelta.x:0} x {rect.sizeDelta.y:0}), bubble at the top left";
        }

        static void AnchorTopLeft(RectTransform rect, Vector2 topLeft, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = topLeft;
            rect.sizeDelta = size;
            rect.localScale = Vector3.one;
        }

        [MenuItem("Recreo/Tools/Tutorial/Add tutorial button (HowToPlay, open scene)")]
        static void HowToPlayMenu() => Debug.Log("Tutorial button: " + AddHowToPlayButton());

        public static string AddHowToPlayButton()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "HowToPlay") return "open the HowToPlay scene first";
            var canvas = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "HowToPlayCanvas");
            var view = canvas != null ? canvas.GetComponent<Recreo.HowToPlay.HowToPlayView>() : null;
            var back = canvas != null ? canvas.transform.Find("BackButton") : null;
            if (view == null || back == null) return "HowToPlayCanvas, its HowToPlayView or BackButton not found";

            var old = canvas.transform.Find("TutorialButton");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var copy = Object.Instantiate(back.gameObject, canvas.transform);
            Undo.RegisterCreatedObjectUndo(copy, "Tutorial button");
            copy.name = "TutorialButton";
            var rect = (RectTransform)copy.transform;
            Place(rect, new Vector2(1f, 1f), new Vector2(-270f, -85f), new Vector2(460f, 100f));
            var image = copy.GetComponent<Image>();
            image.sprite = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Box.png") ?? image.sprite;
            image.type = Image.Type.Sliced;
            image.color = new Color(0.2f, 0.455f, 0.268f, 1f);   // the kit's green: "go" (D72)
            var icon = copy.transform.Find("Icon");
            if (icon != null) icon.gameObject.SetActive(false);
            var label = copy.transform.Find("Label")?.GetComponent<TMP_Text>();
            if (label != null)
            {
                label.gameObject.SetActive(true);
                Stretch((RectTransform)label.transform, 18f);
                // the stencil title font is wide, and "PLAY THE TUTORIAL" / "MAIN TUTORIAL" differ in length: it fits itself
                label.enableAutoSizing = true;
                label.fontSizeMin = 22;
                label.fontSizeMax = 36;
                label.alignment = TextAlignmentOptions.Center;
                label.color = CardboardKitTool.GreenTint;   // D97: the tint on green
                SetLocalized(label.gameObject, TextKeys.HowToTutorial);
                label.text = "Tutorial";
            }
            var button = copy.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            var so = new SerializedObject(view);
            so.FindProperty("tutorialButton").objectReferenceValue = button;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "TutorialButton added and wired";
        }

        // ---------------------------------------------------------------- the lessons (data)

        readonly struct LessonRow
        {
            public readonly string File, Id;
            public readonly TutorialMechanic Mechanic;
            public readonly WasteCategory[] AddBins;
            public readonly string[] Items;
            public readonly float Seconds;
            public readonly TutorialGoal Goal;
            public readonly int Count, Tries;
            public readonly bool Clear, Retry, Mystery, Token, Freeze, Fill, Door, Slow;
            public readonly TutorialPointer Pointer;
            public readonly WasteCategory PointBin, FillBin, SoilBin;
            public readonly int Soil;

            public LessonRow(string file, string id, TutorialMechanic mechanic, WasteCategory[] addBins, string[] items,
                float seconds, TutorialGoal goal, TutorialPointer pointer, WasteCategory pointBin = default, int count = 1,
                bool clear = false, int tries = 3, bool retry = false, bool mystery = false, bool token = false,
                bool freeze = false, bool fill = false, WasteCategory fillBin = default, bool door = false, bool slow = false,
                int soil = 0, WasteCategory soilBin = default)
            {
                File = file; Id = id; Mechanic = mechanic; AddBins = addBins; Items = items; Seconds = seconds; Goal = goal;
                Pointer = pointer; PointBin = pointBin; Count = count; Clear = clear; Tries = tries; Retry = retry;
                Mystery = mystery; Token = token; Freeze = freeze; Fill = fill; FillBin = fillBin; Door = door; Slow = slow;
                Soil = soil; SoilBin = soilBin;
            }
        }

        static readonly WasteCategory[] None = { };

        /// The lessons in order (the agreed V4 list, NextUpdate.md: every mechanic in one run, bins arriving one by one).
        static LessonRow[] Lessons() => new[]
        {
            new LessonRow("01_Drag", "drag", TutorialMechanic.Drag, new[] { WasteCategory.Paper }, new[] { "newspaper" }, 0f,
                TutorialGoal.SortCorrect, TutorialPointer.DragItemToBin, WasteCategory.Paper),
            new LessonRow("02_ItemName", "name", TutorialMechanic.ItemName, new[] { WasteCategory.PlasticMetal }, new[] { "drink_can" }, 0f,
                TutorialGoal.SortCorrect, TutorialPointer.Item),
            new LessonRow("03_WrongBin", "wrongBin", TutorialMechanic.WrongBin, new[] { WasteCategory.Glass }, new[] { "glass_bottle" }, 0f,
                TutorialGoal.WrongDrop, TutorialPointer.Bin, WasteCategory.Paper, tries: 2, retry: true),
            new LessonRow("04_Guide", "guide", TutorialMechanic.WrongBin, None, new string[0], 0f,
                TutorialGoal.SortCorrect, TutorialPointer.Bin, WasteCategory.Glass),
            new LessonRow("05_Outline", "outline", TutorialMechanic.Outline, None, new[] { "magazine" }, 6f,
                TutorialGoal.Rescued, TutorialPointer.Item, retry: true, slow: true),
            new LessonRow("06_Rescue", "rescue", TutorialMechanic.Rescue, None, new string[0], 0f,
                TutorialGoal.SortCorrect, TutorialPointer.DragItemToBin, WasteCategory.Paper),
            new LessonRow("07_Scoring", "scoring", TutorialMechanic.Scoring, None, new string[0], 0f,
                TutorialGoal.Continue, TutorialPointer.Score),
            new LessonRow("08_SkillCheck", "skill", TutorialMechanic.SkillCheck, new[] { WasteCategory.General }, new string[0], 0f,
                TutorialGoal.SkillCheckDone, TutorialPointer.Token, token: true, tries: 0),
            new LessonRow("09_Freeze", "freeze", TutorialMechanic.Freeze, None, new[] { "banana_peel", "cereal_box" }, 9f,
                TutorialGoal.FreezeUsed, TutorialPointer.FreezeButton, clear: true, retry: true, freeze: true),
            new LessonRow("10_Mystery", "mystery", TutorialMechanic.Mystery, None, new[] { "jam_jar" }, 0f,
                TutorialGoal.SortCorrect, TutorialPointer.Item, mystery: true),
            new LessonRow("11_FullBin", "fullBin", TutorialMechanic.FullBin, None, new[] { "envelope" }, 0f,
                TutorialGoal.BinEmptied, TutorialPointer.Bin, WasteCategory.Paper, clear: true, tries: 0, fill: true,
                fillBin: WasteCategory.Paper),
            // D89 (3 Dec 2026): contamination in two lessons. Soil counts out of TutorialConfig → Contaminate After (3):
            // 2 = one wrong sort from contaminated; 3 = contaminated (so lesson 13 never waits on a bin that is clean).
            new LessonRow("12_DirtyBin", "dirtyBin", TutorialMechanic.Contamination, None, new[] { "drink_can" }, 0f,
                TutorialGoal.BinContaminated, TutorialPointer.DragItemToBin, WasteCategory.Paper, retry: true, soil: 2,
                soilBin: WasteCategory.Paper),
            new LessonRow("13_CleanBin", "cleanBin", TutorialMechanic.Contamination, None, new string[0], 0f,
                TutorialGoal.BinCleaned, TutorialPointer.Bin, WasteCategory.Paper, clear: true, tries: 0, soil: 3,
                soilBin: WasteCategory.Paper),
            new LessonRow("14_Finish", "finish", TutorialMechanic.Finish, None, new string[0], 0f,
                TutorialGoal.Door, TutorialPointer.Door, door: true, tries: 0),
        };

        /// D86 (3 Dec 2026): the sky island's lessons, played before the practice room's (TutorialConfig → Sky Island
        /// Lessons): walk by tapping the ground (twice), then the tower door's card. Files I1_, I2_ in the same folder.
        static LessonRow[] IslandLessons() => new[]
        {
            new LessonRow("I1_Walk", "islandWalk", TutorialMechanic.Walk, None, new string[0], 0f,
                TutorialGoal.Walked, TutorialPointer.Floor, count: 2, tries: 0),
            new LessonRow("I2_Door", "islandDoor", TutorialMechanic.SpotCard, None, new string[0], 0f,
                TutorialGoal.Door, TutorialPointer.Door, tries: 0),
        };

        // Lessons renamed when lessons were added before them (D89: the door lesson 12 → 14). Moved, so the asset keeps its
        // GUID and nothing that points at it breaks.
        static readonly (string from, string to)[] Renamed = { ("12_Finish", "14_Finish") };

        static TutorialConfig BuildData(List<string> report)
        {
            EnsureFolder(DataFolder);
            EnsureFolder(LessonFolder);
            foreach (var (from, to) in Renamed)
            {
                var fromPath = $"{LessonFolder}/Lesson_{from}.asset";
                var toPath = $"{LessonFolder}/Lesson_{to}.asset";
                if (AssetDatabase.LoadAssetAtPath<TutorialLesson>(fromPath) != null &&
                    AssetDatabase.LoadAssetAtPath<TutorialLesson>(toPath) == null)
                {
                    var error = AssetDatabase.MoveAsset(fromPath, toPath);
                    report.Add(string.IsNullOrEmpty(error) ? $"renamed {from} → {to}" : error);
                }
            }
            var missing = new List<string>();
            var lessons = Lessons().Select(row => LessonAsset(row, missing)).ToList();
            var islandLessons = IslandLessons().Select(row => LessonAsset(row, missing)).ToList();
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<TutorialConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }
            config.EditorSetLessons(lessons);
            config.EditorSetSkyIslandLessons(islandLessons);
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            report.Add($"{lessons.Count} lessons, {islandLessons.Count} on the sky island" +
                       (missing.Count > 0 ? " (missing items: " + string.Join(", ", missing) + ")" : ""));
            return config;
        }

        // One lesson asset from its row (made when missing, filled every run).
        static TutorialLesson LessonAsset(LessonRow row, List<string> missing)
        {
            var path = $"{LessonFolder}/Lesson_{row.File}.asset";
            var lesson = AssetDatabase.LoadAssetAtPath<TutorialLesson>(path);
            if (lesson == null)
            {
                lesson = ScriptableObject.CreateInstance<TutorialLesson>();
                AssetDatabase.CreateAsset(lesson, path);
            }
            var items = new List<WasteItemData>();
            foreach (var id in row.Items)
            {
                var item = AssetDatabase.LoadAssetAtPath<WasteItemData>($"{ItemFolder}Item_{id}.asset");
                if (item != null) items.Add(item); else missing.Add(id);
            }
            var key = "tutorial." + row.Id;
            lesson.EditorSet(row.Mechanic, key + ".title", key + ".body", row.Retry ? key + ".retry" : "",
                row.AddBins.ToList(), items, row.Seconds, row.Goal, row.Count, row.Clear, row.Tries, row.Pointer,
                row.PointBin, row.Mystery, row.Token, row.Freeze, row.Fill, row.FillBin, row.Door, row.Slow, row.Soil,
                row.SoilBin);
            EditorUtility.SetDirty(lesson);
            return lesson;
        }

        /// How to Play's numbered steps (D89 added 5, contamination; D86 added 6, walking and a place's card on a Journey).
        /// ContaminationTool sets the same text.
        internal const string HowToStepsMs =
            "1. Item sisa muncul di merata tempat dan hilang jika dibiarkan.\n2. Seret setiap item ke tong yang betul.\n3. Halakan tetikus atau ketik item untuk melihat namanya.\n4. Betul pada cubaan pertama = mata paling tinggi. Selesai cepat untuk bonus masa!\n5. Barang yang salah mengotorkan tong. Terlalu banyak, tong tercemar: tahan untuk bersihkan, tetapi matanya hilang.\n6. Dalam Perjalanan, ketik tanah untuk berjalan. Ketik sesuatu tempat untuk membuka kadnya, kemudian tekan butangnya.";
        internal const string HowToStepsEn =
            "1. Waste items pop up around the screen and vanish if left too long.\n2. Drag each one into the right bin.\n3. Point at or tap an item to see its name.\n4. Right on the first try scores the most. Finish fast for a time bonus!\n5. Wrong items make a bin dirty. Too many and it's contaminated: hold it to clean it, but its points are lost.\n6. On a Journey, tap the ground to walk. Tap a place to open its card, then press its button.";

        /// Every tutorial string, Malay (drafts for the developer to review) and English.
        static Dictionary<string, (string ms, string en)> Strings() => new()
        {
            { TextKeys.TutorialStep, ("{0} / {1}", "{0} / {1}") },
            { TextKeys.TutorialHud, ("Latihan", "Practice") },
            { TextKeys.TutorialSetting, ("Bilik Latihan", "Practice Room") },
            { TextKeys.TutorialNext, ("Seterusnya", "Next") },
            { TextKeys.TutorialSkip, ("Tahan untuk langkau", "Hold to skip") }, // D90: hold to skip
            { TextKeys.TutorialDoor, ("Ke Bandar", "To Town") },
            { TextKeys.HowToTutorial, ("Tutorial", "Tutorial") },   // D97: one short word beside the play icon

            // D86: the sky island (Malay drafts for the developer to review)
            { "tutorial.islandWalk.title", ("Berjalan", "Walk around") },
            { "tutorial.islandWalk.body", ("Ketik tanah untuk berjalan ke situ. Cuba dua kali.",
                "Tap the ground to walk there. Try it twice.") },
            { "tutorial.islandDoor.title", ("Masuk ke menara", "Into the tower") },
            { "tutorial.islandDoor.body", ("Pintu menara itu membawa ke bilik latihan. Ketik pintunya (atau ikut laluan hijau), kemudian tekan Masuk pada kadnya.",
                "The tower's door leads to the practice room. Tap the door (or follow the green path), then press Go inside on its card.") },
            { TextKeys.IslandCardTitle, ("Menara Latihan", "Practice Tower") },
            { TextKeys.IslandCardBody, ("Di dalam ada bilik latihan: belajar mengasingkan sampah ke empat tong, satu langkah demi satu.",
                "Inside is the practice room: learn to sort rubbish into the four bins, one step at a time.") },
            { TextKeys.IslandSign, ("Menara Latihan", "Practice Tower") },
            { TextKeys.IslandCardEnter, ("Masuk", "Go inside") },
            { "howto.steps", (HowToStepsMs, HowToStepsEn) },
            { "achievement.tutorial_done.name", ("Sedia Mengasing", "Ready to Sort") },
            { "achievement.tutorial_done.desc", ("Tamatkan tutorial dan keluar melalui pintu ke bandar.",
                "Finish the tutorial and walk through the door to the town.") },

            { "tutorial.drag.title", ("Seret ke tong", "Drag it in") },
            { "tutorial.drag.body", ("Seret surat khabar ini ke dalam tong biru, Kertas.",
                "Drag this newspaper into the blue Paper bin.") },
            { "tutorial.name.title", ("Kenali barang", "Know the item") },
            { "tutorial.name.body", ("Tidak pasti barang apa? Halakan tetikus padanya (atau ketik) untuk melihat namanya. Kemudian masukkan ke tong yang betul.",
                "Not sure what something is? Point at it (or tap it) to see its name. Then put it in the right bin.") },
            { "tutorial.wrongBin.title", ("Cuba tong yang salah", "Try a wrong bin") },
            { "tutorial.wrongBin.body", ("Silap itu perkara biasa. Cuba letak botol kaca ini ke dalam tong Kertas dan lihat apa yang berlaku.",
                "Mistakes happen. Try putting this glass bottle in the Paper bin and see what happens.") },
            { "tutorial.wrongBin.retry", ("Kali ini, letak botol itu ke tong Kertas dahulu, dengan sengaja.",
                "This time, drop the bottle in the Paper bin first, on purpose.") },
            { "tutorial.guide.title", ("Panduan membantu", "The guide helps") },
            { "tutorial.guide.body", ("Panduan menerangkan tong yang betul, dan tong itu bercahaya hijau. Sekarang masukkan botol ke tong Kaca.",
                "The guide explains where it really goes, and that bin glows green. Now put the bottle in the Glass bin.") },
            { "tutorial.outline.title", ("Garis masa", "The timer outline") },
            { "tutorial.outline.body", ("Setiap barang ada garis masa yang semakin habis: hijau, kuning, oren, merah. Jangan sentuh majalah ini. Apabila masanya habis, ia terbang ke tongnya: ketik ia sebelum ia masuk untuk menyelamatkannya!",
                "Every item has a timer outline that runs down: green, yellow, orange, red. Don't touch this magazine. When it runs out it flies to its bin: tap it before it lands to rescue it!") },
            { "tutorial.outline.retry", ("Ia sudah masuk ke tong. Cuba lagi: biarkan masanya habis, kemudian ketik ia semasa ia terbang.",
                "It landed. Try again: let it run out, then tap it while it flies.") },
            { "tutorial.rescue.title", ("Diselamatkan!", "Rescued!") },
            { "tutorial.rescue.body", ("Barang yang diselamatkan kembali untuk beberapa saat dan mendapat separuh mata. Masukkan ia ke tong Kertas sekarang.",
                "A rescued item comes back for a few seconds and earns half the points. Put it in the Paper bin now.") },
            { "tutorial.scoring.title", ("Mata", "Points") },
            { "tutorial.scoring.body", ("Betul pada cubaan pertama: +10. Cubaan kedua: +5. Selepas itu: +2. Dalam tahap sebenar, masa yang berbaki memberi bonus, dan bintang datang daripada isihan betul kali pertama. Mata latihan ini tidak disimpan.",
                "Right first time: +10. Second try: +5. After that: +2. In a real level, time left over gives a bonus, and stars come from first-try sorts. Practice points here aren't saved.") },
            { "tutorial.skill.title", ("Token kemahiran", "Skill token") },
            { "tutorial.skill.body", ("Token emas! Ketik ia untuk ujian kemahiran: tekan Space atau ketik apabila penanda berada di zon hijau. Setiap kali kena, pengganda mata naik untuk 5 isihan seterusnya.",
                "A gold token! Tap it for a skill check: press Space or tap when the marker is in the green zone. Each hit raises your points multiplier for the next 5 sorts.") },
            { "tutorial.freeze.title", ("Beku", "Freeze") },
            { "tutorial.freeze.body", ("Lima isihan betul kali pertama berturut-turut mengisi meter Beku. Ia sudah penuh: tekan butang Beku (atau F) untuk menghentikan masa semua barang seketika. Kemudian isih kedua-dua barang.",
                "Five first-try sorts in a row fill the Freeze meter. It's full now: press Freeze (or F) to stop every item's timer for a moment. Then sort both items.") },
            { "tutorial.freeze.retry", ("Tekan Beku sebelum masa barang habis, kemudian isih kedua-duanya.",
                "Press Freeze before the items run out, then sort both.") },
            { "tutorial.mystery.title", ("Barang misteri", "Mystery item") },
            { "tutorial.mystery.body", ("Barang misteri hanya menunjukkan bayangnya. Halakan atau angkat ia untuk melihatnya. Isih betul pada cubaan pertama untuk mendapat bonus!",
                "A mystery item shows only its shadow. Point at it or pick it up to reveal it. Sort it right first time for a bonus!") },
            { "tutorial.fullBin.title", ("Tong penuh", "A full bin") },
            { "tutorial.fullBin.body", ("Tong boleh penuh, dan tong yang penuh tidak menerima apa-apa lagi. Tekan dan tahan tong Kertas untuk mengosongkannya, lulus satu pusingan ujian, kemudian masukkan sampul surat.",
                "Bins fill up, and a full bin takes nothing more. Press and hold the Paper bin to empty it, pass one skill check round, then put the envelope in.") },
            { "tutorial.dirtyBin.title", ("Tong kotor", "A dirty bin") },
            { "tutorial.dirtyBin.body", ("Setiap barang yang salah menjadikan tong lebih kotor. Tong Kertas ini sudah kotor: satu lagi barang salah dan ia tercemar. Cuba letak tin minuman ke dalam tong Kertas.",
                "Every wrong item makes a bin dirtier. This Paper bin is already dirty: one more wrong item and it's contaminated. Try dropping the drink can in the Paper bin.") },
            { "tutorial.dirtyBin.retry", ("Kali ini, letak tin itu ke tong Kertas dahulu, dengan sengaja.",
                "This time, drop the can in the Paper bin first, on purpose.") },
            { "tutorial.cleanBin.title", ("Tong tercemar", "A contaminated bin") },
            { "tutorial.cleanBin.body", ("Tong yang tercemar tidak menerima apa-apa. Tekan dan tahan tong Kertas, lulus satu pusingan ujian untuk membersihkannya. Isinya dihantar ke tapak pelupusan, jadi matanya hilang. Kemudian masukkan tin ke tong Plastik & Logam.",
                "A contaminated bin takes nothing. Press and hold the Paper bin and pass one skill check round to clean it. What was in it goes to landfill, so you lose its points. Then put the can in the Plastic & Metal bin.") },
            { "tutorial.finish.title", ("Anda sudah bersedia!", "You're ready!") },
            { "tutorial.finish.body", ("Itu sahaja! Anda sudah tahu semua yang perlu. Keluar melalui pintu ke bandar: setiap tempat di sana ialah satu tahap.",
                "That's everything! You know all you need. Walk through the door to the town: each spot there is a level.") },
        };

        static string AddAchievement()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<AchievementCatalog>(CatalogPath);
            if (catalog == null) return "AchievementCatalog not found";
            var so = new SerializedObject(catalog);
            var ids = so.FindProperty("ids");
            for (var i = 0; i < ids.arraySize; i++)
                if (ids.GetArrayElementAtIndex(i).stringValue == "tutorial_done") return "achievement already listed";
            ids.InsertArrayElementAtIndex(ids.arraySize);
            ids.GetArrayElementAtIndex(ids.arraySize - 1).stringValue = "tutorial_done";
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            return "achievement tutorial_done added";
        }

        // ---------------------------------------------------------------- the practice room's door

        static PracticeRoomView WireRoom(Transform dioramas, List<string> report)
        {
            var rigObject = dioramas.Find("Diorama_Practice");
            var rig = rigObject != null ? rigObject.GetComponent<DioramaRig>() : null;
            if (rig == null)
            {
                report.Add("no Diorama_Practice rig (export Diorama_Practice.fbx from Blender first)");
                return null;
            }
            var door = rigObject.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Hinge_Door");
            var doorway = rigObject.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == "Mark_Doorway");
            var view = rigObject.GetComponent<PracticeRoomView>() ?? rigObject.gameObject.AddComponent<PracticeRoomView>();
            var sign = 1f;
            var doorRenderer = door != null ? door.GetComponent<Renderer>() : null;
            if (door != null && doorRenderer != null && rig.Camera != null)
            {
                // Which way round Unity's up axis swings the door into the room (towards the camera)?
                var closed = door.rotation;
                var cam = rig.Camera.transform.position;
                door.rotation = Quaternion.AngleAxis(45f, Vector3.up) * closed;
                var plus = Vector3.Distance(doorRenderer.bounds.center, cam);
                door.rotation = Quaternion.AngleAxis(-45f, Vector3.up) * closed;
                var minus = Vector3.Distance(doorRenderer.bounds.center, cam);
                door.rotation = closed;
                sign = plus < minus ? 1f : -1f;
            }
            view.EditorWire(rig, door, doorway, sign);
            EditorUtility.SetDirty(view);
            report.Add(door != null && doorway != null ? $"door wired (swing {sign:+0;-0})" : "Hinge_Door or Mark_Doorway missing in the FBX");
            return view;
        }

        // The doorway on the 1920 x 1080 canvas (the room's picture fills the screen at 16:9), for the saved door button.
        static Rect DoorwayOnCanvas(PracticeRoomView room)
        {
            var fallback = new Rect(560f, -170f, 160f, 360f);
            if (room == null || room.Rig == null || room.Rig.Camera == null) return fallback;
            var doorway = room.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == "Mark_Doorway");
            if (doorway == null) return fallback;
            var b = doorway.bounds;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (var i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                var vp = room.Rig.Camera.WorldToViewportPoint(corner);
                var p = new Vector2((vp.x - 0.5f) * 1920f, (vp.y - 0.5f) * 1080f);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        // ---------------------------------------------------------------- the overlay (bubble, buttons, hand, door)

        static TutorialOverlayView BuildOverlay(Transform canvas, PracticeRoomView room, List<string> report)
        {
            var hint = canvas.Find("PlayArea/HintBanner");
            var resume = canvas.Find("PausePanel/Card/ResumeButton");
            var chip = canvas.Find("HUD/LevelLabelChip");
            var chipLabel = canvas.Find("HUD/LevelLabel");
            if (hint == null || resume == null || chip == null || chipLabel == null)
            {
                report.Add("overlay: a source object is missing (HintBanner, Resume button, level chip)");
                return null;
            }

            var old = canvas.Find("Tutorial");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var root = new GameObject("Tutorial", typeof(RectTransform), typeof(TutorialOverlayView));
            Undo.RegisterCreatedObjectUndo(root, "Tutorial");
            root.layer = canvas.gameObject.layer;
            var rootRect = (RectTransform)root.transform;
            rootRect.SetParent(canvas, false);
            Stretch(rootRect);
            // Over the play field (items, hint banner), under the 3-2-1, results, pause and skill check panels.
            var playArea = canvas.Find("PlayArea");
            rootRect.SetSiblingIndex(playArea != null ? playArea.GetSiblingIndex() + 1 : canvas.childCount - 1);

            // the bubble: the hint banner's paper card, on the left (the hint banner is on the right)
            var bubble = (RectTransform)Object.Instantiate(hint.gameObject, rootRect).transform;
            bubble.name = "Bubble";
            bubble.gameObject.SetActive(true);
            Object.DestroyImmediate(bubble.GetComponent<HintView>());
            Place(bubble, new Vector2(0.5f, 0.5f), new Vector2(-610f, 165f), new Vector2(620f, 350f));
            var title = bubble.Find("Title").GetComponent<TMP_Text>();
            // the controller writes the lesson's title, so the copied label's fixed text key goes
            var fixedText = title.GetComponent<Recreo.Common.LocalizedText>();
            if (fixedText != null) Object.DestroyImmediate(fixedText);
            Place((RectTransform)title.transform, new Vector2(0.5f, 1f), new Vector2(-20f, -48f), new Vector2(520f, 60f));
            title.fontSize = 38;
            title.alignment = TextAlignmentOptions.Left;
            title.text = "Seret ke tong";
            var body = bubble.Find("Message").GetComponent<TMP_Text>();
            body.name = "Body";
            Place((RectTransform)body.transform, new Vector2(0.5f, 1f), new Vector2(0f, -165f), new Vector2(560f, 170f));
            body.fontSize = 26;
            body.alignment = TextAlignmentOptions.TopLeft;
            body.textWrappingMode = TextWrappingModes.Normal;
            body.text = "Seret surat khabar ini ke dalam tong biru, Kertas.";
            var step = Object.Instantiate(body.gameObject, bubble).GetComponent<TMP_Text>();
            step.name = "Step";
            Place((RectTransform)step.transform, new Vector2(1f, 1f), new Vector2(-70f, -48f), new Vector2(110f, 40f));
            step.fontSize = 22;
            step.alignment = TextAlignmentOptions.Right;
            step.color = new Color32(110, 92, 70, 255);
            step.text = "1 / 12";
            var next = Button(resume, bubble, "NextButton", TextKeys.TutorialNext, new Vector2(1f, 0f), new Vector2(-140f, 52f), new Vector2(240f, 74f));
            next.gameObject.SetActive(false);

            // the tap ring (under the cursor) and the cursor: cardboard pieces from Figma; neither catches a tap or a drag
            var ring = Picture("TapRing", rootRect, TapRingPath, new Vector2(72f, 72f));
            var cursor = Picture("Cursor", rootRect, CursorPath, new Vector2(96f, 96f));

            // the door: an invisible button over the doorway, with a "Ke Bandar" chip above it
            var doorObject = new GameObject("DoorButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            doorObject.layer = root.layer;
            var door = (RectTransform)doorObject.transform;
            door.SetParent(rootRect, false);
            var doorRect = DoorwayOnCanvas(room);
            Place(door, new Vector2(0.5f, 0.5f), doorRect.center, doorRect.size);
            var doorImage = doorObject.GetComponent<Image>();
            doorImage.color = new Color(1f, 1f, 1f, 0f);
            doorObject.GetComponent<Button>().transition = Selectable.Transition.None;
            var signChip = (RectTransform)Object.Instantiate(chip.gameObject, door).transform;
            signChip.name = "Sign";
            Place(signChip, new Vector2(0.5f, 1f), new Vector2(0f, 46f), new Vector2(250f, 74f));
            signChip.pivot = new Vector2(0.5f, 0.5f);
            var signLabel = Object.Instantiate(chipLabel.gameObject, signChip).GetComponent<TMP_Text>();
            signLabel.name = "Label";
            Stretch((RectTransform)signLabel.transform);
            signLabel.fontSize = 40;
            signLabel.alignment = TextAlignmentOptions.Center;
            signLabel.raycastTarget = false;
            SetLocalized(signLabel.gameObject, TextKeys.TutorialDoor);
            signLabel.text = "Ke Bandar";
            foreach (var g in signChip.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            doorObject.SetActive(false);

            var view = root.GetComponent<TutorialOverlayView>();
            var so = new SerializedObject(view);
            so.FindProperty("bubble").objectReferenceValue = bubble;
            so.FindProperty("titleLabel").objectReferenceValue = title;
            so.FindProperty("bodyLabel").objectReferenceValue = body;
            so.FindProperty("stepLabel").objectReferenceValue = step;
            so.FindProperty("nextButton").objectReferenceValue = next;
            so.FindProperty("pointer").objectReferenceValue = cursor;
            so.FindProperty("tapRing").objectReferenceValue = ring;
            // Px_Cursor's tip is at (56, 28) of 256 px; shown at 96 px that is (-27, +37.5) from the centre
            so.FindProperty("fingertip").vector2Value = new Vector2(-27f, 37.5f);
            so.FindProperty("doorButton").objectReferenceValue = doorObject.GetComponent<Button>();
            so.FindProperty("doorLabel").objectReferenceValue = signChip;
            so.ApplyModifiedPropertiesWithoutUndo();
            report.Add(BuildSkip(view, SkipUnderScore)); // D90: hold to skip, under the score; the bubble to the top left
            // Saved switched off: GameplayInstaller shows it only for the tutorial (the levels never see it).
            root.SetActive(false);
            report.Add($"overlay built (door button at {doorRect.center}, {doorRect.size})");
            return view;
        }

        static Button Button(Transform source, Transform parent, string name, string key, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var copy = Object.Instantiate(source.gameObject, parent);
            copy.name = name;
            copy.SetActive(true);
            var rect = (RectTransform)copy.transform;
            Place(rect, anchor, position, size);
            var label = copy.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                Stretch((RectTransform)label.transform, 8f);
                label.fontSize = 34;
                label.enableAutoSizing = false;
                SetLocalized(label.gameObject, key);
            }
            var button = copy.GetComponent<Button>();
            // the copy keeps no listener of the pause menu's (they were added in code, not saved, but clear any)
            button.onClick.RemoveAllListeners();
            return button;
        }

        static void SetLocalized(GameObject go, string key)
        {
            var localized = go.GetComponent<Recreo.Common.LocalizedText>();
            if (localized == null) localized = go.AddComponent<Recreo.Common.LocalizedText>();
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static RectTransform Picture(string name, RectTransform parent, string path, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            Place(rect, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            var image = go.GetComponent<Image>();
            image.sprite = SpriteAt(path);
            image.raycastTarget = false;
            image.preserveAspect = true;
            go.SetActive(false);
            return rect;
        }

        static Sprite SpriteAt(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
        }

        // ---------------------------------------------------------------- the bins' row and the HUD

        static BinRowMotion WireBinRow(Transform canvas, List<string> report)
        {
            var row = canvas.Find("PlayArea/Bins");
            if (row == null) { report.Add("PlayArea/Bins not found"); return null; }
            var motion = row.GetComponent<BinRowMotion>() ?? Undo.AddComponent<BinRowMotion>(row.gameObject);
            var so = new SerializedObject(motion);
            so.FindProperty("layout").objectReferenceValue = row.GetComponent<HorizontalLayoutGroup>();
            so.ApplyModifiedPropertiesWithoutUndo();
            return motion;
        }

        static void WireHud(Transform canvas, List<string> report)
        {
            var hud = canvas.Find("HUD")?.GetComponent<HudView>();
            var chip = canvas.Find("HUD/TimerLabelChip");
            if (hud == null || chip == null) { report.Add("HUD or its timer chip not found"); return; }
            var so = new SerializedObject(hud);
            so.FindProperty("timerChip").objectReferenceValue = chip.gameObject;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------------------------------------------------------------- helpers

        static void Stretch(RectTransform rect, float inset = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localScale = Vector3.one;
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
