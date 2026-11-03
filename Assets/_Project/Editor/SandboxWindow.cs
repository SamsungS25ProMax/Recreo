using System.Collections.Generic;
using System.Linq;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Recreo.EditorTools
{
    /// Recreo → Sandbox: every number the developer may want to tune by hand, in one window (30 Oct 2026). It draws the
    /// normal Inspector of each tuning asset (PlayFieldConfig, the three levels, ChallengeConfig, ScoringConfig) and of
    /// the item and bin prefabs' animation settings, so it adds no rules of its own. The assets are the single place each value lives; the game reads them while it runs,
    /// so most changes made during Play Mode show at once and are kept when Play stops. Editor only: it is not part of
    /// a build.
    public class SandboxWindow : EditorWindow
    {
        const string DataFolder = "Assets/_Project/Data";
        const string ItemCardPrefab = "Assets/_Project/Prefabs/UI/UI_ItemCard.prefab";
        const string BinPrefab = "Assets/_Project/Prefabs/UI/UI_Bin.prefab";

        static readonly string[] Tabs = { "Items & 3D", "Levels", "Challenge", "Scoring", "Feel" };

        readonly Dictionary<Object, Editor> editors = new();
        int tab;
        Vector2 scroll;
        List<PlayFieldConfig> playFields;
        List<LevelData> levels;
        List<ChallengeConfig> challenges;
        List<ScoringConfig> scorings;
        DraggableItemView itemCard;
        BinView bin;

        [MenuItem("Recreo/Sandbox (tuning)")]
        static void Open()
        {
            var window = GetWindow<SandboxWindow>("Recreo Sandbox");
            window.minSize = new Vector2(560f, 480f);
        }

        void OnEnable() => Refresh();
        void OnFocus() => Refresh();
        void OnProjectChange() => Refresh();

        void OnDisable()
        {
            foreach (var editor in editors.Values)
                if (editor != null) DestroyImmediate(editor);
            editors.Clear();
        }

        void Refresh()
        {
            playFields = Find<PlayFieldConfig>();
            levels = Find<LevelData>().OrderBy(l => l.LevelNumber).ToList();
            challenges = Find<ChallengeConfig>();
            scorings = Find<ScoringConfig>();
            var cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ItemCardPrefab);
            itemCard = cardPrefab != null ? cardPrefab.GetComponent<DraggableItemView>() : null;
            var binPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BinPrefab);
            bin = binPrefab != null ? binPrefab.GetComponent<BinView>() : null;
        }

        static List<T> Find<T>() where T : Object =>
            AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { DataFolder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToList();

        void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Changes are saved in the assets (also while playing) and can be undone with Ctrl+Z. " +
                "Press Save to write them to disk now. Hover over a field for what it does.",
                MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                tab = GUILayout.Toolbar(tab, Tabs);
                if (GUILayout.Button("Save", GUILayout.Width(60))) AssetDatabase.SaveAssets();
            }

            scroll = EditorGUILayout.BeginScrollView(scroll, GUIStyle.none, GUI.skin.verticalScrollbar);
            switch (tab)
            {
                case 0:
                    Help("Item size and spacing, the timer outline and its colours, the 3D items and bins, the lids, the " +
                         "clock warning and the pause before the results. Shared by the levels and Challenge. In Play Mode: " +
                         "spin, outline colours, lids and the clock apply at once; item size, spacing and outline width to " +
                         "the next item; texture sizes and bin framing when the scene starts again.");
                    foreach (var asset in playFields) DrawAsset(asset, true);
                    break;
                case 1:
                    Help("Each level's bins, items, time limit, how many items at once, how long each item lasts before " +
                         "it disappears (Item Lifetime Seconds) and the gap between items. These are the report's numbers " +
                         "(Table 3.2): if you change one on purpose, update ContentTests and DEVELOPMENT_LOG.md too.");
                    foreach (var asset in levels) DrawAsset(asset, false);
                    break;
                case 2:
                    Help("Challenge mode: start time, lives, points, how long items last at the start and at the hardest " +
                         "(Start / Min Lifetime Seconds), the steps, the combo, golden items and how much shorter their " +
                         "life is (Golden Lifetime Factor).");
                    foreach (var asset in challenges) DrawAsset(asset, false);
                    break;
                case 3:
                    Help("Points by attempt, the time bonus and the star thresholds (the report's scoring rules).");
                    foreach (var asset in scorings) DrawAsset(asset, false);
                    break;
                case 4:
                    Help("How an item and a bin move: the grow on hover and drag, the glide back, the shrink into the bin, " +
                         "a missed item's pause and flight, the name bubble, the golden sparkle; the bin's hover size and its " +
                         "points text (rise, time, colours). These live on the two prefabs (UI_ItemCard, UI_Bin), so a change " +
                         "reaches the next item, or the bins when the scene starts again. Leave the Parts references alone.");
                    if (itemCard != null) DrawAsset(itemCard, false); else Help("UI_ItemCard.prefab not found.");
                    if (bin != null) DrawAsset(bin, false); else Help("UI_Bin.prefab not found.");
                    break;
            }
            EditorGUILayout.EndScrollView();
        }

        static void Help(string text) => EditorGUILayout.HelpBox(text, MessageType.None);

        void DrawAsset(Object asset, bool canReset)
        {
            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(asset is Component ? $"{asset.name} ({asset.GetType().Name})" : asset.name,
                    EditorStyles.boldLabel);
                if (GUILayout.Button("Select", GUILayout.Width(60)))
                {
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
                // Only for assets whose defaults in code are the shipped values (PlayFieldConfig); a level's defaults
                // would wipe its item list.
                if (canReset && GUILayout.Button("Reset to defaults", GUILayout.Width(120)) &&
                    EditorUtility.DisplayDialog("Reset to defaults",
                        $"Put every value in {asset.name} back to the values the game shipped with?", "Reset", "Cancel"))
                {
                    ResetToDefaults(asset);
                }
            }

            if (!editors.TryGetValue(asset, out var editor) || editor == null)
            {
                editor = Editor.CreateEditor(asset);
                editors[asset] = editor;
            }
            editor.OnInspectorGUI();
        }

        static void ResetToDefaults(Object asset)
        {
            var defaults = CreateInstance(asset.GetType());
            var assetName = asset.name; // CopySerialized also copies the (empty) name, which must match the file
            Undo.RecordObject(asset, "Reset to defaults");
            EditorUtility.CopySerialized(defaults, asset);
            asset.name = assetName;
            DestroyImmediate(defaults);
            EditorUtility.SetDirty(asset);
        }
    }
}
