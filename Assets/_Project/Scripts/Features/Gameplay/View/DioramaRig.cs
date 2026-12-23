using System.Collections.Generic;
using Recreo.Data;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// One 3D diorama background (D66, 8 Nov 2026), saved in the scene like a ModelRig: the Blender scene (an FBX
    /// instance on the Diorama3D layer), its own camera drawing into a saved RenderTexture, its sun and a Volume with
    /// its bloom and colour grading. A RawImage in the UI shows the texture through Recreo/UI/DioramaView (tilt-shift and
    /// softening). Made by Recreo → Tools → Rebuild diorama rigs (open scene).
    ///
    /// The camera is switched off and drawn by hand: in Play, Refresh Per Second times a second (DioramaConfig, the
    /// preset of the player's graphics quality), so between draws the background costs no more than a picture. In Edit Mode it is drawn once
    /// when the scene opens (as ModelRig does), so the menu shows its real background without pressing Play. A diorama
    /// that is switched off in the config hides its picture and shows the scene's fallback objects instead.
    ///
    /// Draws To Screen (D71 phase B2, 21 Nov 2026; the main menu): no picture at all. The camera is the scene's base
    /// camera and draws the diorama straight to the screen every frame, in Edit Mode too, with the UI's camera stacked
    /// on top (Main Camera, an Overlay camera). The tilt-shift is the town Volume's Depth of Field, and the four menu
    /// screens' blur and wash are a second Volume (Calm Volume) whose weight follows Calm. With dioramas switched off
    /// the camera draws nothing (culling mask 0) but still runs, because the UI camera needs a base camera to draw on.
    [ExecuteAlways]
    public class DioramaRig : MonoBehaviour
    {
        static readonly int FocusCenterId = Shader.PropertyToID("_FocusCenter");
        static readonly int FocusBandId = Shader.PropertyToID("_FocusBand");
        static readonly int FocusFalloffId = Shader.PropertyToID("_FocusFalloff");
        static readonly int BlurId = Shader.PropertyToID("_BlurMax");
        static readonly int BlurMinId = Shader.PropertyToID("_BlurMin");
        static readonly int WashId = Shader.PropertyToID("_Wash");
        static readonly int WashColorId = Shader.PropertyToID("_WashColor");
        static readonly int SaturationId = Shader.PropertyToID("_Saturation");
        static readonly int ContrastId = Shader.PropertyToID("_Contrast");
        static readonly int BrightnessId = Shader.PropertyToID("_Brightness");
        static readonly int SoftTintId = Shader.PropertyToID("_SoftTint");
        static readonly int SoftTintAmountId = Shader.PropertyToID("_SoftTintAmount");
        static readonly int HazeColorId = Shader.PropertyToID("_HazeColor");
        static readonly int HazeStartId = Shader.PropertyToID("_HazeStart");
        static readonly int HazeEndId = Shader.PropertyToID("_HazeEnd");
        static readonly int HazeStrengthId = Shader.PropertyToID("_HazeStrength");

        [Tooltip("The shared diorama settings (Recreo → Configuration → Visual Effects).")]
        [SerializeField] DioramaConfig config;
        [Tooltip("Draws the diorama into the texture (Diorama3D layer only, the diorama renderer, post-processing on). Kept switched off: this rig draws it.")]
        [SerializeField] Camera dioramaCamera;
        [Tooltip("The diorama's sun (a directional light on the Diorama3D layer).")]
        [SerializeField] Light sun;
        [Tooltip("The diorama's bloom and colour grading (a Volume on the Diorama3D layer).")]
        [SerializeField] Volume volume;
        [Tooltip("The saved texture the camera draws into (Art/RenderTextures/RT_Diorama_<Name>).")]
        [SerializeField] RenderTexture texture;
        [Tooltip("The UI picture that shows it (a RawImage with M_DioramaView).")]
        [SerializeField] RawImage view;
        [Tooltip("Shown only when dioramas are off (e.g. the main menu's flat Ground strip).")]
        [SerializeField] GameObject[] fallbackOnly;
        [Tooltip("This diorama's name in the config's fog list (Menu, Campus, Kitchen, GotongRoyong).")]
        [SerializeField] string dioramaName;
        [Tooltip("Menu screens only (D69): the CinemachineBrain on the camera, which places it at the screen's shot and flies it between shots. The rig updates it every frame (Manual Update), then draws. Empty in the levels.")]
        [SerializeField] CinemachineBrain brain;
        [Tooltip("This rig's DioramaMotion; with a brain, its tiny camera sway is added after the brain has placed the camera.")]
        [SerializeField] DioramaMotion motion;
        [Tooltip("D71 B2 (the main menu): the camera draws the diorama straight to the screen every frame as the scene's base camera, with the UI's camera stacked on top; no texture and no picture. Off: it draws into the texture a few times a second for a RawImage (the levels until B3).")]
        [SerializeField] bool drawsToScreen;
        [Tooltip("Draws To Screen only: the Volume whose weight follows Calm, i.e. the blur and wash behind the Recycling Guide, Achievements, Leaderboard and Settings (Art/PostProcessing/DioramaCalm_Menu). Its weight is saved at 0.")]
        [SerializeField] Volume calmVolume;

        static readonly int InkWidthId = Shader.PropertyToID("_OutlineWidth");
        static readonly int PictureId = Shader.PropertyToID("_BaseMap");
        static readonly int PictureTilingId = Shader.PropertyToID("_BaseMap_ST");
        static readonly int ShadowStrengthId = Shader.PropertyToID("_ShadowStrength");
        // D111: global uniforms for the Illustrated Comic / Sketchbook Ink pass in Diorama.shader (SRP Batcher safe).
        static readonly int DioWarmSunId = Shader.PropertyToID("_DioWarmSun");
        static readonly int DioCoolShadowId = Shader.PropertyToID("_DioCoolShadow");
        static readonly int DioCloudParamsId = Shader.PropertyToID("_DioCloudParams");
        static readonly int DioStyleParamsId = Shader.PropertyToID("_DioStyleParams");
        static readonly int DioComicParamsId = Shader.PropertyToID("_DioComicParams");
        // D113: the Painted Cartoon style's own values.
        static readonly int DioPaintSunId = Shader.PropertyToID("_DioPaintSun");
        static readonly int DioPaintShadowId = Shader.PropertyToID("_DioPaintShadow");
        static readonly int DioPaintParamsId = Shader.PropertyToID("_DioPaintParams");
        static readonly int DioGroundYId = Shader.PropertyToID("_DioGroundY");

        float untilNext;
        Material viewMaterial;
        bool shownApplied;
        bool shown;
        int presetApplied = -1; // bloom, shadows and grass as bits, so a Configuration change applies at once
        int lookApplied;        // the look's Key when last applied (0 = not yet)
        int styleApplied;       // D111: DioramaConfig.StylisedKey when last applied (0 = not yet)
        Renderer[] renderers;
        MaterialPropertyBlock lookBlock;
        RenderTexture liveTexture; // Play only: the picture at the preset's resolution, when it differs from the saved one
        int townMask;              // Draws To Screen: the camera's saved culling mask (the Diorama3D layer), put back when shown

        public RenderTexture Texture => texture;
        public RawImage View => view;
        /// The camera that draws this diorama (the tutorial's practice room projects its door with it, D81).
        public Camera Camera => dioramaCamera;
        public bool DrawsToScreen => drawsToScreen;

        void OnEnable()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.EditorApplication.delayCall += RenderOnceInEditor;
                UnityEditor.EditorApplication.update += RedrawIfReleased;
            }
