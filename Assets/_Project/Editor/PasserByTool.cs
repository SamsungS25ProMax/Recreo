using System.Linq;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds the careless passer-by (D120) in the open Gameplay or Challenge scene: their rig (ModelStage/PasserByRig: the model, a
    /// camera and RT_PasserBy), their picture behind the bins (PlayArea/PasserBy, switched off), the wiring, their
    /// sounds, Level 3's visits and the picture How to Play shows. Safe to run again; it saves the scene.
    public static class PasserByTool
    {
        const string Root = "Assets/_Project/";
        const string Model = Root + "Art/Models/Characters/PasserBy.fbx";
        const string TexturePath = Root + "Art/RenderTextures/RT_PasserBy.renderTexture";
        internal const string Picture = Root + "Art/UI/PasserBy_Throwing.png";
        const int Size = 1024;
        const float VisibleHeight = 1.5f, Middle = 1.04f, Distance = 3.1f, Turn = 28f; // model units, degrees towards the camera

        [MenuItem("Recreo/Tools/Obstacles/Build the passer-by (Gameplay or Challenge, open scene)")]
        static void Menu() => Debug.Log("Passer-by: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var stage = Object.FindAnyObjectByType<ModelStage>(FindObjectsInactive.Include);
            var token = Object.FindAnyObjectByType<SkillTokenView>(FindObjectsInactive.Include);
            var installer = CatTool.SceneInstaller();
            var look = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(Root + "Data/Config/PlayFieldConfig.asset");
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(Root + "Data/Config/VisualEffectsConfig.asset");
            if (stage == null || token == null || installer == null) return "open Gameplay or Challenge first";
            var importer = AssetImporter.GetAtPath(Model) as ModelImporter;
            if (importer == null || look == null || effects == null) return "PasserBy.fbx or a config asset is missing";

            CatTool.ImportClips(importer);
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "PB_Paint"), Paint());
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "PB_Face"), Paint()); // her face, a part of its own
            importer.SaveAndReimport();
            var rig = BuildRig(stage, AssetDatabase.LoadAssetAtPath<GameObject>(Model), look);
            var view = BuildView(stage, rig, (RectTransform)token.transform.parent, look);
            CatTool.Set(installer, ("passerBy", view));

            var audio = AssetDatabase.LoadAssetAtPath<AudioConfig>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:AudioConfig")[0]));
            CatTool.Set(audio, ("passerBy", CatTool.Clip("SFX_PasserBy")), ("itemThrown", CatTool.Clip("SFX_ItemThrown")), ("hitScreen", CatTool.Clip("SFX_HitScreen")));
            var level = new SerializedObject(AssetDatabase.LoadAssetAtPath<LevelData>(
                AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Level_3 t:LevelData")[0])));
            level.FindProperty("passerVisits").intValue = 2;
            level.FindProperty("passerItems").intValue = 1;
            level.ApplyModifiedPropertiesWithoutUndo();

            CatTool.RenderPicture(rig.Model, rig.Camera, rig.Texture, look, effects, Picture);
            rig.gameObject.SetActive(false);
            view.gameObject.SetActive(false);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "built";
        }

        // The FBX names no texture file, so her painted sheet is linked here.
        static Material Paint()
        {
            const string path = Root + "Art/Models/Materials/PasserBy_Paint.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "Art/Models/Characters/PasserBy.png"));
            material.SetFloat("_Smoothness", 0f);
            return material;
        }

        static ModelRig BuildRig(ModelStage stage, GameObject fbx, PlayFieldConfig look)
        {
            var old = stage.transform.Find("PasserByRig");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var layer = LayerMask.NameToLayer(look.LayerName);
            var root = new GameObject("PasserByRig", typeof(ModelRig)) { layer = layer };
            root.transform.SetParent(stage.transform, false);
            root.transform.localPosition = new Vector3(80f, 100f, 0f); // past the cat's
            var pivot = new GameObject("Pivot") { layer = layer }.transform;
            pivot.SetParent(root.transform, false);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, pivot);
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            model.transform.localRotation = Quaternion.Euler(0f, 180f + Turn, 0f) * model.transform.localRotation; // walking right, a little towards the camera
            var clips = model.GetComponent<Animation>();
            clips.playAutomatically = false;
            clips.cullingType = AnimationCullingType.AlwaysAnimate;
            clips.GetClip("Throw").SampleAnimation(model, clips.GetClip("Throw").length * 0.4f); // the saved pose, and How to Play's

            var texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(TexturePath);
            if (texture == null)
            {
                texture = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32);
                AssetDatabase.CreateAsset(texture, TexturePath);
            }
            MenuLookTool.ConfigureTexture(texture, look.AntiAliasing, true);

            var cam = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData)) { layer = layer }.GetComponent<Camera>();
            cam.transform.SetParent(root.transform, false);
            MenuLookTool.ConfigureBinCamera(cam, layer, look, texture);
            cam.orthographic = false; // close to the screen: the hand that throws comes at the player
            cam.fieldOfView = 2f * Mathf.Atan(VisibleHeight * 0.5f / Distance) * Mathf.Rad2Deg;
            cam.transform.position = pivot.position + new Vector3(0f, Middle, -Distance);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 10f;

            var rig = root.GetComponent<ModelRig>();
            CatTool.Set(rig, ("rigCamera", cam), ("pivot", pivot), ("model", model), ("texture", texture));
            return rig;
        }

        static PasserByView BuildView(ModelStage stage, ModelRig rig, RectTransform items, PlayFieldConfig look)
        {
            var layer = (RectTransform)items.parent; // PlayArea
            var old = layer.Find("PasserBy");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject("PasserBy", typeof(RectTransform), typeof(PasserByView)) { layer = layer.gameObject.layer };
            go.transform.SetParent(layer, false);
            go.transform.SetAsFirstSibling(); // behind the bins and the items
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f); // her knees at the screen's bottom edge
            rect.sizeDelta = Vector2.one * look.PasserBySize;
            var below = layer.GetComponentInParent<Canvas>(true).rootCanvas.transform as RectTransform;
            rect.anchoredPosition = new Vector2(0f, below.InverseTransformPoint(layer.TransformPoint(new Vector3(0f, layer.rect.yMin))).y * -1f - below.rect.height * 0.5f);

            var picture = new GameObject("Picture", typeof(RectTransform), typeof(RawImage)) { layer = go.layer }.GetComponent<RawImage>();
            picture.transform.SetParent(go.transform, false);
            picture.rectTransform.anchorMin = Vector2.zero;
            picture.rectTransform.anchorMax = Vector2.one;
            picture.rectTransform.sizeDelta = Vector2.zero;
            picture.raycastTarget = false;
            picture.texture = rig.Texture;
            // no pixel material (the bins have one): its blocks are a share of the picture, so huge on one this big

            var view = go.GetComponent<PasserByView>();
            var hand = rig.Model.GetComponentsInChildren<Transform>(true).First(t => t.name == "HandR");
            CatTool.Set(view, ("picture", picture), ("stage", stage), ("rig", rig), ("itemLayer", items), ("clips", rig.Model.GetComponent<Animation>()), ("hand", hand));
            var so = new SerializedObject(view);
            so.FindProperty("visibleHeight").floatValue = VisibleHeight;
            so.FindProperty("stride").floatValue = 0.759f; // printed by build_passer_by.py
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }
    }
}
