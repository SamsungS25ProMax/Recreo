using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D108 (16 Dec 2026): the crumpled cardboard UI, made with Nano Banana 3, one picture per size (the developer's
    /// choice of 13 Dec, agreed in detail on 16 Dec; ArtSource/UI/D108_Cardboard_Prompts.md). This tool puts the button
    /// pictures (sheet A) on every button and tick box of every prefab and scene:
    /// - the pictures are Art/UI/Cardboard/Cb_Button_<W>x<H>.png and Cb_Button_Square.png, cut from the developer's sheet
    ///   by ArtSource/UI/cut_d108_sheet.ps1 at 1.5 times their size in the game, grey like Px_Box;
    /// - a button whose box is the kit's Px_Box or Px_Card takes the picture of its own size (within 3 units), drawn
    ///   Simple (each picture is made for its size, so nothing stretches or tiles); a square one (60 to 116 units) takes
    ///   the square; a size with no picture keeps its box and is listed in the report;
    /// - a tinted box keeps its colour (green, blue, red, the language buttons' kraft track: the tints already divide by
    ///   the grey body, 235 / 255, and the pictures' median grey is the same 0.92); a kraft card, used white until now,
    ///   takes the kraft colour as a tint (CardboardKitTool.KraftTint), so it stays kraft;
    /// - the words and icons keep their D97 colours (CardboardKitTool.LabelColour knows the new pictures);
    /// - the Recycling Guide's tabs swap their sprites at run time: both become the square, and the closed tabs' tint
    ///   (RecyclingGuideView.closedTabColor) becomes the kraft tint.
    /// Changes are made only where a value differs, so prefab instances keep inheriting and running it again changes
    /// nothing. Run CardboardKitTool's Apply the cardboard look (D72) and Cardboard Freeze buttons before this, not
    /// after: they put the kit's boxes back. Recreo → Tools → UI kit → Crumpled cardboard buttons (D108).
    public static class CrumpledCardboardTool
    {
        internal const string Folder = UiKitTool.UiFolder + "Cardboard/";
        const float SizeSlack = 3f;                       // UI units a button may differ from its picture's size
        const float SquareMin = 60f, SquareMax = 116f;    // the square picture: tick boxes (64) to the Back buttons (112)

        [MenuItem("Recreo/Tools/UI kit/Crumpled cardboard buttons (D108)")]
        static void ApplyMenu() => Debug.Log("Crumpled cardboard buttons: " + ApplyAll(false));

        [MenuItem("Recreo/Tools/UI kit/Report what the crumpled cardboard buttons would change")]
        static void ReportMenu() => Debug.Log("Crumpled cardboard buttons (dry run): " + ApplyAll(true));

        class Pictures
        {
            public readonly List<(Vector2 size, Sprite sprite)> sized = new();
            public Sprite square, box, card;
            public readonly SortedDictionary<string, int> unmatched = new(); // "WxH (sprite)" → buttons left as they were
            public readonly List<string> log = new();
        }

        /// Applies the pictures to every prefab under Assets/_Project and every scene in Assets/_Project/Scenes, then
        /// reopens the scene that was open. With dryRun nothing is saved; the report lists what would change.
        public static string ApplyAll(bool dryRun)
        {
            var pictures = Load(out var missing);
            if (pictures == null) return "missing: " + missing;
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();

            foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var n = ApplyTo(root, pictures, Path.GetFileNameWithoutExtension(path));
                    if (n == 0) continue;
                    if (!dryRun) PrefabUtility.SaveAsPrefabAsset(root, path);
                    report.Add($"{Path.GetFileNameWithoutExtension(path)} {n}");
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            foreach (var path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                // opening a scene unloads assets the closed one used: take fresh references (the report carries on)
                var fresh = Load(out _);
                fresh.log.AddRange(pictures.log);
                foreach (var u in pictures.unmatched) fresh.unmatched[u.Key] = u.Value;
                pictures = fresh;
                var n = scene.GetRootGameObjects().Sum(r => ApplyTo(r, pictures, scene.name));
                if (n == 0) continue;
                if (!dryRun) EditorSceneManager.SaveScene(scene);
                report.Add($"{scene.name} {n}");
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            foreach (var line in pictures.log) Debug.Log("[Crumpled] " + line);
            var left = pictures.unmatched.Count == 0 ? "" : "; no picture for " + string.Join(", ", pictures.unmatched.Select(u => $"{u.Key} ×{u.Value}"));
            var summary = (report.Count == 0 ? "nothing to change" : "changed " + string.Join(", ", report)) + left;
            // a dry run lists every button it would change, grouped by picture
            return dryRun
                ? summary + " (dry run: nothing saved)\n" + string.Join("\n", pictures.log.GroupBy(l => l.Substring(l.IndexOf('→') + 2)).OrderBy(g => g.Key)
                    .Select(g => g.Key + ": " + string.Join(", ", g.Select(l => l.Substring(0, l.IndexOf(' '))))))
                : summary;
        }

        static Pictures Load(out string missing)
        {
            var p = new Pictures
            {
                box = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Box.png"),
                card = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Card.png"),
            };
            foreach (var path in Directory.GetFiles(Folder, "Cb_Button_*.png").Select(f => f.Replace('\\', '/')))
            {
                var sprite = UiKitTool.LoadSprite(path);
                if (sprite == null) continue;
                var name = Path.GetFileNameWithoutExtension(path).Substring("Cb_Button_".Length);
                if (name == "Square") { p.square = sprite; continue; }
                var parts = name.Split('x');
                if (parts.Length == 2 && int.TryParse(parts[0], out var w) && int.TryParse(parts[1], out var h))
                    p.sized.Add((new Vector2(w, h), sprite));
            }
            var gaps = new List<string>();
            if (p.box == null) gaps.Add("Px_Box"); if (p.card == null) gaps.Add("Px_Card");
            if (p.square == null) gaps.Add(Folder + "Cb_Button_Square.png");
            if (p.sized.Count == 0) gaps.Add(Folder + "Cb_Button_<W>x<H>.png (run ArtSource/UI/cut_d108_sheet.ps1)");
            missing = string.Join(", ", gaps);
            return gaps.Count == 0 ? p : null;
        }

        /// The picture made for a box of this size, or null.
        static Sprite PictureFor(Vector2 size, Pictures p)
        {
            if (Mathf.Abs(size.x - size.y) <= SizeSlack && size.x >= SquareMin && size.x <= SquareMax) return p.square;
            foreach (var (s, sprite) in p.sized)
                if (Mathf.Abs(size.x - s.x) <= SizeSlack && Mathf.Abs(size.y - s.y) <= SizeSlack) return sprite;
            return null;
        }

        static int ApplyTo(GameObject root, Pictures p, string where)
        {
            var changes = 0;
            var faces = new HashSet<Image>();
            foreach (var button in root.GetComponentsInChildren<Button>(true))
                if (button.targetGraphic is Image image) faces.Add(image);
            foreach (var toggle in root.GetComponentsInChildren<Toggle>(true))
                if (toggle.targetGraphic is Image image) faces.Add(image);

            foreach (var image in faces)
            {
                var s = image.sprite;
                var fromCard = s == p.card;
                var crumpled = CardboardKitTool.IsCrumpled(s);
                if (!(s == p.box || fromCard || crumpled)) continue;
                var size = image.rectTransform.rect.size;
                var picture = PictureFor(size, p);
                if (picture == null)
                {
                    var key = $"{Mathf.RoundToInt(size.x)}x{Mathf.RoundToInt(size.y)} ({s.name})";
                    p.unmatched[key] = p.unmatched.TryGetValue(key, out var c) ? c + 1 : 1;
                    continue;
                }
                var colour = fromCard ? CardboardKitTool.KraftTint(image.color.a) : image.color;
                if (image.sprite == picture && image.type == Image.Type.Simple && image.color == colour && !image.preserveAspect) continue;
                image.sprite = picture;
                image.type = Image.Type.Simple;
                image.preserveAspect = false;
                image.color = colour;
                image.pixelsPerUnitMultiplier = 1f;
                UiKitTool.Mark(image);
                changes++;
                p.log.Add($"{where}:{image.name} {s.name} → {picture.name}{(fromCard ? " (kraft tint)" : "")}");
            }

            // The Recycling Guide's tabs: their sprites and the closed tabs' tint are set at run time from the view.
            foreach (var guide in root.GetComponentsInChildren<RecyclingGuide.RecyclingGuideView>(true))
            {
                var so = new SerializedObject(guide);
                var open = so.FindProperty("openTabSprite");
                var closed = so.FindProperty("closedTabSprite");
                var closedColour = so.FindProperty("closedTabColor");
                if (open == null || closed == null || closedColour == null) { p.log.Add($"{where}: RecyclingGuideView has no tab fields"); continue; }
                if (open.objectReferenceValue != p.square) { open.objectReferenceValue = p.square; changes++; }
                if (closed.objectReferenceValue != p.square) { closed.objectReferenceValue = p.square; changes++; }
                var kraft = CardboardKitTool.KraftTint(1f);
                if (closedColour.colorValue != kraft) { closedColour.colorValue = kraft; changes++; }
                if (so.hasModifiedProperties)
                {
                    so.ApplyModifiedPropertiesWithoutUndo();
                    UiKitTool.Mark(guide);
                    p.log.Add($"{where}: RecyclingGuideView tabs → {p.square.name}, closed tabs kraft");
                }
            }
            return changes;
        }
    }
}