#endif
            untilNext = 0f;
            if (dioramaCamera != null)
            {
                if (drawsToScreen) { if (dioramaCamera.cullingMask != 0) townMask = dioramaCamera.cullingMask; }
                // The camera is saved switched off (the tool does it); this only guards a rig edited by hand.
                else if (Application.isPlaying) dioramaCamera.enabled = false;
            }
            if (motion != null) motion.CameraFollowsBrain = brain != null;
        }

        int TownMask => townMask != 0 ? townMask : 1 << LayerMask.NameToLayer("Diorama3D");

        // Menu screens (D69): the brain places the camera at the live shot (or between two during a move), then the
        // motion adds its sway. Once a frame, before drawing.
        void PlaceCamera()
        {
            if (brain == null) return;
            // At most 1/30 s a frame (like the menu's fades): a slow frame (a screen building its list) then slows the
            // flight a little instead of making the camera jump ahead.
            brain.ManualUpdate(Time.frameCount, Mathf.Min(Time.unscaledDeltaTime, 1f / 30f));
            if (motion != null) motion.SwayCamera();
        }

        /// True while the camera flies between two menu screens' shots (D69): the diorama is then drawn every frame.
        public bool Moving => brain != null && brain.IsBlending;

        /// D69: 0 = the picture as on the main menu; 1 = blurred and washed light behind a menu screen's text
        /// (DioramaConfig → Screen Blur, Screen Wash). Set by MenuCameraMoves, which fades it with the screen's buttons.
        public float Calm { get; set; }

        void OnDisable()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.update -= RedrawIfReleased;
