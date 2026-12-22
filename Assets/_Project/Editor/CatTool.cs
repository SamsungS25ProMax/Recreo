using System.Collections.Generic;
using System.IO;
using System.Linq;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds the stray cat (D116) in the open Gameplay or Challenge scene: his rig (ModelStage/CatRig: the model, a camera and
    /// RT_StrayCat), his button on the play field (ItemLayer/StrayCat, switched off), the wiring, his sounds, Level 2's
    /// visits and the picture How to Play shows. Safe to run again (after a new export of the model too); it saves the scene.
    public static class CatTool
    {
        const string Root = "Assets/_Project/";
        const string Model = Root + "Art/Models/Characters/StrayCat.fbx";
        const string TexturePath = Root + "Art/RenderTextures/RT_StrayCat.renderTexture";
        internal const string Picture = Root + "Art/UI/Cat_Running.png";
        const int Size = 512;

        [MenuItem("Recreo/Tools/Obstacles/Build the stray cat (Gameplay or Challenge, open scene)")]
        static void Menu() => Debug.Log("Stray cat: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var stage = Object.FindAnyObjectByType<ModelStage>(FindObjectsInactive.Include);
            var token = Object.FindAnyObjectByType<SkillTokenView>(FindObjectsInactive.Include);
            var installer = SceneInstaller();
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(Model);
            var look = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(Root + "Data/Config/PlayFieldConfig.asset");
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(Root + "Data/Config/VisualEffectsConfig.asset");
            if (stage == null || token == null || installer == null) return "open Gameplay or Challenge first";
            if (fbx == null || look == null || effects == null) return "StrayCat.fbx or a config asset is missing";

            var importer = (ModelImporter)AssetImporter.GetAtPath(Model);
            ImportClips(importer);
            Whiskers(importer); // saves the import settings too
            fbx = AssetDatabase.LoadAssetAtPath<GameObject>(Model);
            var rig = BuildRig(stage, fbx, look);
            var view = BuildView(stage, rig, (RectTransform)token.transform.parent, look);
            Set(installer, ("cat", view));

            var audio = AssetDatabase.LoadAssetAtPath<AudioConfig>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("t:AudioConfig")[0]));
            Set(audio, ("catAppear", Clip("SFX_CatAppear")), ("catStopped", Clip("SFX_CatStopped")));
            var level = new SerializedObject(AssetDatabase.LoadAssetAtPath<LevelData>(
                AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("Level_2 t:LevelData")[0])));
            level.FindProperty("catVisits").intValue = 3;
            level.ApplyModifiedPropertiesWithoutUndo();

            RenderPicture(rig.Model, rig.Camera, rig.Texture, look, effects, Picture);
            rig.gameObject.SetActive(false);
            view.gameObject.SetActive(false);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "built";
        }

        internal static MonoBehaviour SceneInstaller()
        {
            var gameplay = Object.FindAnyObjectByType<GameplayInstaller>(FindObjectsInactive.Include);
            return gameplay != null ? gameplay : Object.FindAnyObjectByType<Recreo.Challenge.ChallengeInstaller>(FindObjectsInactive.Include);
        }

        // Plain looping clips a view can set to any moment.
        internal static void ImportClips(ModelImporter importer)
        {
            importer.animationType = ModelImporterAnimationType.Legacy;
            importer.importAnimation = true;
            importer.animationCompression = ModelImporterAnimationCompression.Off;
            var clips = importer.defaultClipAnimations;
            foreach (var clip in clips)
            {
                clip.name = clip.takeName.Split('|').Last(); // "Cat_Rig|Trot"
                clip.wrapMode = WrapMode.Loop;
                clip.loopTime = true;
            }
            importer.clipAnimations = clips;
        }

        internal static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}Audio/SFX/ElevenLabs/{name}.mp3");

        static ModelRig BuildRig(ModelStage stage, GameObject fbx, PlayFieldConfig look)
        {
            var old = stage.transform.Find("CatRig");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var layer = LayerMask.NameToLayer(look.LayerName);
            var root = new GameObject("CatRig", typeof(ModelRig)) { layer = layer };
            root.transform.SetParent(stage.transform, false);
            root.transform.localPosition = new Vector3(60f, 100f, 0f); // past the four bin rigs
            var pivot = new GameObject("Pivot") { layer = layer }.transform;
            pivot.SetParent(root.transform, false);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, pivot);
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            var gaits = model.GetComponent<Animation>();
            gaits.playAutomatically = false;
            gaits.cullingType = AnimationCullingType.AlwaysAnimate;
            // his near side towards the camera, which stands at -Z
            if (Part(model, "FrontUpN").position.z > Part(model, "FrontUpF").position.z)
                model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * model.transform.localRotation;
            var bounds = StrideBounds(model, gaits);
            model.transform.position += pivot.position - bounds.center;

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
            cam.transform.position = pivot.position + new Vector3(0f, 0.6f, -4f);
            cam.transform.LookAt(pivot.position);
            cam.orthographicSize = Mathf.Max(bounds.extents.x, bounds.extents.y) * 1.05f; // room for the outline
            cam.nearClipPlane = 0.01f;
            cam.farClipPlane = 10f;

            var rig = root.GetComponent<ModelRig>();
            Set(rig, ("rigCamera", cam), ("pivot", pivot), ("model", model), ("texture", texture));
            return rig;
        }

        static CatView BuildView(ModelStage stage, ModelRig rig, RectTransform layer, PlayFieldConfig look)
        {
            var old = layer.Find("StrayCat");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = new GameObject("StrayCat", typeof(RectTransform), typeof(Image), typeof(Button), typeof(CatView)) { layer = layer.gameObject.layer };
            go.transform.SetParent(layer, false);
            ((RectTransform)go.transform).sizeDelta = Vector2.one * look.CatSize;
            go.GetComponent<Image>().color = Color.clear; // the tap area: his whole square
            var button = go.GetComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            var picture = new GameObject("Picture", typeof(RectTransform), typeof(RawImage)) { layer = go.layer }.GetComponent<RawImage>();
            picture.transform.SetParent(go.transform, false);
            picture.rectTransform.anchorMin = Vector2.zero;
            picture.rectTransform.anchorMax = Vector2.one;
            picture.rectTransform.sizeDelta = Vector2.zero;
            picture.raycastTarget = false;
            picture.texture = rig.Texture;
            var bin = Object.FindAnyObjectByType<BinView>(FindObjectsInactive.Include);
            picture.material = ((RawImage)new SerializedObject(bin).FindProperty("model").objectReferenceValue).material;

            var view = go.GetComponent<CatView>();
            Set(view, ("button", button), ("picture", picture), ("stage", stage), ("rig", rig));
            Set(view, ("gaits", rig.Model.GetComponent<Animation>()));
            return view;
        }

        // A model's picture in the game's toon style, saved as a Sprite (the cat for How to Play, the bag for the field).
        internal static void RenderPicture(GameObject model, Camera camera, RenderTexture texture, PlayFieldConfig look,
            VisualEffectsConfig effects, string path)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            var own = renderers.Select(r => r.sharedMaterials).ToArray();
            var copies = new List<Material>();
            var scaleId = Shader.PropertyToID(ModelStage.PictureScaleProperty);
            var scale = Shader.GetGlobalFloat(scaleId);
            ModelStage.SetToonGlobals(effects);
            Shader.SetGlobalFloat(scaleId, (float)Size / look.BinTextureSize.x);
            foreach (var r in renderers)
            {
                var styled = r.sharedMaterials.Select(m => ModelStage.StyledCopy(effects, m)).ToArray();
                copies.AddRange(styled);
                r.sharedMaterials = styled;
            }
            camera.Render();
            var plain = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(texture, plain);
            var before = RenderTexture.active;
            RenderTexture.active = plain;
            var image = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            image.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            RenderTexture.active = before;
            RenderTexture.ReleaseTemporary(plain);
            MenuLookTool.Unpremultiply(image);
            File.WriteAllBytes(path, image.EncodeToPNG());
            Object.DestroyImmediate(image);

            for (var i = 0; i < renderers.Length; i++) renderers[i].sharedMaterials = own[i];
            foreach (var copy in copies) Object.DestroyImmediate(copy);
            Shader.SetGlobalFloat(scaleId, scale);

            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType == TextureImporterType.Sprite) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
        }

        // Hair-thin parts turn into black bars under the toon ink, so they get a see-through material, which
        // ModelStage.StyledCopy draws without an outline.
        static void Whiskers(ModelImporter importer)
        {
            const string path = Root + "Art/Models/Materials/Cat_Whisker.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", new Color32(0x2B, 0x21, 0x1D, 255));
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = 3000;
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "Cat_Whisker"), material);
            importer.SaveAndReimport();
        }

        // From his vertices: a skinned model's own bounds leave a lot of air.
        static Bounds TightBounds(GameObject model)
        {
            var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
            var mesh = new Mesh();
            skin.BakeMesh(mesh, true);
            var points = mesh.vertices.Select(v => skin.transform.TransformPoint(v)).ToArray();
            Object.DestroyImmediate(mesh);
            var bounds = new Bounds(points[0], Vector3.zero);
            foreach (var point in points) bounds.Encapsulate(point);
            return bounds;
        }

        // Every moment of both gaits, so no paw or tail tip leaves the picture. Leaves him in mid-gallop, stretched out.
        static Bounds StrideBounds(GameObject model, Animation gaits)
        {
            var bounds = TightBounds(model);
            foreach (AnimationState gait in gaits)
                for (var i = 0; i < 12; i++)
                {
                    gait.clip.SampleAnimation(model, gait.length * i / 12f);
                    bounds.Encapsulate(TightBounds(model));
                }
            gaits.GetClip("Gallop").SampleAnimation(model, gaits.GetClip("Gallop").length * 0.42f);
            return bounds;
        }

        static Transform Part(GameObject model, string name) =>
            model.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        internal static void Set(Object target, params (string field, Object value)[] fields)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in fields)
            {
                var property = so.FindProperty(field);
                if (property == null) throw new System.ArgumentException($"{target.GetType().Name} has no field {field}");
                property.objectReferenceValue = value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
