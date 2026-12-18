using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Recreo.EditorTools
{
    /// D96 (item 6 of the 9 Dec plan, 13 Dec 2026): Patrick Hand replaces Archivo Medium and Archivo Bold in every text.
    /// The developer: "replaced the AI looking front with Patrick Hand, not just in credit menu". Not changed: the button
    /// labels in Archivo ExtraBold ("Don't change the box font") and the Saira Stencil One titles.
    ///
    /// Recreo → Tools → UI kit → Body text in Patrick Hand (D96):
    /// 1. Patrick Hand's font asset gets the game's characters in its atlas and NO fallback font. A fallback was tried
    ///    first (Archivo Medium, for a nickname's letters) and broke every bold text: for a bold letter TextMeshPro looks
    ///    in the fallbacks before it thickens Patrick Hand, so bold text came out in Archivo Bold (seen in Play, 13 Dec
    ///    2026). Archivo has no more scripts than Patrick Hand (Latin only), so a letter neither has (Chinese, Tamil)
    ///    still shows TextMeshPro's square from its default font, as before.
    /// 2. The Results' mistake row "{0} → {1}" becomes "{0}: {1}" (Patrick Hand has no arrow; the developer's choice).
    /// 3. Every prefab under Assets/_Project, then every scene in Assets/_Project/Scenes: each text in Archivo Medium or
    ///    Bold becomes Patrick Hand, 15 % bigger (its autosize range too) with its line spacing 30 tighter
    ///    (UiKitTool.BodyScale / BodyLineSpacing: Patrick Hand reads smaller and its lines are taller). A text that was
    ///    in Archivo Bold gets FontStyles.Bold (TextMeshPro draws it thicker; Patrick Hand has one weight). The credits'
    ///    headings (credits.*.heading) become Permanent Marker at their size instead. An input field's own font
    ///    (the nickname field) becomes Patrick Hand too.
    /// Texts inside a prefab instance are left to their prefab (no scene overrides the font of one). Safe to run again:
    /// a text already in Patrick Hand is not touched, so nothing is scaled twice. Reopens the scene that was open.
    public static class BodyFontTool
    {
        const string MediumName = "Archivo Medium SDF";
        const string BoldName = "Archivo Bold SDF";
        internal const string MistakeRowKey = "results.mistakeRow";

        class Fonts { public TMP_FontAsset hand, marker; }

        [MenuItem("Recreo/Tools/UI kit/Body text in Patrick Hand (D96)")]
        static void ApplyMenu() => Debug.Log("Patrick Hand (D96): " + Apply());

        public static string Apply()
        {
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var setUp = SetUpFont();
            if (setUp != null) return setUp;
            var strings = UiKitTool.SetStrings(new Dictionary<string, (string ms, string en)>
            {
                { MistakeRowKey, ("{0}: {1}", "{0}: {1}") },   // was "{0} → {1}"; {0} the item, {1} its bin (coloured)
            });
            if (strings != null) return strings;

            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();
            var log = new List<string>();
            foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var n = ApplyTo(root, LoadFonts(), Path.GetFileNameWithoutExtension(path), log);
                    if (n == 0) continue;
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                    report.Add($"{Path.GetFileNameWithoutExtension(path)} {n}");
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            foreach (var path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var fonts = LoadFonts();   // after OpenScene: opening a scene unloads assets no open scene uses
                var n = scene.GetRootGameObjects().Sum(r => ApplyTo(r, fonts, scene.name, log));
                n += ApplyNudges(scene, log);
                if (n == 0) continue;
                EditorSceneManager.SaveScene(scene);
                report.Add($"{scene.name} {n}");
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            foreach (var line in log) Debug.Log("[Patrick Hand] " + line);
            return report.Count == 0 ? "nothing left in Archivo Medium or Bold" : "changed " + string.Join(", ", report);
        }

        /// Small layout fixes after the swap, each seen in Play on 13 Dec 2026: Patrick Hand 15 % bigger is taller than the
        /// Archivo it replaced and touched what sits next to it. (scene, parent, object, y, font size or 0 to keep it)
        internal static readonly (string scene, string parent, string name, float y, float size)[] Nudges =
        {
            ("Gameplay", "HUD", "SettingLabel", -168f, 0f),              // reached 22 px up under the Level chip
            ("MainMenu", "AchievementsCanvas", "CountLabel", -164f, 0f),  // 1 px under the title plate
            ("MainMenu", "AchievementsCanvas", "RankLabel", -199f, 30f),  // touched the first row: back to its Archivo size
            ("MainMenu", "LeaderboardCanvas", "Subtitle", -164f, 0f),     // close under the title plate, as on Achievements
        };

        static int ApplyNudges(UnityEngine.SceneManagement.Scene scene, List<string> log)
        {
            var n = 0;
            var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<RectTransform>(true)).ToList();
            foreach (var fix in Nudges.Where(f => f.scene == scene.name))
            {
                var rt = all.FirstOrDefault(t => t.name == fix.name && t.parent != null && t.parent.name == fix.parent);
                if (rt == null) { log.Add($"{scene.name}: {fix.parent}/{fix.name} not found, not moved"); continue; }
                var text = rt.GetComponent<TMP_Text>();
                var sized = fix.size <= 0f || text == null || Mathf.Approximately(text.fontSize, fix.size);
                if (Mathf.Approximately(rt.anchoredPosition.y, fix.y) && sized) continue;
                Undo.RecordObject(rt, "Patrick Hand layout fix");
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, fix.y);
                if (!sized)
                {
                    Undo.RecordObject(text, "Patrick Hand layout fix");
                    text.fontSize = fix.size;
                    if (text.enableAutoSizing) text.fontSizeMax = fix.size;
                }
                log.Add($"{scene.name}: {fix.parent}/{fix.name} at y {fix.y}" + (fix.size > 0f ? $", size {fix.size}" : ""));
                n++;
            }
            return n;
        }

        /// Patrick Hand's font asset: the game's characters added to its atlas, and no fallback font (see above).
        internal static string SetUpFont()
        {
            var hand = UiKitTool.MakeFont(UiKitTool.HandFontTtf, UiKitTool.HandFont);
            if (hand == null) return "missing PatrickHand SDF";
            if (hand.fallbackFontAssetTable is { Count: > 0 })
            {
                hand.fallbackFontAssetTable.Clear();
                hand.ReadFontAssetDefinition();   // forgets the bold letters it already took from a fallback
            }
            hand.TryAddCharacters(UiKitTool.Characters, out _);
            EditorUtility.SetDirty(hand);
            AssetDatabase.SaveAssets();
            return null;
        }

        static Fonts LoadFonts() => new()
        {
            hand = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitTool.HandFont),
            marker = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(MenuLogoTool.LogoFont),
        };

        static bool IsArchivoText(TMP_FontAsset font) => font != null && (font.name == MediumName || font.name == BoldName);

        static int ApplyTo(GameObject root, Fonts fonts, string where, List<string> log)
        {
            var changes = 0;
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                // A text of a nested prefab or of a prefab in a scene follows its own prefab, which is changed itself.
                if (PrefabUtility.IsPartOfPrefabInstance(text) || !IsArchivoText(text.font)) continue;
                var wasBold = text.font.name == BoldName;
                var isHeading = text.name.StartsWith("credits.") && text.name.EndsWith(".heading");
                if (isHeading)
                {
                    text.font = fonts.marker;
                    text.fontSharedMaterial = fonts.marker.material;
                    log.Add($"{where}:{text.name} → Permanent Marker {text.fontSize}");
                }
                else
                {
                    text.font = fonts.hand;
                    text.fontSharedMaterial = fonts.hand.material;
                    if (wasBold) text.fontStyle |= FontStyles.Bold;
                    var before = text.fontSize;
                    text.fontSize = UiKitTool.BodySize(text.fontSize);
                    if (text.enableAutoSizing)
                    {
                        text.fontSizeMax = UiKitTool.BodySize(text.fontSizeMax);
                        text.fontSizeMin = UiKitTool.BodySize(text.fontSizeMin);
                    }
                    text.lineSpacing += UiKitTool.BodyLineSpacing;
                    // the Results' sample mistake row, seen in Edit Mode: the colon of the new row format
                    if (text.text != null && text.text.Contains(" → ")) text.text = text.text.Replace(" → ", ": ");
                    log.Add($"{where}:{text.name} → Patrick Hand {before} → {text.fontSize}{(wasBold ? " bold" : "")}");
                }
                UiKitTool.Mark(text);
                changes++;
            }
            // An input field keeps a font of its own, which it gives its texts when set from code.
            foreach (var input in root.GetComponentsInChildren<TMP_InputField>(true))
            {
                if (PrefabUtility.IsPartOfPrefabInstance(input) || !IsArchivoText(input.fontAsset)) continue;
                var so = new SerializedObject(input);
                so.FindProperty("m_GlobalFontAsset").objectReferenceValue = fonts.hand;
                so.ApplyModifiedPropertiesWithoutUndo();
                UiKitTool.Mark(input);
                log.Add($"{where}:{input.name} input field → Patrick Hand");
                changes++;
            }
            return changes;
        }
    }
}