#endif
            ReleaseLiveTexture();
        }

#if UNITY_EDITOR
        // Saving assets releases a saved render texture, which empties its picture; in Edit Mode the rig then draws it
        // again (a cheap check each Editor tick), so the scene never shows a black background while you work.
        // It also redraws when the look is changed in the Configuration window, so Edit Mode shows the new fog or sun at once.
        void RedrawIfReleased()
        {
            if (this == null || Application.isPlaying) return;
            // Draws To Screen: the camera draws itself in the Game view; only a Configuration change of the look is applied.
            if (drawsToScreen) { if (LookChanged()) ApplyLook(); return; }
            if (texture == null) return;
            if (texture.IsCreated() && !LookChanged()) return;
            RenderOnceInEditor();
        }

        // As ModelRig: only when the render pipeline is running (drawing during a script reload breaks URP).
        void RenderOnceInEditor()
        {
            if (this == null || Application.isPlaying || dioramaCamera == null) return;
            if (drawsToScreen) { ApplyLook(); return; }
            if (texture == null) return;
            if (RenderPipelineManager.currentPipeline == null) return;
            // No brain update here: the tool saves the camera at the scene's own shot, and moving it from code would
            // mark the scene as changed every time it opens (seen 14 Nov 2026).
            ApplyLook();
            RenderNow();
        }
