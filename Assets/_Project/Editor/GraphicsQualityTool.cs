using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Settings;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D105 (22 Dec 2026): the Low, Medium and High quality levels with a URP asset each, and Settings' Graphics row and
    /// 60 fps checkbox. Safe to run again.
    public static class GraphicsQualityTool
    {
        const string Folder = "Assets/Settings/";

        [MenuItem("Recreo/Tools/Graphics quality/Set up the quality levels")]
        static void LevelsMenu() => Debug.Log(BuildLevels());

        [MenuItem("Recreo/Tools/Graphics quality/Build the Settings controls (MainMenu open)")]
        static void ControlsMenu() => Debug.Log(BuildControls());

        public static string BuildLevels()
        {
            var high = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Folder + "UniversalRP.asset");
            var pipelines = new Dictionary<string, RenderPipelineAsset>
            {
                { "Low", Pipeline("UniversalRP_Low", 0.7f, 1024, false) },
                { "Medium", Pipeline("UniversalRP_Medium", 0.85f, 2048, true) },
                { "High", high },
            };
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var levels = settings.FindProperty("m_QualitySettings");
            var all = Enumerable.Range(0, levels.arraySize).Select(i => levels.GetArrayElementAtIndex(i)).ToList();
            foreach (var level in all)
            {
                if (!pipelines.TryGetValue(level.FindPropertyRelative("name").stringValue, out var pipeline)) continue;
                level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;
                // Unity's own Low and Medium also shrink every picture's texture and drop skinning and filtering
                level.FindPropertyRelative("globalTextureMipmapLimit").intValue = 0;
                level.FindPropertyRelative("anisotropicTextures").intValue = 1;
                level.FindPropertyRelative("skinWeights").intValue = 4;
                level.FindPropertyRelative("lodBias").floatValue = 2f;
                level.FindPropertyRelative("vSyncCount").intValue = 1;
            }
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return "Low, Medium and High set up";
        }

        static UniversalRenderPipelineAsset Pipeline(string name, float scale, int shadowMap, bool hdr)
        {
            var path = Folder + name + ".asset";
            if (AssetDatabase.LoadAssetAtPath<Object>(path) == null) AssetDatabase.CopyAsset(Folder + "UniversalRP.asset", path);
            var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
            asset.renderScale = scale;
            asset.supportsHDR = hdr;
            asset.mainLightShadowmapResolution = shadowMap;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        // Two columns: language and sound on the left; graphics and the three checkboxes on the right.
        public static string BuildControls()
        {
            var view = Object.FindAnyObjectByType<SettingsView>(FindObjectsInactive.Include);
            if (view == null) return "open MainMenu first";
            var root = view.transform;
            var strings = UiKitTool.SetStrings(new Dictionary<string, (string ms, string en)>
            {
                // Malay drafts for the developer to review
                { "settings.graphics", ("Grafik", "Graphics") },
                { "settings.graphics.low", ("Rendah", "Low") },
                { "settings.graphics.medium", ("Sederhana", "Medium") },
                { "settings.graphics.high", ("Tinggi", "High") },
                { "settings.sixtyFps", ("Gerakan lebih lancar (60 fps)", "Smoother motion (60 fps)") },
            });
            if (strings != null) return strings;
            foreach (var old in new[] { "GraphicsLabel", "GraphicsLow", "GraphicsMedium", "GraphicsHigh", "SixtyFpsToggle" })
                if (root.Find(old) != null) Object.DestroyImmediate(root.Find(old).gameObject);

            const float left = -455f, right = 455f;
            Put(root, "LanguageLabel", left, 320f, 800f);
            Put(root, "MalayButton", left - 215f, 225f, 410f);
            Put(root, "EnglishButton", left + 215f, 225f, 410f);
            Put(root, "AudioSettings", left, 25f);
            Put(root, "ResetButton", -205f, -270f);
            Put(root, "ClearLeaderboardButton", 205f, -270f);

            Copy(root, "LanguageLabel", "GraphicsLabel", "settings.graphics", right, 320f);
            var so = new SerializedObject(view);
            var buttons = so.FindProperty("graphicsButtons");
            var labels = so.FindProperty("graphicsLabels");
            buttons.arraySize = labels.arraySize = 3;
            var names = new[] { "Low", "Medium", "High" };
            for (var i = 0; i < 3; i++)
            {
                var button = Copy(root, "EnglishButton", "Graphics" + names[i], "settings.graphics." + names[i].ToLowerInvariant(),
                    right + (i - 1) * 285f, 225f);
                button.sizeDelta = new Vector2(270f, 110f);
                buttons.GetArrayElementAtIndex(i).objectReferenceValue = button.GetComponent<Button>();
                labels.GetArrayElementAtIndex(i).objectReferenceValue = button.GetComponentInChildren<TMP_Text>(true);
            }
            var sixty = Copy(root, "BinNamesToggle", "SixtyFpsToggle", "settings.sixtyFps", right, 120f);
            so.FindProperty("sixtyFpsToggle").objectReferenceValue = sixty.GetComponent<Toggle>();
            so.ApplyModifiedPropertiesWithoutUndo();
            var row = 0;
            foreach (var name in new[] { "SixtyFpsToggle", "ReduceMotionToggle", "BinNamesToggle" })
            {
                Put(root, name, right, 120f - 85f * row++, 700f);
                root.Find(name).GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
            }
            EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
            EditorSceneManager.SaveScene(view.gameObject.scene);
            return "Settings: Graphics and 60 fps built";
        }

        static void Put(Transform root, string name, float x, float y, float width = 0f)
        {
            var rect = (RectTransform)root.Find(name);
            rect.anchoredPosition = new Vector2(x, y);
            if (width > 0f) rect.sizeDelta = new Vector2(width, rect.sizeDelta.y);
        }

        static RectTransform Copy(Transform root, string source, string name, string key, float x, float y)
        {
            var from = root.Find(source);
            var copy = (RectTransform)Object.Instantiate(from.gameObject, root).transform;
            copy.name = name;
            copy.SetSiblingIndex(from.GetSiblingIndex() + 1);
            copy.anchoredPosition = new Vector2(x, y);
            var text = copy.GetComponentInChildren<TMP_Text>(true);
            var localized = text.GetComponent<LocalizedText>();
            if (localized == null) localized = text.gameObject.AddComponent<LocalizedText>();
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
            return copy;
        }
    }
}
