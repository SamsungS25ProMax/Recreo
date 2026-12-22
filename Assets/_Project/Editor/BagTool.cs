using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds the tied rubbish bag (D117) in the open Gameplay or Challenge scene: its two pictures, drawn from the 3D models in the
    /// game's toon style, its button on the play field (ItemLayer/TiedBag, switched off), the wiring, its sounds and
    /// Level 1's bag. Safe to run again (after a new export or a change of the toon style); it saves the scene.
    public static class BagTool
    {
        const string Root = "Assets/_Project/";
        internal const string Tied = Root + "Art/UI/Bag_Tied.png";
        const string Open = Root + "Art/UI/Bag_Open.png";
        const int Size = 512; // CatTool.RenderPicture's size

        [MenuItem("Recreo/Tools/Obstacles/Build the tied bag (Gameplay or Challenge, open scene)")]
        static void Menu() => Debug.Log("Tied bag: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var token = Object.FindAnyObjectByType<SkillTokenView>(FindObjectsInactive.Include);
            var installer = CatTool.SceneInstaller();
            var look = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(Root + "Data/Config/PlayFieldConfig.asset");
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(Root + "Data/Config/VisualEffectsConfig.asset");
            if (token == null || installer == null || look == null || effects == null) return "open Gameplay or Challenge first";

            Render("Bag_Tied", Tied, look, effects);
            Render("Bag_Open", Open, look, effects);
            CatTool.Set(installer, ("bag", BuildView((RectTransform)token.transform.parent, look)));

            var audio = AssetDatabase.LoadAssetAtPath<AudioConfig>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:AudioConfig")[0]));
            CatTool.Set(audio, ("bagLanded", CatTool.Clip("SFX_BagLanded")), ("bagTapped", CatTool.Clip("SFX_BagTapped")),
                ("bagOpened", CatTool.Clip("SFX_BagOpened")));
            var level = new SerializedObject(AssetDatabase.LoadAssetAtPath<LevelData>(
                AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Level_1 t:LevelData")[0])));
            level.FindProperty("bagItems").intValue = 3;
            level.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "built";
        }

        // The FBX names no texture file, so the painted folds are linked here.
        static Material Plastic()
        {
            const string path = Root + "Art/Models/Materials/Bag_Plastic.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "Art/Models/Obstacles/Bag_Plastic.png"));
            material.SetFloat("_Smoothness", 0.75f);
            return material;
        }

        // Both bags with the same camera, standing on the picture's bottom edge, so they swap without a jump.
        static void Render(string name, string path, PlayFieldConfig look, VisualEffectsConfig effects)
        {
            var layer = LayerMask.NameToLayer(look.LayerName);
            var root = new GameObject("BagRender");
            root.transform.position = new Vector3(5000f, 500f, 0f);
            var model = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<Object>($"{Root}Art/Models/Obstacles/{name}.fbx"), root.transform);
            model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * model.transform.localRotation; // its bow to the camera
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            var plastic = Plastic();
            foreach (var r in model.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = System.Array.ConvertAll(r.sharedMaterials, m => m.name == "Bag_Plastic" ? plastic : m);
            var texture = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32);
            MenuLookTool.ConfigureTexture(texture, look.AntiAliasing, true);
            var camera = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData)).GetComponent<Camera>();
            camera.transform.SetParent(root.transform, false);
            MenuLookTool.ConfigureBinCamera(camera, layer, look, texture);
            camera.transform.localPosition = new Vector3(0f, 2.05f, -4.4f);
            camera.transform.LookAt(root.transform.position + Vector3.up * 0.6f);
            camera.orthographicSize = 0.79f;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 12f;
            CatTool.RenderPicture(model, camera, texture, look, effects, path);
            camera.targetTexture = null;
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(texture);
        }

        static BagView BuildView(RectTransform layer, PlayFieldConfig look)
        {
            var old = layer.Find("TiedBag");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject("TiedBag", typeof(RectTransform), typeof(Image), typeof(Button), typeof(CanvasGroup), typeof(BagView)) { layer = layer.gameObject.layer };
            go.transform.SetParent(layer, false);
            ((RectTransform)go.transform).sizeDelta = Vector2.one * look.BagSize;
            go.GetComponent<Image>().color = Color.clear; // the tap area: its whole square
            var button = go.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            var picture = new GameObject("Picture", typeof(RectTransform), typeof(Image)) { layer = go.layer }.GetComponent<Image>();
            picture.transform.SetParent(go.transform, false);
            picture.rectTransform.anchorMin = Vector2.zero;
            picture.rectTransform.anchorMax = Vector2.one;
            picture.rectTransform.pivot = new Vector2(0.5f, 0f);
            picture.rectTransform.offsetMin = picture.rectTransform.offsetMax = Vector2.zero;
            picture.raycastTarget = false;
            picture.preserveAspect = true;
            var tied = AssetDatabase.LoadAssetAtPath<Sprite>(Tied);
            picture.sprite = tied;

            var view = go.GetComponent<BagView>();
            CatTool.Set(view, ("button", button), ("picture", picture), ("group", go.GetComponent<CanvasGroup>()), ("tied", tied),
                ("open", AssetDatabase.LoadAssetAtPath<Sprite>(Open)));
            go.SetActive(false);
            return view;
        }
    }
}
