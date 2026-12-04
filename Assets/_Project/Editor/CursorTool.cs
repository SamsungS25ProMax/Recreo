using Recreo.Cursors;
using Recreo.Data;
using UnityEditor;
using UnityEngine;

namespace Recreo.EditorTools
{
    /// The kraft cursor set (D85, 2 Dec 2026). The developer approved the five cursors in Figma (file "Recreo - UI mockup
    /// v1.8 (Copy)", frame "Main menu extras · V": Cursor/Default 2028:4990, Cursor/Hover 2028:5000, Cursor/Press
    /// 2028:5010, Cursor/Grab 2028:5031, Cursor/Drag 2028:5065; the two hands were redrawn once on their request,
    /// "the finger look thin and the thumb look abnormal"). They are exported 48 px from Export/Cursor_Default …
    /// Export/Cursor_Drag (2028:5158–2028:5162) into Art/UI/Cursors/ (not Art/UI/Px_*: that import rule makes sprites).
    ///
    /// Recreo → Tools → UI kit → Cursor set (Systems prefab):
    ///  1. imports the five pictures as Texture Type Cursor (readable, no mipmaps, uncompressed, clamped);
    ///  2. makes or updates Data/Config/CursorConfig.asset with the pictures and the hotspots written on the Figma
    ///     components (the arrows' tip (4, 3), the open hand's palm (24, 22), the closed hand's middle (24, 24));
    ///  3. adds CursorService to the root of Resources/Systems.prefab (next to AudioService) and wires the config.
    /// Safe to run again.
    public static class CursorTool
    {
        public const string Folder = "Assets/_Project/Art/UI/Cursors/";
        public const string ConfigPath = "Assets/_Project/Data/Config/CursorConfig.asset";
        public const string SystemsPrefab = "Assets/_Project/Resources/Systems.prefab";

        public static readonly (CursorKind kind, string file, Vector2 hotspot)[] Set =
        {
            (CursorKind.Default, "Cursor_Default.png", new Vector2(4, 3)),
            (CursorKind.Hover, "Cursor_Hover.png", new Vector2(4, 3)),
            (CursorKind.Press, "Cursor_Press.png", new Vector2(4, 3)),
            (CursorKind.Grab, "Cursor_Grab.png", new Vector2(24, 22)),
            (CursorKind.Drag, "Cursor_Drag.png", new Vector2(24, 24)),
        };

        [MenuItem("Recreo/Tools/UI kit/Cursor set (Systems prefab)")]
        static void Menu() => Debug.Log("Cursor set: " + Build());

        public static string Build()
        {
            var config = AssetDatabase.LoadAssetAtPath<CursorConfig>(ConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<CursorConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            var missing = 0;
            foreach (var (kind, file, hotspot) in Set)
            {
                var path = Folder + file;
                if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                {
                    Debug.LogWarning("Cursor set: missing " + path);
                    missing++;
                    continue;
                }
                importer.textureType = TextureImporterType.Cursor;
                importer.isReadable = true;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
                config.Set(kind, AssetDatabase.LoadAssetAtPath<Texture2D>(path), hotspot);
            }
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();

            var root = PrefabUtility.LoadPrefabContents(SystemsPrefab);
            try
            {
                if (!root.TryGetComponent<CursorService>(out var service)) service = root.AddComponent<CursorService>();
                var so = new SerializedObject(service);
                so.FindProperty("config").objectReferenceValue = config;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, SystemsPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            return $"{Set.Length - missing} of {Set.Length} cursors imported, {ConfigPath} filled, CursorService on {SystemsPrefab}";
        }
    }
}
