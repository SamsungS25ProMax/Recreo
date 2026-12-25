using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.MainMenu;
using TMPro;
using Unity.Cinemachine;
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
                if (canvas.name == BackgroundCanvasName) continue; // D69: the town's own canvas; the Backdrop stays on the UI canvas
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

                var texture = RigTexture("RT_MenuBin", view.Category, size, playField.AntiAliasing, effects.PictureScale > 1.01f);
                var rig = BuildBinRig(rigsRoot, view.Category, i, entry.BinModel, texture, layer, playField, size);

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

        [MenuItem("Recreo/Tools/Rebuild play field bin rigs (open scene)")]
        static void RebuildPlayRigsMenu() => Debug.Log("Play field bin rigs: " + RebuildPlayBinRigs());

        /// Builds (or rebuilds) the play field's four permanent bin rigs (editor-first, 8 Nov 2026) in the open scene
        /// (Gameplay or Challenge): under ModelStage/BinRigs, one per BinView, each drawing into a saved RenderTexture
        /// (Art/RenderTextures/RT_PlayBin_<Category>, shared by both scenes, which are never open together in the game).
        /// Each BinView gets its rig, its Body/Model and Body/Shadow RawImages show that texture, and its Body image (the
        /// drop target) is made see-through, so the 3D bins show in Edit Mode as in Play. Run it again after changing a
        /// bin's FBX, Bin Texture Width/Height or Picture Scale. Saves the scene.
        public static string RebuildPlayBinRigs()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var roots = scene.GetRootGameObjects();
            var stage = roots.SelectMany(r => r.GetComponentsInChildren<ModelStage>(true)).FirstOrDefault();
            var bins = roots.SelectMany(r => r.GetComponentsInChildren<BinView>(true)).OrderBy(b => b.Category).ToList();
            var catalog = AssetDatabase.LoadAssetAtPath<CategoryCatalog>(CategoryCatalogPath);
            var playField = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(PlayFieldPath);
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(VisualEffectsPath);
            var shadowMaterial = AssetDatabase.LoadAssetAtPath<Material>(SoftShadowMaterialPath);
            if (stage == null) return "no ModelStage in the open scene";
            if (bins.Count == 0) return "no BinView in the open scene";
            if (catalog == null || playField == null || effects == null || shadowMaterial == null)
                return "a config asset or M_SoftShadow is missing";

            var layer = LayerMask.NameToLayer(playField.LayerName);
            if (layer < 0) return $"no '{playField.LayerName}' layer";

            var rigsRoot = stage.transform.Find("BinRigs");
            if (rigsRoot == null)
            {
                rigsRoot = new GameObject("BinRigs").transform;
                Undo.RegisterCreatedObjectUndo(rigsRoot.gameObject, "Play field bin rigs");
                rigsRoot.SetParent(stage.transform, false);
                rigsRoot.localPosition = new Vector3(0f, 100f, 0f); // away from the item slots the stage makes in Play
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

                var texture = RigTexture("RT_PlayBin", view.Category, size, playField.AntiAliasing, effects.PictureScale > 1.01f);
                // D88: the model's own label stays on (it carries the bin's name and picture; Edit Mode shows the
                // Marker Sticker picture, the FBX's own; BinView swaps it in Play when the Configuration window picks Stencil Spray).
                var rig = BuildBinRig(rigsRoot, view.Category, i, entry.BinModel, texture, layer, playField, size);

                // The bin (a UI_Bin prefab instance) keeps these as scene overrides: its rig, the texture on Model and
                // Shadow, and a see-through Body (it stays the drop target; BinView.Setup sets the same in Play).
                var viewSo = new SerializedObject(view);
                viewSo.FindProperty("rig").objectReferenceValue = rig;
                viewSo.ApplyModifiedProperties();
                var modelImage = viewSo.FindProperty("model").objectReferenceValue as RawImage;
                var shadowView = viewSo.FindProperty("shadow").objectReferenceValue as ModelShadowView;
                var body = viewSo.FindProperty("body").objectReferenceValue as Image;
                if (modelImage != null)
                {
                    Undo.RecordObject(modelImage, "Play field bin rigs");
                    Undo.RecordObject(modelImage.rectTransform, "Play field bin rigs");
                    Undo.RecordObject(modelImage.gameObject, "Play field bin rigs");
                    modelImage.texture = texture;
                    modelImage.rectTransform.sizeDelta = playField.BinSize;
                    modelImage.gameObject.SetActive(true);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(modelImage);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(modelImage.rectTransform);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(modelImage.gameObject);
                    if (shadowView != null)
                    {
                        var shadowImage = shadowView.GetComponent<RawImage>();
                        Undo.RecordObject(shadowImage, "Play field bin rigs");
                        Undo.RecordObject(shadowImage.rectTransform, "Play field bin rigs");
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
                        PrefabUtility.RecordPrefabInstancePropertyModifications(shadowImage);
                        PrefabUtility.RecordPrefabInstancePropertyModifications(to);
                    }
                }
                if (body != null)
                {
                    Undo.RecordObject(body, "Play field bin rigs");
                    body.color = new Color(1f, 1f, 1f, 0f);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(body);
                }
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

        // ---------------------------------------------------------------------------------------------------------------
        // Dioramas (D66, 8 Nov 2026)

        const string DioramaModelsFolder = "Assets/_Project/Art/Models/Dioramas";
        const string DioramaMaterialsFolder = "Assets/_Project/Art/Materials/Dioramas";
        const string DioramaConfigPath = "Assets/_Project/Data/Config/DioramaConfig.asset";
        const string DioramaViewMaterialPath = "Assets/_Project/Art/Materials/M_DioramaView.mat";
        // D69: the menu screens' flat Background and town picture sit on their own canvas, drawn behind the UI canvas.
        // The camera moves fade the UI canvas with a CanvasGroup on its root, and Unity stops drawing a whole canvas
        // whose root CanvasGroup is at alpha 0 (Ignore Parent Groups on a child does not stop that): with the picture
        // inside the UI canvas the screen went blank (its clear colour, light blue) during every move (the
        // developer's test, 14 Nov 2026).
        const string BackgroundCanvasName = "BackgroundCanvas";
        const string DioramaRendererPath = "Assets/Settings/RendererDiorama.asset";
        const string Renderer3DPath = "Assets/Settings/Renderer3D.asset";
        const string UrpAssetPath = "Assets/Settings/UniversalRP.asset";
        const string DioramaLayer = "Diorama3D";

        // Which dioramas each scene has, and what shows them.
        static readonly Dictionary<string, string[]> SceneDioramas = new()
        {
            { "MainMenu", new[] { "Menu" } },
            // D81 (1 Dec 2026): "Practice" is the tutorial's practice room (not a level: SceneryView's practiceDiorama)
            { "Gameplay", new[] { "Campus", "Kitchen", "GotongRoyong", "Practice" } },
        };

        // D70: the menu scene holds the five menu screens (MenuScreen) over one town. The Blender camera that marks each
        // screen's spot: the main menu's is DioramaCamera, the others' DioramaCamera_<screen>.
        const string MenuSceneName = "MainMenu";
        static readonly MenuScreen[] OtherMenuScreens =
            { MenuScreen.RecyclingGuide, MenuScreen.Achievements, MenuScreen.Leaderboard, MenuScreen.Settings };
        static bool ScreenOfCamera(string cameraName, out MenuScreen screen)
        {
            screen = MenuScreen.MainMenu;
            if (cameraName == "DioramaCamera") return true;
            return cameraName.StartsWith("DioramaCamera_") && System.Enum.TryParse(cameraName.Substring(14), out screen);
        }

        [MenuItem("Recreo/Tools/Rebuild diorama rigs (open scene)")]
        static void RebuildDioramaRigsMenu() => Debug.Log("Diorama rigs: " + RebuildDioramaRigs());

        /// Builds (or rebuilds) the open scene's diorama rigs (D66): for each diorama FBX that exists in
        /// Art/Models/Dioramas, a `Dioramas/Diorama_<Name>` object with a DioramaRig and DioramaMotion, the FBX instance
        /// (Diorama3D layer, its materials remapped to the saved ones in Art/Materials/Dioramas/<Name>/), a camera
        /// copied from the FBX's DioramaCamera (the diorama renderer, post-processing, saved off), a Sun and a Volume
        /// (Art/PostProcessing/DioramaPost_<Name>), and its saved RenderTexture (RT_Diorama_<Name>). The main menu's
        /// picture is a `Diorama` RawImage just above `Background`; the Ground strip shows only with dioramas off.
        /// Run it again after a new export from Blender. Saves the scene.
        public static string RebuildDioramaRigs()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (!SceneDioramas.TryGetValue(scene.name, out var names)) return $"{scene.name} has no dioramas";
            var config = AssetDatabase.LoadAssetAtPath<DioramaConfig>(DioramaConfigPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<DioramaConfig>();
                AssetDatabase.CreateAsset(config, DioramaConfigPath);
            }
            var viewMaterial = EnsureDioramaViewMaterial();
            var layer = EnsureLayer(DioramaLayer);
            if (layer < 0) return "no free layer for Diorama3D";
            var rendererIndex = EnsureDioramaRenderer();
            if (rendererIndex < 0) return "could not set up the diorama renderer";

            var roots = scene.GetRootGameObjects();
            var dioramasRoot = roots.FirstOrDefault(r => r.name == "Dioramas");
            if (dioramasRoot == null)
            {
                dioramasRoot = new GameObject("Dioramas");
                Undo.RegisterCreatedObjectUndo(dioramasRoot, "Diorama rigs");
                dioramasRoot.transform.position = new Vector3(0f, -1000f, 0f); // far from the UI and the model stage
            }

            var done = new List<string>();
            var rigs = new List<DioramaRig>();
            for (var i = 0; i < names.Length; i++)
            {
                var name = names[i];
                var fbxPath = $"{DioramaModelsFolder}/Diorama_{name}.fbx";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath) == null) { done.Add($"{name}: not exported yet"); rigs.Add(null); continue; }
                var materials = EnsureDioramaMaterials(name);
                RemapDioramaMaterials(fbxPath, materials);
                var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);

                var old = dioramasRoot.transform.Find($"Diorama_{name}");
                if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
                var rigObject = new GameObject($"Diorama_{name}", typeof(DioramaRig), typeof(DioramaMotion));
                Undo.RegisterCreatedObjectUndo(rigObject, "Diorama rigs");
                rigObject.transform.SetParent(dioramasRoot.transform, false);
                rigObject.transform.localPosition = new Vector3(400f * i, 0f, 0f);
                rigObject.layer = layer;

                var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, rigObject.transform);
                foreach (var t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
                // DIO_NoShadow (a room's walls and ceiling): seen and lit, but casting no shadow, so a ceiling doesn't
                // shade the whole room.
                foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                    if (r.sharedMaterial != null && (r.sharedMaterial.name == "DIO_NoShadow" || r.sharedMaterial.name == "DIO_Photo" || r.sharedMaterial.name == "DIO_MenuBoard"))
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                // The FBX can hold more than one camera: since v1.8 (14 Nov 2026) the menu town also carries the four
                // screen shots (DioramaCamera_RecyclingGuide, _Achievements, _Leaderboard, _Settings). The main framing is
                // the one named DioramaCamera; every camera that comes with the FBX is switched off (they only mark places).
                var fbxCameras = model.GetComponentsInChildren<Camera>(true);
                var fbxCamera = fbxCameras.FirstOrDefault(c => c.name == "DioramaCamera");
                if (fbxCamera == null) fbxCamera = fbxCameras.FirstOrDefault();
                if (fbxCamera == null) { done.Add($"{name}: the FBX has no DioramaCamera"); rigs.Add(null); continue; }
                foreach (var c in fbxCameras) c.enabled = false; // the main framing is copied below
                // The menu scene (D69, D70) starts on the main menu: DioramaCamera, the same as the levels.
                var menuScene = scene.name == MenuSceneName;
                var homeCamera = fbxCamera;
                // D71 B2 (21 Nov 2026): the menu's town is drawn straight to the screen every frame, the UI stacked on
                // top; the levels keep their picture until B3.
                var drawsToScreen = menuScene;

                var texture = drawsToScreen ? null : DioramaTexture(name);
                var cameraObject = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData));
                cameraObject.layer = layer;
                cameraObject.transform.SetParent(rigObject.transform, false);
                cameraObject.transform.SetPositionAndRotation(homeCamera.transform.position, homeCamera.transform.rotation);
                var cam = cameraObject.GetComponent<Camera>();
                // Blender's camera arrives as a physical camera (lens and sensor, fitted to the width); the picture is
                // 16:9, so the vertical angle comes from the lens and the sensor's width. On screen the same angle is
                // kept, so a wider screen (19.5:9) shows a little more of the town at the sides.
                var aspect = texture != null ? (float)texture.width / texture.height : 16f / 9f;
                cam.fieldOfView = fbxCamera.usePhysicalProperties && fbxCamera.focalLength > 0f
                    ? 2f * Mathf.Atan(fbxCamera.sensorSize.x * 0.5f / fbxCamera.focalLength / aspect) * Mathf.Rad2Deg
                    : fbxCamera.fieldOfView;
                // The FBX camera's clip planes arrive in centimetres (×100), so they are set here instead.
                cam.nearClipPlane = 0.5f;
                cam.farClipPlane = 400f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = materials["DIO_Solid"].GetColor("_HazeColor");
                cam.cullingMask = 1 << layer;
                cam.targetTexture = texture;
                cam.allowHDR = true;
                // The picture has 4× MSAA; on screen the pipeline's MSAA is off, so the camera smooths edges with SMAA.
                cam.allowMSAA = !drawsToScreen;
                cam.useOcclusionCulling = false;
                cam.enabled = drawsToScreen; // on screen it draws itself every frame; a picture is drawn by DioramaRig
                var data = cameraObject.GetComponent<UniversalAdditionalCameraData>();
                data.SetRenderer(rendererIndex);
                data.renderPostProcessing = true;
                data.renderShadows = true;
                data.volumeLayerMask = 1 << layer;
                data.antialiasing = drawsToScreen ? AntialiasingMode.SubpixelMorphologicalAntiAliasing : AntialiasingMode.None;
                if (drawsToScreen) StackMenuUiCamera(scene, cam, done);

                var sunObject = new GameObject("Sun", typeof(Light));
                sunObject.layer = layer;
                sunObject.transform.SetParent(rigObject.transform, false);
                sunObject.transform.rotation = Quaternion.Euler(42f, -38f, 0f);
                var sun = sunObject.GetComponent<Light>();
                sun.type = LightType.Directional;
                sun.color = new Color(1f, 0.95f, 0.86f);
                sun.intensity = 1.2f;
                sun.shadows = LightShadows.Hard;
                sun.shadowStrength = 1f;
                sun.cullingMask = 1 << layer;

                var volumeObject = new GameObject("Volume", typeof(Volume));
                volumeObject.layer = layer;
                volumeObject.transform.SetParent(rigObject.transform, false);
                var volume = volumeObject.GetComponent<Volume>();
                volume.isGlobal = true;
                volume.priority = 10f;
                volume.sharedProfile = DioramaProfile(name);

                Volume calm = null;
                List<GameObject> fallback;
                RawImage view = null;
                if (drawsToScreen)
                {
                    EnsureMenuDepthOfField(volume.sharedProfile);
                    var calmObject = new GameObject("CalmVolume", typeof(Volume));
                    calmObject.layer = layer;
                    calmObject.transform.SetParent(rigObject.transform, false);
                    calm = calmObject.GetComponent<Volume>();
                    calm.isGlobal = true;
                    calm.priority = 20f; // above the town's own Volume, so it wins as its weight rises
                    calm.weight = 0f;    // the main menu; DioramaRig fades it with Calm
                    calm.sharedProfile = EnsureMenuCalmProfile();
                    MenuFallbacks(scene, out fallback);
                }
                else view = DioramaView(scene, name, i, texture, viewMaterial, out fallback);
                var brain = menuScene ? MenuShots(scene, rigObject, cam, fbxCameras, config, done) : null;

                var rigSo = new SerializedObject(rigObject.GetComponent<DioramaRig>());
                rigSo.FindProperty("config").objectReferenceValue = config;
                rigSo.FindProperty("dioramaCamera").objectReferenceValue = cam;
                rigSo.FindProperty("sun").objectReferenceValue = sun;
                rigSo.FindProperty("volume").objectReferenceValue = volume;
                rigSo.FindProperty("texture").objectReferenceValue = texture;
                rigSo.FindProperty("view").objectReferenceValue = view;
                rigSo.FindProperty("dioramaName").stringValue = name; // its fog in DioramaConfig
                rigSo.FindProperty("brain").objectReferenceValue = brain;
                rigSo.FindProperty("motion").objectReferenceValue = rigObject.GetComponent<DioramaMotion>();
                rigSo.FindProperty("drawsToScreen").boolValue = drawsToScreen;
                rigSo.FindProperty("calmVolume").objectReferenceValue = calm;
                var fallbackProp = rigSo.FindProperty("fallbackOnly");
                fallbackProp.arraySize = fallback.Count;
                for (var f = 0; f < fallback.Count; f++) fallbackProp.GetArrayElementAtIndex(f).objectReferenceValue = fallback[f];
                rigSo.ApplyModifiedPropertiesWithoutUndo();

                var children = model.GetComponentsInChildren<Transform>(true);
                var motionSo = new SerializedObject(rigObject.GetComponent<DioramaMotion>());
                motionSo.FindProperty("config").objectReferenceValue = config;
                SetArray(motionSo.FindProperty("swaying"), children.Where(t => t.name.StartsWith("Sway_")).ToArray());
                SetArray(motionSo.FindProperty("drifting"), children.Where(t => t.name.StartsWith("Drift_")).ToArray());
                SetArray(motionSo.FindProperty("spinning"), children.Where(t => t.name.StartsWith("Spin_")).ToArray());
                motionSo.FindProperty("cameraTransform").objectReferenceValue = cameraObject.transform;
                motionSo.ApplyModifiedPropertiesWithoutUndo();
                done.Add($"{name} ({children.Count(t => t.name.StartsWith("Sway_"))} sway, {children.Count(t => t.name.StartsWith("Drift_"))} drift, {children.Count(t => t.name.StartsWith("Spin_"))} spin, {children.Count(t => t.name.StartsWith("Photo_"))} photo)");
                rigs.Add(rigObject.GetComponent<DioramaRig>());
                // Gameplay: only Level 1's diorama is saved on, so Edit Mode shows it; SceneryView switches per level.
                if (i > 0) rigObject.SetActive(false);
            }

            // Gameplay: SceneryView gets the rigs by level (element 0 = Level 1), and the tutorial's practice room apart.
            var scenery = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<SceneryView>(true)).FirstOrDefault();
            if (scenery != null && scene.name == "Gameplay")
            {
                var scenerySo = new SerializedObject(scenery);
                var levelRigs = new List<Object>();
                DioramaRig practice = null;
                for (var r = 0; r < rigs.Count; r++)
                {
                    if (names[r] == "Practice") practice = rigs[r];
                    else levelRigs.Add(rigs[r]);
                }
                SetArray(scenerySo.FindProperty("levelDioramas"), levelRigs.ToArray());
                scenerySo.FindProperty("practiceDiorama").objectReferenceValue = practice;
                scenerySo.ApplyModifiedPropertiesWithoutUndo();
            }

            // No other camera draws the Diorama3D layer (the menu/main cameras, the model stage's cameras and rigs).
            var dioramaBit = 1 << layer;
            foreach (var other in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Camera>(true)))
            {
                if (other.GetComponentInParent<DioramaRig>(true) != null) continue; // (true): rigs saved off count too
                if ((other.cullingMask & dioramaBit) == 0) continue;
                Undo.RecordObject(other, "Diorama rigs");
                other.cullingMask &= ~dioramaBit;
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return string.Join(", ", done);
        }

        /// D69/D70: the menu scene's camera moves. The rig's camera gets a CinemachineBrain (updated by DioramaRig each
        /// frame, Manual Update, so it places the camera just before the town is drawn); each Blender camera in the FBX
        /// gets a child "Shot" with a CinemachineCamera at exactly its place, so moving a camera in Blender and exporting
        /// again moves the shot. Then the screens are set up (SetUpMenuScreens).
        static CinemachineBrain MenuShots(UnityEngine.SceneManagement.Scene scene, GameObject rigObject, Camera cam,
            Camera[] fbxCameras, DioramaConfig config, List<string> done)
        {
            var brain = cam.gameObject.AddComponent<CinemachineBrain>();
            brain.UpdateMethod = CinemachineBrain.UpdateMethods.ManualUpdate;
            brain.IgnoreTimeScale = true;
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, config.MoveSeconds);

            var shots = new Dictionary<MenuScreen, CinemachineCamera>();
            foreach (var fbxCamera in fbxCameras)
            {
                if (!ScreenOfCamera(fbxCamera.name, out var screen)) continue;
                shots[screen] = AddShot(fbxCamera.transform, "Shot", rigObject.layer, cam, screen == MenuScreen.MainMenu ? 10 : 0);
                if (screen == HowToPlaySpot)
                    shots[MenuScreen.HowToPlay] = AddShot(fbxCamera.transform, "Shot_HowToPlay", rigObject.layer, cam, 0);
            }
            SetUpMenuScreens(scene, rigObject.GetComponent<DioramaRig>(), brain, shots, config, done);
            return brain;
        }

        /// D115: How to Play has no camera of its own in Blender; its shot stands at this screen's spot.
        internal const MenuScreen HowToPlaySpot = MenuScreen.Leaderboard;

        internal static CinemachineCamera AddShot(Transform at, string name, int layer, Camera cam, int priority)
        {
            var old = at.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var shotObject = new GameObject(name) { layer = layer };
            shotObject.transform.SetParent(at, false);
            var shot = shotObject.AddComponent<CinemachineCamera>();
            var lens = LensSettings.Default;
            lens.FieldOfView = cam.fieldOfView;
            lens.NearClipPlane = cam.nearClipPlane;
            lens.FarClipPlane = cam.farClipPlane;
            shot.Lens = lens;
            shot.Priority = priority;
            return shot;
        }

        /// D70: the menu scene's five screens. A root `MenuScreens` object (the MenuScreens component) holds one
        /// `Screen_<Name>` per screen, each with that screen's canvas (`<Name>Canvas`, given a CanvasGroup) and installer
        /// (`<Name>Installer`, its Screens slot set), wherever they were in the scene. Only Screen_MainMenu is saved on.
        static void SetUpMenuScreens(UnityEngine.SceneManagement.Scene scene, DioramaRig rig, CinemachineBrain brain,
            Dictionary<MenuScreen, CinemachineCamera> shots, DioramaConfig config, List<string> done)
        {
            var holder = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "MenuScreens");
            if (holder == null)
            {
                holder = new GameObject("MenuScreens");
                Undo.RegisterCreatedObjectUndo(holder, "Menu screens");
                if (holder.scene != scene) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(holder, scene);
            }
            var screens = holder.GetComponent<MenuScreens>();
            if (screens == null) screens = holder.AddComponent<MenuScreens>();

            var entries = new List<(MenuScreen id, GameObject root, CanvasGroup ui, CinemachineCamera shot)>();
            foreach (MenuScreen id in System.Enum.GetValues(typeof(MenuScreen)))
            {
                var canvas = FindInScene(scene, id + "Canvas");
                var installer = FindInScene(scene, id + "Installer");
                if (canvas == null || installer == null)
                {
                    done.Add($"{id}: no {id}Canvas or {id}Installer in the scene (run Merge the four menu screens first)");
                    continue;
                }
                var parent = holder.transform.Find("Screen_" + id);
                if (parent == null)
                {
                    var go = new GameObject("Screen_" + id);
                    Undo.RegisterCreatedObjectUndo(go, "Menu screens");
                    go.transform.SetParent(holder.transform, false);
                    parent = go.transform;
                }
                parent.SetSiblingIndex((int)id);
                canvas.SetParent(parent, false);
                installer.SetParent(parent, false);
                var group = canvas.GetComponent<CanvasGroup>();
                if (group == null) group = canvas.gameObject.AddComponent<CanvasGroup>();
                group.alpha = 1f;
                group.interactable = true;
                group.blocksRaycasts = true;
                parent.gameObject.SetActive(id == MenuScreen.MainMenu);
                foreach (var behaviour in installer.GetComponents<MonoBehaviour>())
                {
                    if (behaviour == null) continue;
                    var so = new SerializedObject(behaviour);
                    var slot = so.FindProperty("screens");
                    if (slot == null) continue;
                    slot.objectReferenceValue = screens;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                shots.TryGetValue(id, out var shot);
                if (shot == null) done.Add($"{id}: the town FBX has no camera for this screen");
                entries.Add((id, parent.gameObject, group, shot));
            }

            var screensSo = new SerializedObject(screens);
            screensSo.FindProperty("config").objectReferenceValue = config;
            screensSo.FindProperty("rig").objectReferenceValue = rig;
            screensSo.FindProperty("brain").objectReferenceValue = brain;
            var list = screensSo.FindProperty("screens");
            list.arraySize = entries.Count;
            for (var k = 0; k < entries.Count; k++)
            {
                var e = list.GetArrayElementAtIndex(k);
                e.FindPropertyRelative("id").enumValueIndex = (int)entries[k].id;
                e.FindPropertyRelative("root").objectReferenceValue = entries[k].root;
                e.FindPropertyRelative("ui").objectReferenceValue = entries[k].ui;
                e.FindPropertyRelative("shot").objectReferenceValue = entries[k].shot;
            }
            screensSo.ApplyModifiedPropertiesWithoutUndo();
            done.Add($"{entries.Count} menu screens");
        }

        static Transform FindInScene(UnityEngine.SceneManagement.Scene scene, string objectName) =>
            scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .FirstOrDefault(t => t.name == objectName);

        /// D70, one time: moves the Recycling Guide, Achievements, Leaderboard and Settings screens (each scene's
        /// `<Name>Canvas` and `<Name>Installer`) into MainMenu, points their canvases at its camera, takes the four
        /// scenes out of Build Settings, then rebuilds the menu's rig and screens. Their cameras, event systems, lights,
        /// post-processing and town copies stay behind; archive the four scene files afterwards (Archive/).
        [MenuItem("Recreo/Tools/Menu screens/Merge the four menu screens into MainMenu (one time)")]
        static void MergeMenuScreensMenu() => Debug.Log("Menu screens: " + MergeMenuScreens());

        public static string MergeMenuScreens()
        {
            const string folder = "Assets/_Project/Scenes";
            var main = EditorSceneManager.OpenScene($"{folder}/{MenuSceneName}.unity", OpenSceneMode.Single);
            var camera = main.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Camera>(true))
                .FirstOrDefault(c => c.CompareTag("MainCamera"));
            if (camera == null) return "MainMenu has no Main Camera";
            var report = new List<string>();
            foreach (var id in OtherMenuScreens)
            {
                var path = $"{folder}/{id}.unity";
                if (FindInScene(main, id + "Canvas") != null) { report.Add($"{id}: already in MainMenu"); continue; }
                if (!System.IO.File.Exists(path)) { report.Add($"{id}: no scene"); continue; }
                var other = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                var moved = 0;
                foreach (var root in other.GetRootGameObjects())
                {
                    if (root.name != id + "Canvas" && root.name != id + "Installer") continue;
                    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, main);
                    var canvas = root.GetComponent<Canvas>();
                    if (canvas != null) canvas.worldCamera = camera;
                    moved++;
                }
                EditorSceneManager.CloseScene(other, true); // its file is left as it was
                report.Add($"{id}: {moved} moved");
            }
            EditorBuildSettings.scenes = EditorBuildSettings.scenes
                .Where(s => !OtherMenuScreens.Any(id => s.path.EndsWith($"/{id}.unity"))).ToArray();
            EditorSceneManager.MarkSceneDirty(main);
            EditorSceneManager.SaveScene(main);
            report.Add("rig: " + RebuildDioramaRigs());
            return string.Join("; ", report);
        }

        /// D70: shows one menu screen in Edit Mode (to see or edit it), with the town camera at its spot. The game always
        /// starts on the main menu (MenuScreens.Awake), so saving while previewing another screen is harmless.
        [MenuItem("Recreo/Tools/Menu screens/Preview: Main menu")] static void PreviewMain() => PreviewScreen(MenuScreen.MainMenu);
        [MenuItem("Recreo/Tools/Menu screens/Preview: Recycling Guide")] static void PreviewGuide() => PreviewScreen(MenuScreen.RecyclingGuide);
        [MenuItem("Recreo/Tools/Menu screens/Preview: Achievements")] static void PreviewAchievements() => PreviewScreen(MenuScreen.Achievements);
        [MenuItem("Recreo/Tools/Menu screens/Preview: Leaderboard")] static void PreviewLeaderboard() => PreviewScreen(MenuScreen.Leaderboard);
        [MenuItem("Recreo/Tools/Menu screens/Preview: Settings")] static void PreviewSettings() => PreviewScreen(MenuScreen.Settings);
        [MenuItem("Recreo/Tools/Menu screens/Preview: How to Play")] static void PreviewHowToPlay() => PreviewScreen(MenuScreen.HowToPlay);

        internal static void PreviewScreen(MenuScreen target)
        {
            var screens = Object.FindAnyObjectByType<MenuScreens>(FindObjectsInactive.Include);
            if (screens == null) { Debug.LogWarning("Open MainMenu first (it has the menu screens)."); return; }
            var so = new SerializedObject(screens);
            var list = so.FindProperty("screens");
            Transform shotTransform = null;
            for (var k = 0; k < list.arraySize; k++)
            {
                var e = list.GetArrayElementAtIndex(k);
                var id = (MenuScreen)e.FindPropertyRelative("id").enumValueIndex;
                var root = e.FindPropertyRelative("root").objectReferenceValue as GameObject;
                var shot = e.FindPropertyRelative("shot").objectReferenceValue as CinemachineCamera;
                if (root != null) { Undo.RecordObject(root, "Preview menu screen"); root.SetActive(id == target); }
                if (shot != null) { Undo.RecordObject(shot, "Preview menu screen"); shot.Priority = id == target ? 10 : 0; }
                if (id == target && shot != null) shotTransform = shot.transform;
            }
            var brain = so.FindProperty("brain").objectReferenceValue as CinemachineBrain;
            var rig = so.FindProperty("rig").objectReferenceValue as DioramaRig;
            if (brain != null && shotTransform != null)
            {
                Undo.RecordObject(brain.transform, "Preview menu screen");
                brain.transform.SetPositionAndRotation(shotTransform.position, shotTransform.rotation);
            }
            if (rig != null)
            {
                rig.RenderNow();
                // D71 B2: the town is drawn live; show the screen's blur and wash (saved at 0 on the main menu).
                if (rig.DrawsToScreen) rig.PreviewCalm(MenuScreens.IsCalm(target) ? 1f : 0f);
            }
            EditorSceneManager.MarkSceneDirty(screens.gameObject.scene);
        }

        static void SetArray(SerializedProperty property, Object[] values)
        {
            property.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        // The picture in the UI, a RawImage that fills the screen at 16:9 without stretching (an AspectRatioFitter in
        // Envelope Parent mode, like the level photos).
        // Main menu: `Diorama` just above Background (the Ground strip becomes a fallback).
        // Gameplay: `Scenery/Diorama_<Name>` on top of the level photo and its tint, which become the fallbacks; only
        // Level 1's picture is saved on (the photo and tint are saved off), the others are switched on by SceneryView.
        static RawImage DioramaView(UnityEngine.SceneManagement.Scene scene, string name, int index, RenderTexture texture,
            Material material, out List<GameObject> fallback)
        {
            fallback = new List<GameObject>();
            Transform parent;
            string objectName;
            int siblingIndex;
            var savedOn = true;
            if (scene.name == MenuSceneName)
            {
                // The menu scene: the picture goes on BackgroundCanvas, after the Background moved there from the main
                // menu's canvas (see BackgroundCanvasName); the fallbacks stay on that canvas.
                var canvas = MenuUiCanvas(scene);
                if (canvas == null) return null;
                var back = EnsureBackgroundCanvas(scene, canvas);
                var background = back.transform.Find("Background");
                if (background == null) return null;
                // A picture made by the first version of this tool sits in the UI canvas: move it behind, and drop the
                // CanvasGroup it had (it was meant to keep it out of the UI's fade, which doesn't work, see above).
                var earlier = canvas.transform.Find("Diorama");
                if (earlier != null)
                {
                    earlier.SetParent(back.transform, false);
                    var group = earlier.GetComponent<CanvasGroup>();
                    if (group != null) Object.DestroyImmediate(group);
                }
                var ground = canvas.transform.Find("Ground");
                if (ground != null) { fallback.Add(ground.gameObject); ground.gameObject.SetActive(false); }
                // Since 8 Nov 2026 the four bins stand inside the menu diorama (modelled in its Blender scene), so the
                // UI bins (BinsDecor) show only with dioramas off.
                var binsDecor = canvas.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "BinsDecor");
                if (binsDecor != null) { fallback.Add(binsDecor.gameObject); binsDecor.gameObject.SetActive(false); }
                parent = back.transform;
                objectName = "Diorama";
                siblingIndex = background.GetSiblingIndex() + 1;
            }
            else if (scene.name == "Gameplay")
            {
                var scenery = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<SceneryView>(true)).FirstOrDefault();
                if (scenery == null) return null;
                var so = new SerializedObject(scenery);
                var picture = so.FindProperty("picture").objectReferenceValue as Component;
                var tint = so.FindProperty("tint").objectReferenceValue as GameObject;
                if (picture != null) fallback.Add(picture.gameObject);
                if (tint != null) fallback.Add(tint);
                savedOn = index == 0;
                if (savedOn) foreach (var go in fallback) go.SetActive(false);
                parent = scenery.transform;
                objectName = $"Diorama_{name}";
                siblingIndex = scenery.transform.childCount; // above the photo and the tint
            }
            else return null;

            var existing = parent.Find(objectName);
            GameObject viewObject;
            if (existing != null) viewObject = existing.gameObject;
            else
            {
                viewObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
                Undo.RegisterCreatedObjectUndo(viewObject, "Diorama rigs");
                viewObject.layer = parent.gameObject.layer;
                viewObject.transform.SetParent(parent, false);
            }
            viewObject.transform.SetSiblingIndex(Mathf.Min(siblingIndex, parent.childCount - 1));
            var rect = (RectTransform)viewObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var fitter = viewObject.GetComponent<AspectRatioFitter>();
            if (fitter == null) fitter = Undo.AddComponent<AspectRatioFitter>(viewObject);
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = (float)texture.width / texture.height;
            var raw = viewObject.GetComponent<RawImage>();
            raw.texture = texture;
            raw.material = material;
            raw.raycastTarget = false;
            raw.color = Color.white;
            viewObject.SetActive(savedOn);
            return raw;
        }

        /// D69/D70: the main menu's canvas (MainMenuCanvas, a root before D70, under MenuScreens/Screen_MainMenu since).
        static Canvas MenuUiCanvas(UnityEngine.SceneManagement.Scene scene)
        {
            var t = FindInScene(scene, MenuSceneName + "Canvas");
            return t != null ? t.GetComponent<Canvas>() : null;
        }

        /// D69: the canvas behind a menu screen's UI canvas, for its flat Background and the town picture. Same camera,
        /// plane distance, scaling and sorting layer as the UI canvas, one step lower in the sorting order, so it is drawn
        /// first; no GraphicRaycaster (nothing on it takes clicks). Moves the Background here. Idempotent.
        static Canvas EnsureBackgroundCanvas(UnityEngine.SceneManagement.Scene scene, Canvas ui)
        {
            var go = scene.GetRootGameObjects().FirstOrDefault(r => r.name == BackgroundCanvasName);
            if (go == null)
            {
                go = new GameObject(BackgroundCanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                Undo.RegisterCreatedObjectUndo(go, "Diorama rigs");
                if (go.scene != scene) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, scene);
            }
            go.layer = ui.gameObject.layer;
            if (ui.transform.parent == null) go.transform.SetSiblingIndex(ui.transform.GetSiblingIndex()); // above the UI canvas
            var back = go.GetComponent<Canvas>();
            back.renderMode = ui.renderMode;
            back.worldCamera = ui.worldCamera;
            back.planeDistance = ui.planeDistance;
            back.sortingLayerID = ui.sortingLayerID;
            back.sortingOrder = ui.sortingOrder - 1;
            back.additionalShaderChannels = ui.additionalShaderChannels;
            var scaler = go.GetComponent<CanvasScaler>();
            var uiScaler = ui.GetComponent<CanvasScaler>();
            if (uiScaler != null)
            {
                scaler.uiScaleMode = uiScaler.uiScaleMode;
                scaler.referenceResolution = uiScaler.referenceResolution;
                scaler.screenMatchMode = uiScaler.screenMatchMode;
                scaler.matchWidthOrHeight = uiScaler.matchWidthOrHeight;
                scaler.referencePixelsPerUnit = uiScaler.referencePixelsPerUnit;
            }
            var background = ui.transform.Find("Background");
            if (background != null)
            {
                background.SetParent(go.transform, false);
                background.SetSiblingIndex(0);
            }
            return back;
        }

        static Material EnsureDioramaViewMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(DioramaViewMaterialPath);
            if (material != null) return material;
            material = new Material(Shader.Find("Recreo/UI/DioramaView")) { name = "M_DioramaView" };
            AssetDatabase.CreateAsset(material, DioramaViewMaterialPath);
            return material;
        }

        // The saved materials of one diorama (its own folder, so each scene can have its own haze and tones).
        static Dictionary<string, Material> EnsureDioramaMaterials(string name)
        {
            var folder = $"{DioramaMaterialsFolder}/{name}";
            if (!AssetDatabase.IsValidFolder(DioramaMaterialsFolder)) AssetDatabase.CreateFolder("Assets/_Project/Art/Materials", "Dioramas");
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(DioramaMaterialsFolder, name);
            var shader = Shader.Find("Recreo/3D/Diorama");
            var result = new Dictionary<string, Material>();
            foreach (var kind in new[] { "DIO_Solid", "DIO_Foliage", "DIO_Glow", "DIO_Sky", "DIO_Grass", "DIO_NoShadow", "DIO_Photo", "DIO_Leaves" })
            {
                var path = $"{folder}/{kind}.mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null)
                {
                    material = new Material(shader) { name = kind };
                    if (kind == "DIO_Foliage") material.SetFloat("_Wind", 1f);
                    // Grass blades: wind, and no ink outline (on thin blades it would turn the lawn dark).
                    if (kind == "DIO_Grass") { material.SetFloat("_Wind", 1f); material.SetFloat("_OutlineWidth", 0f); }
                    // Loose leaves (a leaf pile): a little wind, and no ink (each leaf is only a few pixels).
                    if (kind == "DIO_Leaves") { material.SetFloat("_Wind", 1f); material.SetFloat("_WindStrength", 0.03f); material.SetFloat("_OutlineWidth", 0f); }
                    if (kind == "DIO_Glow") material.SetFloat("_Emission", 2.5f);
                    if (kind == "DIO_Sky") material.SetFloat("_Unlit", 1f);
                    // A picture in a frame: a flat panel with UVs (its image comes from DioramaConfig), no ink round it.
                    if (kind == "DIO_Photo") material.SetFloat("_OutlineWidth", 0f);
                    AssetDatabase.CreateAsset(material, path);
                }
                result[kind] = material;
            }
            return result;
        }

        // The FBX uses the saved materials (by the Blender material's name), with its cameras and vertex colours.
        static void RemapDioramaMaterials(string fbxPath, Dictionary<string, Material> materials)
        {
            if (AssetImporter.GetAtPath(fbxPath) is not ModelImporter importer) return;
            importer.importCameras = true;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importBlendShapes = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            foreach (var pair in materials)
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key), pair.Value);
            importer.SaveAndReimport();
        }

        static RenderTexture DioramaTexture(string name)
        {
            var path = $"{RenderTexturesFolder}/RT_Diorama_{name}.renderTexture";
            var texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            // The saved picture (Edit Mode, and Play when the preset asks for this size) is 1920 x 1080 with 4x
            // anti-aliasing (8 Nov 2026: 1280 x 720 looked low resolution). The preset's own size is used in Play.
            if (texture != null)
            {
                if (texture.width != 1920 || texture.height != 1080 || texture.antiAliasing != 4)
                {
                    texture.Release();
                    texture.width = 1920;
                    texture.height = 1080;
                    texture.antiAliasing = 4;
                    EditorUtility.SetDirty(texture);
                }
                return texture;
            }
            texture = new RenderTexture(1920, 1080, 24, RenderTextureFormat.DefaultHDR)
            {
                name = $"RT_Diorama_{name}",
                antiAliasing = 4,
                useMipMap = true,
                autoGenerateMips = true,
                filterMode = FilterMode.Trilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            AssetDatabase.CreateAsset(texture, path);
            return texture;
        }

        // Bloom (lamps and lanterns glow), colour adjustments and a gentle tonemap, saved per diorama.
        static VolumeProfile DioramaProfile(string name)
        {
            var path = $"Assets/_Project/Art/PostProcessing/DioramaPost_{name}.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.0f);
            bloom.intensity.Override(0.8f);
            bloom.scatter.Override(0.7f);
            var adjust = profile.Add<ColorAdjustments>(true);
            adjust.postExposure.Override(0.1f);
            adjust.contrast.Override(6f);
            adjust.saturation.Override(10f);
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.Neutral);
            foreach (var component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            return profile;
        }

        // D71 B2: the main menu's tilt-shift is URP's Depth of Field on the town's own profile (DioramaPost_Menu). Added
        // once with starting values; a rebuild keeps whatever was tuned since (Recreo → Configuration → Visual Effects).
        // Gaussian (the lighter mode for phones) blurs only what is far: the town's camera sees the street at about
        // 20–35 m and the skyline and hills beyond 100 m (measured 21 Nov 2026).
        static void EnsureMenuDepthOfField(VolumeProfile profile)
        {
            if (profile == null || profile.Has<DepthOfField>()) return;
            var dof = profile.Add<DepthOfField>(true);
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(45f);
            dof.gaussianEnd.Override(130f);
            dof.gaussianMaxRadius.Override(1f);
            dof.highQualitySampling.Override(true);
            dof.name = nameof(DepthOfField);
            AssetDatabase.AddObjectToAsset(dof, profile);
            EditorUtility.SetDirty(profile);
        }

        const string MenuCalmProfilePath = "Assets/_Project/Art/PostProcessing/DioramaCalm_Menu.asset";

        // D71 B2: the blur and cream wash behind the Recycling Guide, Achievements, Leaderboard and Settings (before:
        // DioramaView's Screen Blur and Screen Wash). A second Volume on the town whose weight DioramaRig fades with the
        // screen's buttons; its Depth of Field blurs the whole town, its Color Adjustments lighten and soften it towards
        // a light cream so dark text reads well. Made once; a rebuild keeps the tuned values.
        static VolumeProfile EnsureMenuCalmProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(MenuCalmProfilePath);
            if (profile != null) return profile;
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, MenuCalmProfilePath);
            var dof = profile.Add<DepthOfField>(true);
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(0f);
            dof.gaussianEnd.Override(25f);
            dof.gaussianMaxRadius.Override(1.5f);
            dof.highQualitySampling.Override(true);
            var wash = profile.Add<ColorAdjustments>(true);
            wash.postExposure.Override(0.45f);
            wash.contrast.Override(-30f);
            wash.saturation.Override(-25f);
            wash.colorFilter.Override(new Color(1f, 0.97f, 0.9f));
            foreach (var component in profile.components)
            {
                component.name = component.GetType().Name;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            return profile;
        }

        // D71 B2: the menu scene's Main Camera (the UI) becomes an Overlay camera stacked on the town's camera, so the
        // canvases are drawn on top of the live town, without its blur. Returns false if there is no Main Camera.
        static bool StackMenuUiCamera(UnityEngine.SceneManagement.Scene scene, Camera town, List<string> done)
        {
            var ui = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Camera>(true))
                .FirstOrDefault(c => c.CompareTag("MainCamera") && c.GetComponentInParent<DioramaRig>(true) == null);
            if (ui == null) { done.Add("no Main Camera to stack on the town"); return false; }
            var uiData = ui.GetUniversalAdditionalCameraData();
            Undo.RecordObject(uiData, "Diorama rigs");
            uiData.renderType = CameraRenderType.Overlay;
            var townData = town.GetUniversalAdditionalCameraData();
            townData.renderType = CameraRenderType.Base;
            townData.cameraStack.Clear();
            townData.cameraStack.Add(ui);
            EditorUtility.SetDirty(uiData);
            EditorUtility.SetDirty(townData);
            return true;
        }

        // D71 B2: the menu scene has no town picture any more. Removes the `Diorama` RawImage (the first tool version's
        // inside the UI canvas, or on BackgroundCanvas) and makes the flat Background, the Ground strip and the UI bins
        // the fallbacks, shown only with dioramas off (otherwise the Background would cover the town).
        static void MenuFallbacks(UnityEngine.SceneManagement.Scene scene, out List<GameObject> fallback)
        {
            fallback = new List<GameObject>();
            var canvas = MenuUiCanvas(scene);
            if (canvas == null) return;
            var back = EnsureBackgroundCanvas(scene, canvas);
            foreach (var parent in new[] { canvas.transform, back.transform })
            {
                var picture = parent.Find("Diorama");
                if (picture != null) Undo.DestroyObjectImmediate(picture.gameObject);
            }
            var background = back.transform.Find("Background");
            var ground = canvas.transform.Find("Ground");
            var binsDecor = canvas.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "BinsDecor");
            foreach (var t in new[] { background, ground, binsDecor })
            {
                if (t == null) continue;
                Undo.RecordObject(t.gameObject, "Diorama rigs");
                t.gameObject.SetActive(false);
                fallback.Add(t.gameObject);
            }
        }

        // A named layer (the first free user slot if it doesn't exist yet). -1 if there is no free slot.
        static int EnsureLayer(string layerName)
        {
            var existing = LayerMask.NameToLayer(layerName);
            if (existing >= 0) return existing;
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            for (var i = 8; i < layers.arraySize; i++)
            {
                var slot = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(slot.stringValue)) continue;
                slot.stringValue = layerName;
                tagManager.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
            return -1;
        }

        // The dioramas' own renderer: a copy of Renderer3D with post-processing (for bloom), in the URP asset's list.
        // The item and bin cameras keep Renderer3D, so nothing changes for them.
        static int EnsureDioramaRenderer()
        {
            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DioramaRendererPath);
            if (renderer == null)
            {
                if (!AssetDatabase.CopyAsset(Renderer3DPath, DioramaRendererPath)) return -1;
                renderer = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DioramaRendererPath);
            }
            var rendererSo = new SerializedObject(renderer);
            var post = rendererSo.FindProperty("postProcessData");
            if (post != null && post.objectReferenceValue == null)
            {
                var guid = AssetDatabase.FindAssets("t:PostProcessData").FirstOrDefault();
                if (guid != null) post.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(guid));
                rendererSo.ApplyModifiedPropertiesWithoutUndo();
            }
            var urp = AssetDatabase.LoadAssetAtPath<ScriptableObject>(UrpAssetPath);
            var urpSo = new SerializedObject(urp);
            var list = urpSo.FindProperty("m_RendererDataList");
            for (var i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == renderer) return i;
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = renderer;
            urpSo.ApplyModifiedPropertiesWithoutUndo();
            return list.arraySize - 1;
        }

        // One permanent bin rig (D60; shared by the main menu and, since 8 Nov 2026, the play field): under parent, an
        // instance of the bin's FBX on a pivot turned like the play field's bins (its English title hidden), and an
        // orthographic camera on the Models3D layer drawing into the saved texture, framed with room for the lid. An
        // old rig of the same name is replaced.
        static ModelRig BuildBinRig(Transform parent, WasteCategory category, int index, GameObject binModel,
            RenderTexture texture, int layer, PlayFieldConfig playField, Vector2Int size)
        {
            var old = parent.Find($"BinRig_{category}");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            var rigObject = new GameObject($"BinRig_{category}", typeof(ModelRig));
            Undo.RegisterCreatedObjectUndo(rigObject, "Bin rigs");
            rigObject.layer = layer;
            rigObject.transform.SetParent(parent, false);
            rigObject.transform.localPosition = new Vector3(10f * index, 0f, 0f);
            var pivot = new GameObject("Pivot").transform;
            pivot.gameObject.layer = layer;
            pivot.SetParent(rigObject.transform, false);
            pivot.localRotation = Quaternion.Euler(0f, playField.BinYaw, 0f);

            var model = (GameObject)PrefabUtility.InstantiatePrefab(binModel, pivot);
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                t.gameObject.layer = layer;
                if (t.name.EndsWith("_Title_Mesh") || t.name.EndsWith("_Title")) t.gameObject.SetActive(false);
            }
            var bounds = ModelStage.Bounds(model);
            model.transform.position += pivot.position - bounds.center;

            var cameraObject = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData));
            cameraObject.layer = layer;
            cameraObject.transform.SetParent(rigObject.transform, false);
            var cam = cameraObject.GetComponent<Camera>();
            ConfigureBinCamera(cam, layer, playField, texture);

            var hinge = model.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "LidHinge" || t.name.EndsWith("_LidHinge"));
            ModelStage.FrameBin(cam, model, hinge, playField, (float)size.x / size.y);

            var rig = rigObject.GetComponent<ModelRig>();
            var rigSo = new SerializedObject(rig);
            rigSo.FindProperty("rigCamera").objectReferenceValue = cam;
            rigSo.FindProperty("pivot").objectReferenceValue = pivot;
            rigSo.FindProperty("model").objectReferenceValue = model;
            rigSo.FindProperty("texture").objectReferenceValue = texture;
            rigSo.ApplyModifiedPropertiesWithoutUndo();
            return rig;
        }

        // A bin camera's settings (shared by the permanent rigs and the still pictures): orthographic, a transparent
        // background, only the Models3D layer, the 3D renderer, no post-processing or shadows.
        internal static void ConfigureBinCamera(Camera cam, int layer, PlayFieldConfig playField, RenderTexture texture)
        {
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            cam.cullingMask = 1 << layer;
            cam.targetTexture = texture;
            cam.allowHDR = false;
            cam.allowMSAA = true;
            cam.useOcclusionCulling = false;
            var data = cam.GetComponent<UniversalAdditionalCameraData>();
            data.SetRenderer(playField.RendererIndex);
            data.renderPostProcessing = false;
            data.renderShadows = false;
            data.antialiasing = AntialiasingMode.None;
        }

        internal const string DirtyBinPicture = "Assets/_Project/Art/Bins/Bin_Paper_Dirty.png";
        const int BinStillSize = 512;
        const float BinStillMargin = 1.04f; // a little air round the bin, so nothing touches the picture's edge

        [MenuItem("Recreo/Tools/Render bin still pictures")]
        static void RenderBinStillsMenu() => Debug.Log("Bin still pictures: " + RenderBinStills());

        /// Renders each category's bin still picture again (CategoryCatalog → Bin Picture: the How to Play cards, and the
        /// main menu's bins when 3D is off), from the bin's FBX: 512 × 512, lid shut, turned like the play field's bins
        /// and filling the picture, in the selected toon style, lit by the open scene's ModelStage lights. Run it after a bin model
        /// or a bin logo changes (13 Nov 2026; before, the stills were made by one-off scripts). The PNG files are
        /// overwritten in place, so their Sprite import settings stay. Everything it builds is temporary and unsaved:
        /// the open scene is not changed.
        public static string RenderBinStills()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var stage = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ModelStage>(true)).FirstOrDefault();
            var catalog = AssetDatabase.LoadAssetAtPath<CategoryCatalog>(CategoryCatalogPath);
            var playField = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(PlayFieldPath);
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(VisualEffectsPath);
            if (stage == null) return "no ModelStage in the open scene (open Gameplay, Challenge or MainMenu: its lights light the bins)";
            if (catalog == null || playField == null || effects == null) return "a config asset is missing";
            if (RenderPipelineManager.currentPipeline == null)
                return "the render pipeline is not running yet: click the Game view once, then run this again";
            var layer = LayerMask.NameToLayer(playField.LayerName);
            if (layer < 0) return $"no '{playField.LayerName}' layer";

            var picture = new RenderTexture(BinStillSize, BinStillSize, 24, RenderTextureFormat.ARGB32)
            {
                name = "BinStill (temporary)",
                antiAliasing = Mathf.Clamp(Mathf.ClosestPowerOfTwo(playField.AntiAliasing), 1, 8),
                hideFlags = HideFlags.HideAndDontSave
            };
            picture.Create();
            var root = new GameObject("BinStill (temporary)") { hideFlags = HideFlags.HideAndDontSave };
            root.transform.position = stage.transform.position + new Vector3(0f, 300f, 0f); // away from every rig and slot

            // The toon shaders read shared values the stage only sets in Play; an ink outline's width follows the
            // picture's size, as in the game (a still is a little bigger than a play field bin's picture).
            ModelStage.SetToonGlobals(effects);
            var scaleId = Shader.PropertyToID(ModelStage.PictureScaleProperty);
            var oldScale = Shader.GetGlobalFloat(scaleId);
            Shader.SetGlobalFloat(scaleId, BinStillSize / (float)Mathf.Max(1, playField.BinTextureSize.y));

            var style = effects.SelectedStyle;
            var styled = effects.ToonShading && !(style != null && style.Template == null); // as ModelStage.ApplyMaterials
            var done = new List<string>();
            var copies = new List<Material>();
            try
            {
                // each bin's picture, and one dirty bin for How to Play's note (D115)
                var stills = catalog.Entries.Where(e => e != null)
                    .Select(e => (e.Category, model: e.BinModel, path: e.BinPicture != null ? AssetDatabase.GetAssetPath(e.BinPicture) : null)).ToList();
                var paper = catalog.Get(WasteCategory.Paper);
                stills.Add((paper.Category, paper.BinModelDirty, DirtyBinPicture));
                foreach (var entry in stills)
                {
                    var path = entry.path;
                    if (entry.model == null || string.IsNullOrEmpty(path) || !path.EndsWith(".png"))
                    {
                        done.Add($"{entry.Category}: skipped (no bin model, or its Bin Picture is not a PNG)");
                        continue;
                    }

                    var pivot = new GameObject("Pivot") { hideFlags = HideFlags.HideAndDontSave }.transform;
                    pivot.SetParent(root.transform, false);
                    pivot.localRotation = Quaternion.Euler(0f, playField.BinYaw, 0f);
                    var model = Object.Instantiate(entry.model, pivot);
                    foreach (var t in model.GetComponentsInChildren<Transform>(true))
                    {
                        t.gameObject.layer = layer;
                        t.gameObject.hideFlags = HideFlags.HideAndDontSave;
                        if (t.name.EndsWith("_Title_Mesh") || t.name.EndsWith("_Title")) t.gameObject.SetActive(false);
                    }
                    var bounds = ModelStage.Bounds(model);
                    model.transform.position += pivot.position - bounds.center;

                    if (styled)
                        foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                        {
                            var own = renderer.sharedMaterials;
                            var swapped = new Material[own.Length];
                            for (var m = 0; m < own.Length; m++)
                            {
                                swapped[m] = ModelStage.StyledCopy(effects, own[m]);
                                if (swapped[m] != null) copies.Add(swapped[m]);
                            }
                            renderer.sharedMaterials = swapped;
                        }

                    var cameraObject = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData))
                        { hideFlags = HideFlags.HideAndDontSave };
                    cameraObject.transform.SetParent(root.transform, false);
                    var cam = cameraObject.GetComponent<Camera>();
                    ConfigureBinCamera(cam, layer, playField, picture);
                    cam.enabled = false; // drawn once, by hand
                    // The play field's view direction (FrameBin aims the camera at the bin's middle), but not its size:
                    // there the picture leaves room for the open lid and lets the bin run off the bottom. A still shows
                    // the whole closed bin, so the size is measured from the bin's corners as this camera sees them.
                    ModelStage.FrameBin(cam, model, null, playField, 1f);
                    var box = ModelStage.Bounds(model);
                    float halfHeight = 0f, halfWidth = 0f;
                    for (var corner = 0; corner < 8; corner++)
                    {
                        var world = box.center + Vector3.Scale(box.extents,
                            new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f));
                        var seen = cam.transform.InverseTransformPoint(world);
                        halfHeight = Mathf.Max(halfHeight, Mathf.Abs(seen.y));
                        halfWidth = Mathf.Max(halfWidth, Mathf.Abs(seen.x));
                    }
                    cam.orthographicSize = Mathf.Max(halfHeight, halfWidth) * BinStillMargin;
                    cam.Render();

                    // Read the picture back (through a plain texture, which also resolves the anti-aliasing).
                    var resolved = RenderTexture.GetTemporary(BinStillSize, BinStillSize, 0, RenderTextureFormat.ARGB32);
                    Graphics.Blit(picture, resolved);
                    var previous = RenderTexture.active;
                    RenderTexture.active = resolved;
                    var image = new Texture2D(BinStillSize, BinStillSize, TextureFormat.RGBA32, false);
                    image.ReadPixels(new Rect(0, 0, BinStillSize, BinStillSize), 0, 0);
                    RenderTexture.active = previous;
                    RenderTexture.ReleaseTemporary(resolved);
                    var solid = Unpremultiply(image);
                    System.IO.File.WriteAllBytes(path, image.EncodeToPNG());
                    Object.DestroyImmediate(image);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

                    cam.targetTexture = null;
                    Object.DestroyImmediate(cameraObject);
                    Object.DestroyImmediate(pivot.gameObject);
                    done.Add($"{entry.Category} → {System.IO.Path.GetFileName(path)} ({solid * 100f:0}% of the picture covered)");
                }
            }
            finally
            {
                Shader.SetGlobalFloat(scaleId, oldScale);
                foreach (var copy in copies)
                    if (copy != null) Object.DestroyImmediate(copy);
                Object.DestroyImmediate(root);
                picture.Release();
                Object.DestroyImmediate(picture);
            }
            return string.Join(", ", done);
        }

        const string ItemsFolder = "Assets/_Project/Data/Items";
        const float ItemPictureMargin = 1.06f; // air round the item, so nothing touches the picture's edge

        [MenuItem("Recreo/Tools/Render item pictures (toon style)")]
        static void RenderItemPicturesMenu() => Debug.Log("Item pictures: " + RenderItemPictures());

        /// D72 follow-up (23 Nov 2026, the developer: "scrap the live card model. Only picture of item with shading."):
        /// films each of the 36 item models once, the way the levels show them (the item's rest angle and view direction
        /// from PlayFieldConfig, the selected toon style through ModelStage.StyledCopy, lit by the open scene's ModelStage
        /// lights), and writes the picture over the item's Icon PNG (Art/Items/Item_<id>.png, 512 × 512), so the Recycling
        /// Guide's cards and pop-up show the items with the game's shading. A still doesn't turn, so it is framed tightly
        /// from the model's corners. The PNG files keep their import settings. Run it again after a model or the toon
        /// style changes (with item ids, only those). The Blender renders it replaced are in Archive/2026-11-23_item_renders/. Nothing in the open
        /// scene is changed.
        public static string RenderItemPictures(params string[] only)
        {
            var scene = EditorSceneManager.GetActiveScene();
            var stage = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ModelStage>(true)).FirstOrDefault();
            var playField = AssetDatabase.LoadAssetAtPath<PlayFieldConfig>(PlayFieldPath);
            var effects = AssetDatabase.LoadAssetAtPath<VisualEffectsConfig>(VisualEffectsPath);
            if (stage == null) return "no ModelStage in the open scene (open Gameplay, Challenge or MainMenu: its lights light the items)";
            if (playField == null || effects == null) return "a config asset is missing";
            if (RenderPipelineManager.currentPipeline == null)
                return "the render pipeline is not running yet: click the Game view once, then run this again";
            var layer = LayerMask.NameToLayer(playField.LayerName);
            if (layer < 0) return $"no '{playField.LayerName}' layer";
            const int size = BinStillSize;

            var picture = new RenderTexture(size, size, 24, RenderTextureFormat.ARGB32)
            {
                name = "ItemPicture (temporary)",
                antiAliasing = Mathf.Clamp(Mathf.ClosestPowerOfTwo(playField.AntiAliasing), 1, 8),
                hideFlags = HideFlags.HideAndDontSave
            };
            picture.Create();
            var root = new GameObject("ItemPicture (temporary)") { hideFlags = HideFlags.HideAndDontSave };
            root.transform.position = stage.transform.position + new Vector3(0f, 340f, 0f); // away from every rig and slot

            // As for the bins: the toon shaders' shared values, and the ink outline and pixel size scaled to this
            // picture's size (an item's picture in a level is ItemTextureSize wide).
            ModelStage.SetToonGlobals(effects);
            var scaleId = Shader.PropertyToID(ModelStage.PictureScaleProperty);
            var oldScale = Shader.GetGlobalFloat(scaleId);
            Shader.SetGlobalFloat(scaleId, size / (float)Mathf.Max(1, playField.ItemTextureSize));

            var style = effects.SelectedStyle;
            var styled = effects.ToonShading && !(style != null && style.Template == null); // as ModelStage.ApplyMaterials
            var done = new List<string>();
            var copies = new List<Material>();
            var items = AssetDatabase.FindAssets("t:WasteItemData", new[] { ItemsFolder }).Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<WasteItemData>).Where(i => i != null && (only.Length == 0 || only.Contains(i.Id)))
                .OrderBy(i => i.Id).ToList();
            try
            {
                foreach (var item in items)
                {
                    var path = item.Icon != null ? AssetDatabase.GetAssetPath(item.Icon) : null;
                    if (item.Model == null || string.IsNullOrEmpty(path) || !path.EndsWith(".png"))
                    {
                        done.Add($"{item.Id}: skipped (no model, or its Icon is not a PNG)");
                        continue;
                    }

                    var pivot = new GameObject("Pivot") { hideFlags = HideFlags.HideAndDontSave }.transform;
                    pivot.SetParent(root.transform, false);
                    pivot.localRotation = Quaternion.Euler(0f, playField.ItemRestYaw, 0f);
                    var model = Object.Instantiate(item.Model, pivot);
                    foreach (var t in model.GetComponentsInChildren<Transform>(true))
                    {
                        t.gameObject.layer = layer;
                        t.gameObject.hideFlags = HideFlags.HideAndDontSave;
                    }
                    var bounds = ModelStage.Bounds(model);
                    model.transform.position += pivot.position - bounds.center;

                    if (styled)
                        foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
                        {
                            var own = renderer.sharedMaterials;
                            var swapped = new Material[own.Length];
                            for (var m = 0; m < own.Length; m++)
                            {
                                swapped[m] = ModelStage.StyledCopy(effects, own[m]);
                                if (swapped[m] != null) copies.Add(swapped[m]);
                            }
                            renderer.sharedMaterials = swapped;
                        }

                    var cameraObject = new GameObject("Camera", typeof(Camera), typeof(UniversalAdditionalCameraData))
                        { hideFlags = HideFlags.HideAndDontSave };
                    cameraObject.transform.SetParent(root.transform, false);
                    var cam = cameraObject.GetComponent<Camera>();
                    ConfigureBinCamera(cam, layer, playField, picture); // the same camera settings as every model picture
                    cam.enabled = false; // drawn once, by hand

                    // The levels' view direction, aimed at the model's middle; the size from its corners as seen.
                    var box = ModelStage.Bounds(model);
                    var radius = box.extents.magnitude;
                    var distance = radius * 4f + 1f;
                    cam.transform.position = box.center + playField.ItemViewDirection.normalized * distance;
                    cam.transform.LookAt(box.center);
                    cam.nearClipPlane = 0.01f;
                    cam.farClipPlane = distance + radius * 4f;
                    float halfHeight = 0f, halfWidth = 0f;
                    for (var corner = 0; corner < 8; corner++)
                    {
                        var world = box.center + Vector3.Scale(box.extents,
                            new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f));
                        var seen = cam.transform.InverseTransformPoint(world);
                        halfHeight = Mathf.Max(halfHeight, Mathf.Abs(seen.y));
                        halfWidth = Mathf.Max(halfWidth, Mathf.Abs(seen.x));
                    }
                    cam.orthographicSize = Mathf.Max(0.01f, Mathf.Max(halfHeight, halfWidth) * ItemPictureMargin);
                    cam.Render();

                    var resolved = RenderTexture.GetTemporary(size, size, 0, RenderTextureFormat.ARGB32);
                    Graphics.Blit(picture, resolved);
                    var previous = RenderTexture.active;
                    RenderTexture.active = resolved;
                    var image = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    image.ReadPixels(new Rect(0, 0, size, size), 0, 0);
                    RenderTexture.active = previous;
                    RenderTexture.ReleaseTemporary(resolved);
                    var solid = Unpremultiply(image);
                    System.IO.File.WriteAllBytes(path, image.EncodeToPNG());
                    Object.DestroyImmediate(image);
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    var widened = FullSpriteRect(path);

                    cam.targetTexture = null;
                    Object.DestroyImmediate(cameraObject);
                    Object.DestroyImmediate(pivot.gameObject);
                    done.Add($"{item.Id} ({solid * 100f:0}%{(widened ? ", sprite rect widened" : "")})");
                }
            }
            finally
            {
                Shader.SetGlobalFloat(scaleId, oldScale);
                foreach (var copy in copies)
                    if (copy != null) Object.DestroyImmediate(copy);
                Object.DestroyImmediate(root);
                picture.Release();
                Object.DestroyImmediate(picture);
            }
            return $"{done.Count} pictures: " + string.Join(", ", done);
        }

        /// The item pictures are imported as "Multiple" sprites whose one rectangle was cut to the old Blender render's
        /// visible part; a new picture framed differently was sliced by it (the developer, 23 Nov 2026: "Some of the item
        /// look like it's been badly cropped"). This sets every sprite rectangle of the texture to the whole picture,
        /// keeping each sprite's name and ID, so WasteItemData's Icon references stay. True if anything changed.
        public static bool FullSpriteRect(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return false;
            var factory = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            if (provider == null) return false;
            provider.InitSpriteEditorDataProvider();
            var size = provider.GetDataProvider<UnityEditor.U2D.Sprites.ITextureDataProvider>();
            if (size == null) return false;
            size.GetTextureActualWidthAndHeight(out var width, out var height);
            var whole = new Rect(0f, 0f, width, height);
            var rects = provider.GetSpriteRects();
            var changed = false;
            foreach (var r in rects)
            {
                if (r.rect == whole) continue;
                r.rect = whole;
                changed = true;
            }
            if (!changed) return false;
            provider.SetSpriteRects(rects);
            provider.Apply();
            importer.SaveAndReimport();
            return true;
        }

        // The camera draws on transparent black, so a half-covered edge pixel holds its colour times its coverage; a
        // sprite wants the plain colour with the coverage as alpha. Returns the share of pixels that are not empty.
        internal static float Unpremultiply(Texture2D image)
        {
            var linear = PlayerSettings.colorSpace == ColorSpace.Linear; // the blend happened in linear light
            var pixels = image.GetPixels();
            var covered = 0;
            for (var i = 0; i < pixels.Length; i++)
            {
                var p = pixels[i];
                if (p.a <= 0.004f) { pixels[i] = new Color(0f, 0f, 0f, 0f); continue; }
                covered++;
                if (p.a >= 0.996f) continue;
                var c = linear ? p.linear : p;
                c = new Color(Mathf.Clamp01(c.r / p.a), Mathf.Clamp01(c.g / p.a), Mathf.Clamp01(c.b / p.a), 1f);
                if (linear) c = c.gamma;
                pixels[i] = new Color(c.r, c.g, c.b, p.a);
            }
            image.SetPixels(pixels);
            image.Apply();
            return covered / (float)Mathf.Max(1, pixels.Length);
        }

        // A saved render texture for one bin rig (prefix RT_MenuBin or RT_PlayBin); made once, resized if the settings
        // changed.
        static RenderTexture RigTexture(string prefix, WasteCategory category, Vector2Int size, int antiAliasing, bool mipmaps)
        {
            var path = $"{RenderTexturesFolder}/{prefix}_{category}.renderTexture";
            var texture = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            var samples = Mathf.Clamp(Mathf.ClosestPowerOfTwo(antiAliasing), 1, 8);
            if (texture != null && texture.width == size.x && texture.height == size.y && texture.antiAliasing == samples &&
                texture.useMipMap == mipmaps)
                return texture;

            if (texture == null)
            {
                texture = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32) { name = $"{prefix}_{category}" };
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

        internal static void ConfigureTexture(RenderTexture texture, int samples, bool mipmaps)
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