#endif

        void Update()
        {
            if (!Application.isPlaying || config == null || dioramaCamera == null) return;

            ApplyShown(config.Dioramas);
            if (!shown) return;

            ApplyPreset(config.Current);
            if (drawsToScreen) ApplyCalm(); else ApplyView();
            ApplyLook();
            PlaceCamera();
            if (drawsToScreen) return; // the camera draws itself, every frame

            // While the game is stopped (pause menu, skill check) nothing in the room moves, so it is drawn a tenth as
            // often: enough to catch a changed setting or a phone that lost its textures. During a camera move it is
            // drawn every frame, so the flight is smooth.
            untilNext -= Time.unscaledDeltaTime * (Time.timeScale > 0f ? 1f : 0.1f);
            if (untilNext > 0f && !Moving) return;
            untilNext = 1f / config.RefreshFor(dioramaName, config.Current);
            RenderNow();
        }

        /// Draws the diorama now (also used when the scene has just changed a lot, e.g. a new level).
        public void RenderNow()
        {
            if (drawsToScreen || dioramaCamera == null || texture == null) return;
            ApplyStylisedGlobals();
            // URP only gives a camera the lights whose culling mask shares its layers, so this camera's main light is the
            // diorama's Sun (Diorama3D) and the item and bin cameras keep their key light (Models3D). Checked 8 Nov 2026:
            // drawing with the scene's sun set to the key light gave the same picture, pixel for pixel.
            dioramaCamera.Render();
        }

        /// Applies the config's on/off at once (a level that has just switched this rig on) and, when shown, draws the
        /// picture now so the previous level's never flashes. Returns whether the diorama is shown.
        public bool ShowNow()
        {
            if (config == null) return false;
            shownApplied = false;
            ApplyShown(config.Dioramas);
            if (shown && dioramaCamera != null)
            {
                ApplyPreset(config.Current);
                ApplyLook();
                PlaceCamera();
                RenderNow();
                untilNext = 1f / config.RefreshFor(dioramaName, config.Current);
            }
            return shown;
        }

        void ApplyShown(bool on)
        {
            if (shownApplied && on == shown) return;
            shownApplied = true;
            shown = on;
            if (view != null) view.gameObject.SetActive(on);
            if (drawsToScreen && dioramaCamera != null)
            {
                // Off: the camera keeps running (the UI camera is stacked on it) but draws only its clear colour, under
                // the fallbacks (the flat Background, the Ground strip, the UI bins).
                dioramaCamera.cullingMask = on ? TownMask : 0;
                if (volume != null) volume.enabled = on;
                if (calmVolume != null) calmVolume.enabled = on;
            }
            if (fallbackOnly != null)
                foreach (var go in fallbackOnly)
                    if (go != null) go.SetActive(!on);
            if (on) untilNext = 0f;
        }

        void ApplyPreset(DioramaPreset preset)
        {
            if (!drawsToScreen) ApplyResolution(preset); // on screen, the screen sets the size
            var key = (preset.Bloom ? 1 : 0) | (preset.Shadows ? 2 : 0) | (preset.Grass ? 4 : 0) | (preset.TiltShift ? 8 : 0);
            if (key == presetApplied) return;
            presetApplied = key;

            var data = dioramaCamera.GetUniversalAdditionalCameraData();
            data.renderShadows = preset.Shadows;
            data.renderPostProcessing = true; // colour grading stays; only bloom follows the preset
            if (sun != null) sun.shadows = preset.Shadows ? LightShadows.Hard : LightShadows.None;
            // volume.profile makes this Volume's own copy in Play, so the saved profile asset is never changed.
            if (volume != null && volume.profile != null && volume.profile.TryGet(out Bloom bloom)) bloom.active = preset.Bloom;
            if (volume != null && volume.profile != null && volume.profile.TryGet(out DepthOfField tilt)) tilt.active = preset.TiltShift;
            // The grass is its own mesh on the DIO_Grass material (Blender's export joins it into Static_Grass).
            foreach (var r in Renderers())
                if (r != null && r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("DIO_Grass")) r.enabled = preset.Grass;
        }

        // Play only: when the preset asks for another size or anti-aliasing than the saved texture, the camera draws into
        // a texture made for it (released when the rig is switched off). Edit Mode keeps the saved one.
        void ApplyResolution(DioramaPreset preset)
        {
            var current = liveTexture != null ? liveTexture : texture;
            if (current == null) return;
            var height = preset.HeightFor(Screen.height);
            var width = DioramaPreset.WidthOf(height);
            if (current.height == height && current.width == width && current.antiAliasing == preset.AntiAliasing) return;
            ReleaseLiveTexture();
            if (texture.height == height && texture.width == width && texture.antiAliasing == preset.AntiAliasing) return;
            liveTexture = new RenderTexture(width, height, 24, texture.format)
            {
                name = texture.name + " (live)",
                antiAliasing = preset.AntiAliasing,
                useMipMap = true,
                autoGenerateMips = true,
                filterMode = texture.filterMode,
                wrapMode = texture.wrapMode
            };
            liveTexture.Create();
            dioramaCamera.targetTexture = liveTexture;
            if (view != null) view.texture = liveTexture;
            untilNext = 0f;
        }

        void ReleaseLiveTexture()
        {
            if (liveTexture == null) return;
            if (dioramaCamera != null) dioramaCamera.targetTexture = texture;
            if (view != null) view.texture = texture;
            liveTexture.Release();
            Destroy(liveTexture);
            liveTexture = null;
        }

        Renderer[] Renderers()
        {
            if (renderers == null) renderers = GetComponentsInChildren<Renderer>(true);
            return renderers;
        }

        bool LookChanged()
        {
            var look = config != null ? config.LookFor(dioramaName) : null;
            var styleChanged = config != null && config.StylisedKey != styleApplied;
            return styleChanged || (look != null && look.Key != lookApplied);
        }

        // D111: pushes DioramaConfig's stylised environment settings as global shader uniforms (SRP Batcher safe).
        // Outdoor dioramas (Menu, Campus, GotongRoyong, SkyIsland) get drifting cloud shadows; indoor ones (Kitchen, Practice) get 0.
        void ApplyStylisedGlobals()
        {
            if (config == null) return;
            styleApplied = config.StylisedKey;
            var warm = config.WarmSunTint;
            var cool = config.CoolShadowTint;
            var reduced = Application.isPlaying && Common.UiTween.Reduced;
            var cloudSpeed = reduced ? 0f : config.CloudShadowSpeed;
            Shader.SetGlobalVector(DioWarmSunId, new Vector4(warm.r, warm.g, warm.b, config.WarmSunStrength));
            Shader.SetGlobalVector(DioCoolShadowId, new Vector4(cool.r, cool.g, cool.b, config.CoolShadowStrength));
            Shader.SetGlobalVector(DioCloudParamsId, new Vector4(
                config.CloudShadowFor(dioramaName),
                config.CloudShadowScale,
                cloudSpeed,
                config.GroundBounceAO));
            Shader.SetGlobalVector(DioStyleParamsId, new Vector4(
                config.PaperGrain,
                config.ColoredInk,
                config.StyleIndex == 2 ? config.PaintedOutlineBoost : config.OutlineBoost,
                config.StyleIndex));
            // Colours are picked in sRGB and the project renders in linear, so they are converted here.
            Shader.SetGlobalVector(DioPaintSunId, config.PaintedSunColour.linear * config.PaintedSunBrightness);
            var shade = config.PaintedShadowColour.linear;
            Shader.SetGlobalVector(DioPaintShadowId, new Vector4(shade.r, shade.g, shade.b, config.PaintedShadowStrengthFor(dioramaName)));
            Shader.SetGlobalVector(DioPaintParamsId, new Vector4(
                config.BrushStrength, config.BrushSize, config.ShadowWobble, config.DriftingShadeFor(dioramaName)));
            Shader.SetGlobalVector(DioComicParamsId, new Vector4(
                config.HatchStrength,
                config.HatchSpacing,
                config.HalftoneMix,
                config.ShadowCrispness));
            Shader.SetGlobalFloat(DioGroundYId, transform.position.y);
        }

        // The config's look for this diorama: fog, shadow strength and ink width on every renderer through a property
        // block (so the saved materials keep their own values; renderers saved without ink, the grass, stay without),
        // the sun, the camera's clear colour (which shows past the far plane), and in Play the bloom and grading on the
        // Volume's own copy of its profile. A picture panel (an object named Photo_* in Blender, on DIO_Photo) shows
        // only when the look has a picture, cropped to fill the panel without stretching (10 Nov 2026).
        void ApplyLook()
        {
            ApplyStylisedGlobals();
            var look = config != null ? config.LookFor(dioramaName) : null;
            if (look == null || look.Key == lookApplied) return;
            lookApplied = look.Key;
            if (lookBlock == null) lookBlock = new MaterialPropertyBlock();
            foreach (var r in Renderers())
            {
                if (r == null) continue;
                // In Play every object shares one copy of its material per rig, so the SRP Batcher can draw them
                // together (22 Dec 2026: a property block on each object made about 300 separate draws).
                if (Application.isPlaying && !r.name.StartsWith("Photo_"))
                {
                    ShareLook(r, look);
                    continue;
                }
                r.GetPropertyBlock(lookBlock);
                lookBlock.SetColor(HazeColorId, look.FogColor);
                lookBlock.SetFloat(HazeStartId, look.FogStart);
                lookBlock.SetFloat(HazeEndId, look.FogEnd);
                lookBlock.SetFloat(HazeStrengthId, look.FogStrength);
                lookBlock.SetFloat(ShadowStrengthId, look.ShadowStrength);
                var savedInk = r.sharedMaterial != null && r.sharedMaterial.HasProperty(InkWidthId) ? r.sharedMaterial.GetFloat(InkWidthId) : 0f;
                lookBlock.SetFloat(InkWidthId, savedInk > 0f ? look.InkWidth : 0f);
                if (r.name.StartsWith("Photo_"))
                {
                    r.enabled = look.Picture != null;
                    if (look.Picture != null)
                    {
                        // The panel hangs on a wall: its height is the world's up, its width whichever way it faces.
                        var size = r.bounds.size;
                        var frameAspect = Mathf.Max(size.x, size.z) / Mathf.Max(0.001f, size.y);
                        var imageAspect = (float)look.Picture.width / Mathf.Max(1, look.Picture.height);
                        lookBlock.SetTexture(PictureId, look.Picture);
                        lookBlock.SetVector(PictureTilingId,
                            DioramaLook.PictureTiling(imageAspect, frameAspect, look.PictureZoom, look.PictureOffset));
                    }
                }
                r.SetPropertyBlock(lookBlock);
            }
            if (dioramaCamera != null) dioramaCamera.backgroundColor = look.FogColor;
            if (sun != null)
            {
                sun.intensity = look.SunIntensity;
                sun.color = look.SunColor;
                sun.transform.rotation = look.SunRotation;
            }
            if (!Application.isPlaying || volume == null || volume.profile == null) return;
            if (volume.profile.TryGet(out Bloom bloom)) { bloom.intensity.overrideState = true; bloom.intensity.value = look.BloomIntensity; }
            if (volume.profile.TryGet(out ColorAdjustments grading))
            {
                grading.postExposure.overrideState = true;
                grading.postExposure.value = look.Exposure;
                grading.saturation.overrideState = true;
                grading.saturation.value = look.Saturation;
            }
        }

        // The tilt-shift and softening values, read live from the config onto this picture's own material copy.
        void ApplyView()
        {
            if (view == null) return;
            if (viewMaterial == null)
            {
                if (view.material == null) return;
                viewMaterial = new Material(view.material) { name = view.material.name + " (live)" };
                view.material = viewMaterial;
            }
            viewMaterial.SetFloat(FocusCenterId, config.FocusCenter);
            viewMaterial.SetFloat(FocusBandId, config.FocusBand);
            viewMaterial.SetFloat(FocusFalloffId, config.FocusFalloff);
            viewMaterial.SetFloat(BlurId, config.Current.TiltShift ? config.Blur : 0f);
            viewMaterial.SetFloat(BlurMinId, config.ScreenBlur * Calm);
            viewMaterial.SetFloat(SaturationId, config.Saturation);
            viewMaterial.SetFloat(ContrastId, config.Contrast);
            viewMaterial.SetFloat(BrightnessId, config.Brightness);
            viewMaterial.SetFloat(WashId, config.ScreenWash * Calm);
            viewMaterial.SetColor(WashColorId, config.ScreenWashColour);
            viewMaterial.SetColor(SoftTintId, config.SoftTint);
            viewMaterial.SetFloat(SoftTintAmountId, config.SoftTintAmount);
        }

        // Draws To Screen: the four menu screens' blur and wash fade in with Calm (0 on the main menu).
        void ApplyCalm()
        {
            if (calmVolume != null) calmVolume.weight = Mathf.Clamp01(Calm);
        }

