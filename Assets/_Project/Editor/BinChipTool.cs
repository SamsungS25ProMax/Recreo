using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D92 (10 Dec 2026, item 2 of the 9 Dec plan; beta feedback F5: "they find it hard to read the bin label despite
    /// playing on pc, android player can't even read it"). Each play-field bin gets its name hand-written on a torn paper
    /// strip stuck across the plain band just under the lid. Agreed with the developer on 10 Dec: just under the lid (the
    /// bins run off the bottom of the screen, so there is no room under them), the name only (the bin itself gives the
    /// colour), each strip a little crooked like a label stuck on by hand; then, after a first try on a kraft chip that
    /// "look ugly", the developer's own crumpled paper (AI-generated), cut thin (Paper_Strip_Thin), at one size for all four
    /// bins, the name in Permanent Marker shrinking to fit, no shadow or outline. Settings → Bin names hides it.
    /// It:
    ///  1. builds UI_Bin.prefab's Body/Model/NameChip (the paper and its Name text) and wires BinView → Name Chip. A child
    ///     of the 3D bin's picture (Model), so it keeps its place on the bin whatever the picture's size, bounces and
    ///     shakes with the bin, and is drawn under the hold ring;
    ///  2. in Gameplay and Challenge, gives each bin's strip its tilt (Tilts) and its Malay name, so the strips read right
    ///     in Edit Mode (BinView.Setup writes the name in the game's language in Play), and saves both scenes.
    /// Safe to run again: it rebuilds the strip. The look is set by the constants below.
    /// Recreo → Tools → Build bin name chips (UI_Bin prefab, Gameplay and Challenge).
    public static class BinChipTool
    {
        const string PrefabPath = "Assets/_Project/Prefabs/UI/UI_Bin.prefab";
        public const string PaperPath = "Assets/_Project/Art/UI/Paper_Strip.png";   // the town's name chips (TownChipTool)
        // The bins' strip: the same paper with its middle cut out (torn edges kept), thin enough for the band under the lid.
        public const string ThinPaperPath = "Assets/_Project/Art/UI/Paper_Strip_Thin.png";
        const string MalayTablePath = "Assets/_Project/Data/Localization/StringTable_ms.asset";
        static readonly string[] ScenePaths = { "Assets/_Project/Scenes/Gameplay.unity", "Assets/_Project/Scenes/Challenge.unity" };

        // Where the strip's middle sits on the 3D bin's picture (Body/Model, PlayFieldConfig → Bin Size), as a share of
        // its height from the bottom: the plain band between the lid's lip and the printed label.
        const float BandHeight = 0.435f;
        // The strip's size in canvas units, the same for all four bins: a little wider than a bin's front and only as tall
        // as the band between the lid and the label (the first strip, 84 tall, covered both: the developer, 10 Dec 2026).
        // Paper_Strip_Thin is 512 x 121, the same proportions.
        static readonly Vector2 PaperSize = new(220f, 52f);
        // The writing's room inside the torn edges (left, bottom, right, top), and its largest and smallest size: a long
        // name shrinks to fit on one line.
        static readonly Vector4 TextInset = new(14f, 6f, 14f, 6f);
        const float FontMax = 32f, FontMin = 16f;
        // Degrees for each bin: stuck on by hand, each a little crooked its own way (an even row of straight labels is one
        // of the AI tells the developer asked to avoid, 9 Dec 2026). Not the town's numbers, so the two screens differ.
        static readonly Dictionary<WasteCategory, float> Tilts = new()
        {
            { WasteCategory.Paper, 1.3f }, { WasteCategory.PlasticMetal, -1.5f },
            { WasteCategory.Glass, 0.7f }, { WasteCategory.General, -1.1f },
        };
        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255);   // V's ink (GAME_SYSTEMS §10.11), as a marker pen on paper

        [MenuItem("Recreo/Tools/Build bin name chips (UI_Bin prefab, Gameplay and Challenge)")]
        static void Menu() => Debug.Log("Bin name chips: " + Build());

        public static string Build()
        {
            var start = SceneManager.GetActiveScene();
            if (start.isDirty) return $"Save the open scene ({start.name}) first.";
            var paper = UiKitTool.LoadSprite(ThinPaperPath);
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(MenuLogoTool.LogoFont);
            var malayTable = AssetDatabase.LoadAssetAtPath<StringTable>(MalayTablePath);
            if (paper == null || font == null || malayTable == null)
                return "Paper_Strip_Thin, PermanentMarker SDF or the Malay string table is missing.";
            // the marker font was made for the menu logo's few letters: bake in every character the game uses, like the kit's fonts
            if (font.TryAddCharacters(UiKitTool.Characters, out _)) EditorUtility.SetDirty(font);
            AssetDatabase.SaveAssetIfDirty(font);
            var malay = malayTable.ToDictionary();
            string NameOf(WasteCategory c) => malay.TryGetValue(TextKeys.CategoryName(c), out var n) ? n : c.ToString();

            var report = new List<string> { Prefab(paper, font, NameOf) };
            if (report[0].StartsWith("!")) return report[0];
            var startPath = start.path;
            foreach (var path in ScenePaths)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                report.Add(Scene(scene, NameOf));
            }
            if (!string.IsNullOrEmpty(startPath) && !ScenePaths.Contains(startPath))
                EditorSceneManager.OpenScene(startPath, OpenSceneMode.Single);
            return string.Join("; ", report);
        }

        static string Prefab(Sprite paper, TMP_FontAsset font, System.Func<WasteCategory, string> nameOf)
        {
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                var view = root.GetComponent<BinView>();
                if (view == null) return "! UI_Bin has no BinView.";
                var so = new SerializedObject(view);
                var model = so.FindProperty("model").objectReferenceValue as RawImage;
                if (model == null) return "! UI_Bin's BinView → Model is empty.";

                var old = model.transform.Find("NameChip");
                if (old != null) Object.DestroyImmediate(old.gameObject);

                var go = new GameObject("NameChip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.layer = model.gameObject.layer;
                var rt = (RectTransform)go.transform;
                rt.SetParent(model.transform, false);
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, BandHeight);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = PaperSize;
                var image = go.GetComponent<Image>();
                image.sprite = paper;
                image.type = Image.Type.Simple;
                image.raycastTarget = false;   // drops and holds go to the bin's Body, as before

                var textGo = new GameObject("Name", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                textGo.layer = go.layer;
                var textRt = (RectTransform)textGo.transform;
                textRt.SetParent(rt, false);
                textRt.anchorMin = Vector2.zero;
                textRt.anchorMax = Vector2.one;
                textRt.offsetMin = new Vector2(TextInset.x, TextInset.y);
                textRt.offsetMax = new Vector2(-TextInset.z, -TextInset.w);
                var text = textGo.GetComponent<TextMeshProUGUI>();
                text.font = font;
                text.enableAutoSizing = true;
                text.fontSizeMax = FontMax;
                text.fontSizeMin = FontMin;
                text.fontSize = FontMax;
                text.color = (Color)Ink;
                text.alignment = TextAlignmentOptions.Center;
                text.textWrappingMode = TextWrappingModes.NoWrap;   // one line; a long name shrinks to fit
                text.overflowMode = TextOverflowModes.Overflow;
                text.raycastTarget = false;
                text.text = nameOf(view.Category);

                so.FindProperty("nameChip").objectReferenceValue = text;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return $"UI_Bin: NameChip under {model.name} at {BandHeight:0.##} of its height";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static string Scene(Scene scene, System.Func<WasteCategory, string> nameOf)
        {
            var bins = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<BinView>(true)).ToList();
            if (bins.Count == 0) return $"{scene.name}: no bins";
            var done = new List<string>();
            foreach (var view in bins)
            {
                var model = new SerializedObject(view).FindProperty("model").objectReferenceValue as RawImage;
                var chip = model != null ? model.transform.Find("NameChip") as RectTransform : null;
                var text = chip != null ? chip.GetComponentInChildren<TMP_Text>(true) : null;
                if (chip == null || text == null) { done.Add($"{view.name}: no NameChip"); continue; }
                var tilt = Tilts.TryGetValue(view.Category, out var t) ? t : 0f;
                chip.localRotation = Quaternion.Euler(0f, 0f, tilt);
                text.text = nameOf(view.Category);
                PrefabUtility.RecordPrefabInstancePropertyModifications(chip);
                PrefabUtility.RecordPrefabInstancePropertyModifications(text);
                done.Add($"{view.Category} {tilt:+0.0;-0.0}°");
            }
            // overrides left on an earlier strip's parts (rebuilt above) point at nothing now: drop them
            PrefabUtility.RemoveUnusedOverrides(bins.Select(b => PrefabUtility.GetOutermostPrefabInstanceRoot(b.gameObject))
                .Where(g => g != null).Distinct().ToArray(), InteractionMode.AutomatedAction);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return $"{scene.name}: {string.Join(", ", done)} (saved)";
        }
    }
}
