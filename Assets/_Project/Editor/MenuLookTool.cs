using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.MainMenu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Recreo → Tools → Apply menu look to open scene (D59): sets up the menu effects in the open scene, and can be run
    /// again at any time (it only adds what is missing). Use it after rebuilding a menu screen with the final art, or on
    /// a new menu scene. It:
    /// 1. draws the scene's canvases with the main camera (Screen Space – Camera), turns the camera's post-processing
    ///    on and adds a MenuPostView and a global PostVolume with the menus' profile;
    /// 2. adds a Backdrop (vignette and gradient) just after the canvas's "Background" (and after a "Ground" right
    ///    behind it, so the vignette covers the whole scenery);
    /// 3. adds a UiSoftShadow to every button's picture and every "Card", and a UiTextShadow to every "Title".
    /// Recreo → Tools → Add menu shadow to selected prefabs adds the shadow to the root picture of list-row prefabs.
    /// Editor only; it never runs in the game. Everything it adds can be removed by hand.
    public static class MenuLookTool
    {
        const string ShadowedMaterialPath = "Assets/_Project/Art/Materials/M_UiShadowed.mat";
        const string BackdropMaterialPath = "Assets/_Project/Art/Materials/M_Backdrop.mat";
        const string ProfilePath = "Assets/_Project/Art/PostProcessing/MenuPostProfile.asset";
        const string SoftShadowMaterialPath = "Assets/_Project/Art/Materials/M_SoftShadow.mat";
        const string FontMaterialsFolder = "Assets/_Project/Art/Materials/Fonts";
        const string RenderTexturesFolder = "Assets/_Project/Art/RenderTextures";
        const string CategoryCatalogPath = "Assets/_Project/Data/Config/CategoryCatalog.asset";
        const string PlayFieldPath = "Assets/_Project/Data/Config/PlayFieldConfig.asset";
        const string VisualEffectsPath = "Assets/_Project/Data/Config/VisualEffectsConfig.asset";
        const string UiLookPath = "Assets/_Project/Data/Config/UiLookConfig.asset";
        const AdditionalCanvasShaderChannels ShadowChannels = AdditionalCanvasShaderChannels.TexCoord1 |
            AdditionalCanvasShaderChannels.TexCoord2 | AdditionalCanvasShaderChannels.TexCoord3;

        [MenuItem("Recreo/Tools/Apply menu look to open scene")]
        static void ApplyToOpenScene()
        {
            var report = Apply();
            Debug.Log("Menu look: " + report);
        }

        /// Applies the menu look to the active scene and saves it. Returns what it did.
        public static string Apply()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var shadowed = AssetDatabase.LoadAssetAtPath<Material>(ShadowedMaterialPath);
            var backdropMaterial = AssetDatabase.LoadAssetAtPath<Material>(BackdropMaterialPath);
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (shadowed == null || backdropMaterial == null || profile == null)
                return $"missing asset(s): {(shadowed == null ? ShadowedMaterialPath + " " : "")}{(backdropMaterial == null ? BackdropMaterialPath + " " : "")}{(profile == null ? ProfilePath : "")}";

            var done = new List<string>();
            var roots = scene.GetRootGameObjects();

            // 1. Camera, canvases, post-processing.
            var camera = roots.SelectMany(r => r.GetComponentsInChildren<Camera>(true))
                .FirstOrDefault(c => c.CompareTag("MainCamera") && c.targetTexture == null);
            if (camera == null) return "no Main Camera in the scene";

            foreach (var canvas in roots.SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).Where(c => c.isRootCanvas))
            {
                // The soft shadows need three extra texture channels; saved here so Edit Mode doesn't change the scene.
                if ((canvas.additionalShaderChannels & ShadowChannels) != ShadowChannels)
                {
                    Undo.RecordObject(canvas, "Menu look");
                    canvas.additionalShaderChannels |= ShadowChannels;
                    done.Add($"canvas {canvas.name} channels");
                }
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera && canvas.worldCamera == camera) continue;
                Undo.RecordObject(canvas, "Menu look");
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 10f;
                done.Add($"canvas {canvas.name} → camera");
            }

            var data = camera.GetUniversalAdditionalCameraData();
            if (!data.renderPostProcessing)
            {
                Undo.RecordObject(data, "Menu look");
                data.renderPostProcessing = true;
                done.Add("camera post-processing on");
            }

            var volume = roots.SelectMany(r => r.GetComponentsInChildren<Volume>(true)).FirstOrDefault();
            if (volume == null)
            {
                var go = new GameObject("PostVolume");
                Undo.RegisterCreatedObjectUndo(go, "Menu look");
                SceneManagerMove(go, scene);
                volume = Undo.AddComponent<Volume>(go);
                volume.isGlobal = true;
                done.Add("PostVolume");
            }
            if (volume.sharedProfile != profile)
            {
                Undo.RecordObject(volume, "Menu look");
                volume.sharedProfile = profile;
            }

            var post = camera.GetComponent<MenuPostView>();
            if (post == null)
            {
                post = Undo.AddComponent<MenuPostView>(camera.gameObject);
                done.Add("MenuPostView");
            }
            SetReference(post, "volume", volume);

            // 2. Backdrop after each canvas's Background.
            foreach (var canvas in roots.SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).Where(c => c.isRootCanvas))
            {
                var background = canvas.transform.Find("Background");
                if (background == null) continue;
                var existing = canvas.transform.Find("Backdrop");
                if (existing != null)
                {
                    // D60: the material is saved on the RawImage, so Edit Mode shows the backdrop (not a white box).
                    var raw = existing.GetComponent<RawImage>();
                    if (raw != null && raw.material != backdropMaterial)
                    {
                        Undo.RecordObject(raw, "Menu look");
                        raw.material = backdropMaterial;
                        done.Add($"Backdrop material in {canvas.name}");
                    }
                    continue;
                }

                var go = new GameObject("Backdrop", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(BackdropView));
                Undo.RegisterCreatedObjectUndo(go, "Menu look");
                go.layer = background.gameObject.layer;
                go.transform.SetParent(canvas.transform, false);
                // After the Background, and after a Ground strip that follows it (the main menu's), so the vignette
                // darkens all of the scenery evenly.
                var after = background;
                var ground = canvas.transform.Find("Ground");
                if (ground != null && ground.GetSiblingIndex() == background.GetSiblingIndex() + 1) after = ground;
                go.transform.SetSiblingIndex(after.GetSiblingIndex() + 1);
                var rect = (RectTransform)go.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                go.GetComponent<RawImage>().raycastTarget = false;
                go.GetComponent<RawImage>().material = backdropMaterial;
                SetReference(go.GetComponent<BackdropView>(), "backdropMaterial", backdropMaterial);
                done.Add($"Backdrop in {canvas.name}");
            }

            // 3. Shadows.
            var shadows = 0;
            foreach (var button in roots.SelectMany(r => r.GetComponentsInChildren<Button>(true)))
                if (button.targetGraphic is Graphic g && AddShadow(g.gameObject, shadowed)) shadows++;
            foreach (var image in roots.SelectMany(r => r.GetComponentsInChildren<Image>(true)).Where(i => i.name == "Card"))
                if (AddShadow(image.gameObject, shadowed)) shadows++;
            if (shadows > 0) done.Add($"{shadows} UiSoftShadow");
            var materials = 0;
            foreach (var shadow in roots.SelectMany(r => r.GetComponentsInChildren<UiSoftShadow>(true)))
            {
                var graphic = shadow.GetComponent<Graphic>();
                if (graphic == null || graphic.material == shadowed) continue;
                Undo.RecordObject(graphic, "Menu look");
                graphic.material = shadowed;
                materials++;
            }
            if (materials > 0) done.Add($"{materials} shadow materials saved");

            var titles = 0;
            foreach (var text in roots.SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)).Where(t => t.name == "Title"))
            {
                if (text.GetComponent<UiTextShadow>() == null)
                {
                    Undo.AddComponent<UiTextShadow>(text.gameObject);
                    titles++;
                }
                // D60: a saved material preset with the shadow, so the title's shadow shows in Edit Mode too.
                var preset = TitleShadowPreset(text.font);
                if (preset != null && text.fontSharedMaterial != preset)
                {
                    Undo.RecordObject(text, "Menu look");
                    text.fontSharedMaterial = preset;
                    done.Add($"title preset on {text.name}");
                }
            }
            if (titles > 0) done.Add($"{titles} UiTextShadow");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return done.Count == 0 ? "nothing to add (already set up)" : string.Join(", ", done);
        }

        [MenuItem("Recreo/Tools/Apply UI decor to open scene (play screens)")]
        static void ApplyDecorMenu() => Debug.Log("UI decor: " + ApplyDecorOnly());

        /// The UI part of the look only (D61), for the play screens (Gameplay, Challenge): soft shadows and ink on every
        /// button's picture and every "Card", the title-shadow preset and UiTextShadow on every "Title", and the canvases'
        /// extra texture channels. No camera canvas, post-processing or backdrop (those are for the menus). Saves the scene.
        public static string ApplyDecorOnly()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var shadowed = AssetDatabase.LoadAssetAtPath<Material>(ShadowedMaterialPath);
            if (shadowed == null) return "missing " + ShadowedMaterialPath;
            var roots = scene.GetRootGameObjects();
            var done = new List<string>();

            foreach (var canvas in roots.SelectMany(r => r.GetComponentsInChildren<Canvas>(true)).Where(c => c.isRootCanvas))
            {
                if ((canvas.additionalShaderChannels & ShadowChannels) == ShadowChannels) continue;
                Undo.RecordObject(canvas, "UI decor");
                canvas.additionalShaderChannels |= ShadowChannels;
                done.Add($"canvas {canvas.name} channels");
            }

            var shadows = 0;
            foreach (var button in roots.SelectMany(r => r.GetComponentsInChildren<Button>(true)))
                if (button.targetGraphic is Graphic g && AddShadow(g.gameObject, shadowed)) shadows++;
            foreach (var image in roots.SelectMany(r => r.GetComponentsInChildren<Image>(true)).Where(i => i.name == "Card"))
                if (AddShadow(image.gameObject, shadowed)) shadows++;
            if (shadows > 0) done.Add($"{shadows} UiSoftShadow");

            foreach (var shadow in roots.SelectMany(r => r.GetComponentsInChildren<UiSoftShadow>(true)))
            {
                var graphic = shadow.GetComponent<Graphic>();
                if (graphic == null || graphic.material == shadowed) continue;
                Undo.RecordObject(graphic, "UI decor");
                graphic.material = shadowed;
            }

            foreach (var text in roots.SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)).Where(t => t.name == "Title"))
            {
                if (text.GetComponent<UiTextShadow>() == null)
                {
                    Undo.AddComponent<UiTextShadow>(text.gameObject);
                    done.Add($"UiTextShadow on {text.transform.parent?.name}/{text.name}");
                }
                var preset = TitleShadowPreset(text.font);
                if (preset != null && text.fontSharedMaterial != preset)
                {
                    Undo.RecordObject(text, "UI decor");
                    text.fontSharedMaterial = preset;
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return done.Count == 0 ? "nothing to add" : string.Join(", ", done);
        }

        [MenuItem("Recreo/Tools/Add menu shadow to selected prefabs")]
        static void AddToSelectedPrefabs()
        {
            var shadowed = AssetDatabase.LoadAssetAtPath<Material>(ShadowedMaterialPath);
            foreach (var selected in Selection.gameObjects)
            {
                var path = AssetDatabase.GetAssetPath(selected);
                if (string.IsNullOrEmpty(path) || !path.EndsWith(".prefab")) continue;
                Debug.Log($"Menu look: {path}: {(AddShadowToPrefab(path, shadowed) ? "shadow added" : "already has one")}");
            }
        }

        /// Adds a UiSoftShadow to a prefab's root picture. Returns false if it already had one or has no Graphic.
        public static bool AddShadowToPrefab(string path, Material shadowed)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (root.GetComponent<Graphic>() == null || !AddShadow(root, shadowed)) return false;
                PrefabUtility.SaveAsPrefabAsset(root, path);
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static bool AddShadow(GameObject target, Material shadowed)
        {
            var graphic = target.GetComponent<Graphic>();
            if (graphic == null || graphic.color.a <= 0.01f || target.GetComponent<UiSoftShadow>() != null) return false;
            var shadow = Undo.AddComponent<UiSoftShadow>(target);
            SetReference(shadow, "shadowedMaterial", shadowed);
            return true;
        }

        /// The title-shadow material preset for a TextMeshPro font (Art/Materials/Fonts/<font> Title Shadow.mat): a copy of
        /// the font's own material with the underlay on, at UiLookConfig's values. Made once, then reused.
        static Material TitleShadowPreset(TMP_FontAsset font)
        {
            if (font == null || font.material == null) return null;
            var path = $"{FontMaterialsFolder}/{font.name} Title Shadow.mat";
            var preset = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (preset != null) return preset;

            var look = AssetDatabase.LoadAssetAtPath<UiLookConfig>(UiLookPath);
            preset = new Material(font.material) { name = $"{font.name} Title Shadow" };
            preset.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            var colour = look != null ? look.ShadowColor : new Color(0.06f, 0.16f, 0.19f);
            colour.a = look != null ? look.TextShadowStrength : 0.3f;
            preset.SetColor(ShaderUtilities.ID_UnderlayColor, colour);
            var offset = look != null ? look.TextShadowOffset : new Vector2(0.4f, -0.6f);
            preset.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, offset.x);
            preset.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, offset.y);
            preset.SetFloat(ShaderUtilities.ID_UnderlaySoftness, look != null ? look.TextShadowSoftness : 0.45f);
            preset.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0f);
            // D61: the titles' ink outline, matching the UI and the 3D models.
            if (look != null && look.TitleInk)
            {
                preset.EnableKeyword(ShaderUtilities.Keyword_Outline);
                preset.SetFloat(ShaderUtilities.ID_OutlineWidth, look.TitleInkWidth);
                preset.SetColor(ShaderUtilities.ID_OutlineColor, look.InkColor);
            }
            AssetDatabase.CreateAsset(preset, path);
            return preset;
        }

        [MenuItem("Recreo/Tools/Rebuild main menu bin rigs")]
        static void RebuildRigsMenu() => Debug.Log("Menu bin rigs: " + RebuildMenuBinRigs());

        /// Builds (or rebuilds) the main menu's four permanent bin rigs (D60) in the open scene: under the ModelStage, one
        /// per MenuBinView, each with an instance of its category's bin FBX, an orthographic camera and a saved
        /// RenderTexture asset (Art/RenderTextures/RT_MenuBin_<Category>), framed like the play field's bins. Each
        /// MenuBinView's Model and Shadow RawImages get that texture, so the 3D bins show in Edit Mode. Run it again after
        /// changing a bin's FBX (the logos). Saves the scene.
        public static string RebuildMenuBinRigs()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var roots = scene.GetRootGameObjects();
            var stage = roots.SelectMany(r => r.GetComponentsInChildren<ModelStage>(true)).FirstOrDefault();
            var bins = roots.SelectMany(r => r.GetComponentsInChildren<MenuBinView>(true)).ToList();
            var catalog = AssetDatabase.LoadAssetAtPath<CategoryCatalog>(CategoryCatalogPath);
            var playField = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(PlayFieldPath);
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(VisualEffectsPath);
            var look = AssetDatabase.LoadAssetAtPath<UiLookConfig>(UiLookPath);
            var shadowMaterial = AssetDatabase.LoadAssetAtPath<Material>(SoftShadowMaterialPath);
            if (stage == null) return "no ModelStage in the open scene";
            if (bins.Count == 0) return "no MenuBinView in the open scene";
            if (catalog == null || playField == null || effects == null || look == null || shadowMaterial == null)
                return "a config asset or M_SoftShadow is missing";

            var layer = LayerMask.NameToLayer(playField.LayerName);
            if (layer < 0) return $"no '{playField.LayerName}' layer";

            var rigsRoot = stage.transform.Find("MenuBinRigs");
            if (rigsRoot == null)
            {
                rigsRoot = new GameObject("MenuBinRigs").transform;
                Undo.RegisterCreatedObjectUndo(rigsRoot.gameObject, "Menu bin rigs");
                rigsRoot.SetParent(stage.transform, false);
                rigsRoot.localPosition = new Vector3(0f, 100f, 0f); // away from the slots the stage makes in Play
                rigsRoot.gameObject.layer = layer;
            }

            var normal = playField.BinTextureSize;
            var size = new Vector2Int(Mathf.RoundToInt(normal.x * effects.PictureScale), Mathf.RoundToInt(normal.y * effects.PictureScale));
            var done = new List<string>();
            for (var i = 0; i < bins.Count; i++)
            {
                var view = bins[i];
                var entry = catalog.Entries.FirstOrDefault(e => e.Category == view.Category);
                if (entry == null || entry.BinModel == null) { done.Add($"{view.name}: no model for {view.Category}"); continue; }

                var old = rigsRoot.Find($"BinRig_{view.Category}");
                if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

                var rigObject = new GameObject($"BinRig_{view.Category}", typeof(ModelRig));
                Undo.RegisterCreatedObjectUndo(rigObject, "Menu bin rigs");
                rigObject.layer = layer;
                rigObject.transform.SetParent(rigsRoot, false);
                rigObject.transform.localPosition = new Vector3(10f * i, 0f, 0f);
                var pivot = new GameObject("Pivot").transform;
                pivot.gameObject.layer = layer;
                pivot.SetParent(rigObject.transform, false);
                pivot.localRotation = Quaternion.Euler(0f, playField.BinYaw, 0f);

                var model = (GameObject)PrefabUtility.InstantiatePrefab(entry.BinModel, pivot);
                foreach (var t in model.GetComponentsInChildren<Transform>(true))
                {
                    t.gameObject.layer = layer;
                    if (t.name.EndsWith("_Title_Mesh") || t.name.EndsWith("_Title")) t.gameObject.SetActive(false);
                }
                var bounds = ModelStage.Bounds(model);
                model.transform.position += pivot.position - bounds.center;

                var texture = RigTexture(view.Category, size, playField.AntiAliasing, effects.PictureScale > 1.01f);
                var cameraObject = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData));
                cameraObject.layer = layer;
                cameraObject.transform.SetParent(rigObject.transform, false);
                var cam = cameraObject.GetComponent<Camera>();
                cam.orthographic = true;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
                cam.cullingMask = 1 << layer;
                cam.targetTexture = texture;
                cam.allowHDR = false;
                cam.allowMSAA = true;
                cam.useOcclusionCulling = false;
                var data = cameraObject.GetComponent<UniversalAdditionalCameraData>();
                data.SetRenderer(playField.RendererIndex);
                data.renderPostProcessing = false;
                data.renderShadows = false;
                data.antialiasing = AntialiasingMode.None;

                var hinge = model.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "LidHinge" || t.name.EndsWith("_LidHinge"));
                ModelStage.FrameBin(cam, model, hinge, playField, (float)size.x / size.y);

                var rig = rigObject.GetComponent<ModelRig>();
                var rigSo = new SerializedObject(rig);
                rigSo.FindProperty("rigCamera").objectReferenceValue = cam;
                rigSo.FindProperty("pivot").objectReferenceValue = pivot;
                rigSo.FindProperty("model").objectReferenceValue = model;
                rigSo.FindProperty("texture").objectReferenceValue = texture;
                rigSo.ApplyModifiedPropertiesWithoutUndo();

                // The bin on the menu shows the texture (and its shadow) in Edit Mode, instead of the still picture.
                var viewSo = new SerializedObject(view);
                viewSo.FindProperty("rig").objectReferenceValue = rig;
                viewSo.ApplyModifiedProperties();
                var modelImage = viewSo.FindProperty("model").objectReferenceValue as RawImage;
                var shadowView = viewSo.FindProperty("shadow").objectReferenceValue as ModelShadowView;
                if (modelImage != null)
                {
                    Undo.RecordObject(modelImage, "Menu bin rigs");
                    Undo.RecordObject(modelImage.rectTransform, "Menu bin rigs");
                    modelImage.texture = texture;
                    modelImage.rectTransform.sizeDelta = playField.BinSize * look.MenuBinScale;
                    modelImage.gameObject.SetActive(true);
                    if (shadowView != null)
                    {
                        var shadowImage = shadowView.GetComponent<RawImage>();
                        Undo.RecordObject(shadowImage, "Menu bin rigs");
                        Undo.RecordObject(shadowImage.rectTransform, "Menu bin rigs");
                        shadowImage.texture = texture;
                        shadowImage.material = shadowMaterial;
                        shadowImage.enabled = true;
                        var from = modelImage.rectTransform;
                        var to = shadowImage.rectTransform;
                        to.anchorMin = from.anchorMin;
                        to.anchorMax = from.anchorMax;
                        to.pivot = from.pivot;
                        to.sizeDelta = from.sizeDelta;
                        to.anchoredPosition = from.anchoredPosition + effects.BinShadowOffset;
                    }
                }
                var picture = view.GetComponent<Image>();
                Undo.RecordObject(picture, "Menu bin rigs");
                picture.enabled = false;
                done.Add($"{view.name} → {view.Category}");
            }

            // The scene's own lighting matches what the stage sets in Play, so Edit Mode looks the same.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = playField.Ambient;

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return string.Join(", ", done);
        }

        // The saved render texture for one menu bin; made once, resized if the settings changed.
        static RenderTexture RigTexture(WasteCategory category, Vector2Int size, int antiAliasing, bool mipmaps)
        {
            var path = $"{RenderTexturesFolder}/RT_MenuBin_{category}.renderTexture";
            var texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            var samples = Mathf.Clamp(Mathf.ClosestPowerOfTwo(antiAliasing), 1, 8);
            if (texture != null && texture.width == size.x && texture.height == size.y && texture.antiAliasing == samples &&
                texture.useMipMap == mipmaps)
                return texture;

            if (texture == null)
            {
                texture = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32) { name = $"RT_MenuBin_{category}" };
                ConfigureTexture(texture, samples, mipmaps);
                AssetDatabase.CreateAsset(texture, path);
            }
            else
            {
                texture.Release();
                texture.width = size.x;
                texture.height = size.y;
                ConfigureTexture(texture, samples, mipmaps);
                EditorUtility.SetDirty(texture);
            }
            return texture;
        }

        static void ConfigureTexture(RenderTexture texture, int samples, bool mipmaps)
        {
            texture.antiAliasing = samples;
            texture.useMipMap = mipmaps;
            texture.autoGenerateMips = mipmaps;
            texture.filterMode = mipmaps ? FilterMode.Trilinear : FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
        }

        static void SetReference(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null || property.objectReferenceValue == value) return;
            property.objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }

        static void SceneManagerMove(GameObject go, UnityEngine.SceneManagement.Scene scene)
        {
            if (go.scene != scene) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, scene);
        }
    }
}