#if UNITY_EDITOR
        /// Editor (Recreo → Tools → Menu screens → Preview): shows a screen's blur and wash in Edit Mode.
        public void PreviewCalm(float calm)
        {
            Calm = calm;
            if (calmVolume == null) return;
            UnityEditor.Undo.RecordObject(calmVolume, "Preview menu screen");
            calmVolume.weight = Mathf.Clamp01(calm);
        }
#endif

        /// Draws the diorama alone (no UI) into a texture, e.g. to save it as a picture (Recreo → Tools → Save diorama
        /// pictures). With Draws To Screen the UI cameras stacked on this one are left out for that one draw.
        public void RenderPictureInto(RenderTexture target)
        {
            if (dioramaCamera == null || target == null) return;
            var data = dioramaCamera.GetUniversalAdditionalCameraData();
            var stacked = data.cameraStack != null ? new System.Collections.Generic.List<Camera>(data.cameraStack) : null;
            data.cameraStack?.Clear();
            var saved = dioramaCamera.targetTexture;
            dioramaCamera.targetTexture = target;
            dioramaCamera.Render();
            dioramaCamera.targetTexture = saved;
            if (stacked != null) data.cameraStack.AddRange(stacked);
        }

        // The rig's own copies of the saved materials (Play only), so the assets keep their values. Whether an object has
        // ink follows its first material, as with the property block. Made once; a changed look only updates the values.
        readonly Dictionary<(Material source, bool ink), Material> lookMaterials = new();
        readonly Dictionary<Renderer, Material[]> savedMaterials = new();

        void ShareLook(Renderer r, DioramaLook look)
        {
            if (!savedMaterials.TryGetValue(r, out var saved)) savedMaterials[r] = saved = r.sharedMaterials;
            if (saved.Length == 0) return;
            var ink = saved[0] != null && saved[0].HasProperty(InkWidthId) && saved[0].GetFloat(InkWidthId) > 0f;
            var shared = new Material[saved.Length];
            for (var i = 0; i < saved.Length; i++)
            {
                if (saved[i] == null) continue;
                if (!lookMaterials.TryGetValue((saved[i], ink), out var copy))
                    lookMaterials[(saved[i], ink)] = copy = new Material(saved[i]) { name = saved[i].name };
                copy.SetColor(HazeColorId, look.FogColor);
                copy.SetFloat(HazeStartId, look.FogStart);
                copy.SetFloat(HazeEndId, look.FogEnd);
                copy.SetFloat(HazeStrengthId, look.FogStrength);
                copy.SetFloat(ShadowStrengthId, look.ShadowStrength);
                copy.SetFloat(InkWidthId, ink ? look.InkWidth : 0f);
                shared[i] = copy;
            }
            r.sharedMaterials = shared;
        }

        void OnDestroy()
        {
            foreach (var copy in lookMaterials.Values)
                if (copy != null) Destroy(copy);
            lookMaterials.Clear();
            if (viewMaterial != null) Destroy(viewMaterial);
            ReleaseLiveTexture();
        }
    }
}
