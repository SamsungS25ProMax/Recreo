using System.IO;
using Recreo.Data;
using Recreo.Town;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Recreo.EditorTools
{
    /// The click ripple in the walkable town (D84, 2 Dec 2026). Figma: file "Recreo - UI mockup v1.8 (Copy)", frame
    /// "Main menu extras · V" (node 2028:4972), components Click/Ring (2028:5087) and Click/Chevron (2028:5091), exported
    /// from the frames Export/Px_ClickRing (2028:5206, 256 px) and Export/Px_ClickChevron (2028:5210, 128 px). In the
    /// project they are TOWN_ClickRing.png and TOWN_ClickChevron.png in Art/Models/Town/ (beside TOWN_PathDot), not in
    /// Art/UI: they are textures for 3D quads on the ground, and UiKitTool's import rule makes every Art/UI/Px_* file a UI
    /// sprite without mipmaps.
    ///
    /// Recreo → Tools → Town → Build tap ripples (MainMenu, open scene):
    ///  1. sets the two textures' import (plain textures with mipmaps, clamped, alpha is transparency);
    ///  2. makes the materials TOWN_ClickRing and TOWN_ClickChevron (URP Unlit, transparent, like TOWN_PathDots);
    ///  3. saves the prefab Prefabs/Town/Town_TapRipple (a TapRippleView with a ring and four chevrons on flat quads);
    ///  4. puts the pool Town/TapRipples (TapRipplePool) in the scene with PoolSize copies of the prefab, saved inactive;
    ///  5. wires TownInstaller → Ripples and AudioConfig → Town Tap (Kenney's drop_002, CC0), and saves the scene.
    /// Safe to run again: it rebuilds its own prefab and pool. The ripple's timing, sizes and colour are fields on the
    /// prefab's TapRippleView (change them there, not here); the pool size is PoolSize below.
    public static class TapRippleTool
    {
        const string RingTexture = "Assets/_Project/Art/Models/Town/TOWN_ClickRing.png";
        const string ChevronTexture = "Assets/_Project/Art/Models/Town/TOWN_ClickChevron.png";
        const string PrefabFolder = "Assets/_Project/Prefabs/Town";
        public const string PrefabPath = PrefabFolder + "/Town_TapRipple.prefab";
        const string TapSound = "Assets/_Project/Audio/SFX/drop_002.ogg";
        const string AudioConfigPath = "Assets/_Project/Data/Config/AudioConfig.asset";
        public const string PoolName = "TapRipples";
        public const int PoolSize = 4; // quick taps leave two or three fading ripples; a fourth tap restarts the oldest
        static readonly string[] ChevronNames = { "Chevron_N", "Chevron_E", "Chevron_S", "Chevron_W" };

        [MenuItem("Recreo/Tools/Town/Build tap ripples (MainMenu, open scene)")]
        static void Menu() => Debug.Log("Tap ripples: " + Build(true));

        public static string Build(bool save)
        {
            var town = GameObject.Find("Dioramas/Diorama_Menu/Town");
            if (town == null) return "open the MainMenu scene first (Dioramas/Diorama_Menu/Town missing)";
            var layer = LayerMask.NameToLayer("Diorama3D");
            if (layer < 0) return "the Diorama3D layer is missing";

            var ringTex = ImportTexture(RingTexture);
            var chevronTex = ImportTexture(ChevronTexture);
            if (ringTex == null || chevronTex == null) return "missing " + RingTexture + " or " + ChevronTexture;
            // white texture × white colour: the ripple's tint is set per renderer by TapRippleView (a MaterialPropertyBlock)
            var ringMat = TownTool.UnlitMaterial("TOWN_ClickRing", ringTex, Color.white);
            var chevronMat = TownTool.UnlitMaterial("TOWN_ClickChevron", chevronTex, Color.white);

            var prefab = SavePrefab(layer, ringMat, chevronMat);
            if (prefab == null) return "could not save " + PrefabPath;

            // The pool: an empty under the town, with the saved copies (rebuilt each run).
            var poolTr = town.transform.Find(PoolName);
            GameObject poolGo;
            if (poolTr != null) poolGo = poolTr.gameObject;
            else
            {
                poolGo = new GameObject(PoolName);
                poolGo.transform.SetParent(town.transform, false);
            }
            poolGo.layer = layer;
            poolGo.transform.localPosition = Vector3.zero;
            poolGo.transform.localRotation = Quaternion.identity;
            poolGo.transform.localScale = Vector3.one;
            for (var i = poolGo.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(poolGo.transform.GetChild(i).gameObject);
            var views = new TapRippleView[PoolSize];
            for (var i = 0; i < PoolSize; i++)
            {
                var copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, poolGo.transform);
                copy.name = "Ripple_" + (i + 1);
                copy.transform.localPosition = Vector3.zero;
                copy.SetActive(false); // shown only while it plays
                views[i] = copy.GetComponent<TapRippleView>();
            }
            var pool = poolGo.GetComponent<TapRipplePool>();
            if (pool == null) pool = poolGo.AddComponent<TapRipplePool>();
            var so = new SerializedObject(pool);
            var list = so.FindProperty("ripples");
            list.arraySize = views.Length;
            for (var i = 0; i < views.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = views[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            var installer = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (installer == null) return "TownInstaller not found (MenuScreens/Screen_Town/TownInstaller)";
            var inst = new SerializedObject(installer);
            inst.FindProperty("ripples").objectReferenceValue = pool;
            inst.ApplyModifiedPropertiesWithoutUndo();

            var sound = WireSound();

            if (save)
            {
                EditorSceneManager.MarkSceneDirty(town.scene);
                EditorSceneManager.SaveScene(town.scene);
            }
            return $"prefab {PrefabPath}, pool Town/{PoolName} with {PoolSize} ripples, TownInstaller → Ripples wired; {sound}" +
                   (save ? "; scene saved" : "");
        }

        static Texture2D ImportTexture(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer) return null;
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true; // the ground is seen at a slant: mipmaps stop the thin ink edge shimmering
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static GameObject SavePrefab(int layer, Material ringMat, Material chevronMat)
        {
            Directory.CreateDirectory(PrefabFolder);
            var root = new GameObject("Town_TapRipple");
            try
            {
                root.layer = layer;
                // never part of the walking area (the NavMesh is baked from the town's meshes)
                root.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
                var ring = Quad("Ring", root.transform, layer, ringMat, Quaternion.Euler(90f, 0f, 0f));
                var chevrons = new Renderer[ChevronNames.Length];
                for (var i = 0; i < ChevronNames.Length; i++)
                    chevrons[i] = Quad(ChevronNames[i], root.transform, layer, chevronMat, TapRippleView.ChevronRotation(i));
                var view = root.AddComponent<TapRippleView>();
                var so = new SerializedObject(view);
                so.FindProperty("ring").objectReferenceValue = ring;
                var list = so.FindProperty("chevrons");
                list.arraySize = chevrons.Length;
                for (var i = 0; i < chevrons.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = chevrons[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                view.Apply(0.5f); // saved half-way, so the prefab shows the ring with its chevrons on it in the Prefab view
                return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        static Renderer Quad(string name, Transform parent, int layer, Material material, Quaternion rotation)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>()); // taps go through it to the floor
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localRotation = rotation;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            return renderer;
        }

        static string WireSound()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(TapSound);
            var config = AssetDatabase.LoadAssetAtPath<AudioConfig>(AudioConfigPath);
            if (clip == null || config == null) return "tap sound NOT wired (missing " + (clip == null ? TapSound : AudioConfigPath) + ")";
            var so = new SerializedObject(config);
            var slot = so.FindProperty("townTap");
            if (slot == null) return "tap sound NOT wired (AudioConfig has no townTap)";
            slot.objectReferenceValue = clip;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            return "AudioConfig → Town Tap = drop_002";
        }
    }
}
