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
    /// The camera is switched off and drawn by hand: in Play, Refresh Per Second times a second (DioramaConfig, PC or
    /// Web/Android preset), so between draws the background costs no more than a picture. In Edit Mode it is drawn once
    /// when the scene opens (as ModelRig does), so the menu shows its real background without pressing Play. A diorama
    /// that is switched off in the config hides its picture and shows the scene's fallback objects instead.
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

        [Tooltip("The shared diorama settings (Recreo → Sandbox → Visual Effects).")]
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

        static readonly int InkWidthId = Shader.PropertyToID("_OutlineWidth");
        static readonly int PictureId = Shader.PropertyToID("_BaseMap");
        static readonly int PictureTilingId = Shader.PropertyToID("_BaseMap_ST");
        static readonly int ShadowStrengthId = Shader.PropertyToID("_ShadowStrength");

        float untilNext;
        Material viewMaterial;
        bool shownApplied;
        bool shown;
        int presetApplied = -1; // bloom, shadows and grass as bits, so a Sandbox change applies at once
        int lookApplied;        // the look's Key when last applied (0 = not yet)
        Renderer[] renderers;
        MaterialPropertyBlock lookBlock;
        RenderTexture liveTexture; // Play only: the picture at the preset's resolution, when it differs from the saved one

        public RenderTexture Texture => texture;
        public RawImage View => view;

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
            // The camera is saved switched off (the tool does it); this only guards a rig edited by hand.
            if (Application.isPlaying && dioramaCamera != null) dioramaCamera.enabled = false;
            if (motion != null) motion.CameraFollowsBrain = brain != null;
        }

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
        // It also redraws when the look is changed in the Sandbox, so Edit Mode shows the new fog or sun at once.
        void RedrawIfReleased()
        {
            if (this == null || Application.isPlaying || texture == null) return;
            if (texture.IsCreated() && !LookChanged()) return;
            RenderOnceInEditor();
        }

        // As ModelRig: only when the render pipeline is running (drawing during a script reload breaks URP).
        void RenderOnceInEditor()
        {
            if (this == null || Application.isPlaying || dioramaCamera == null || texture == null) return;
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
            ApplyView();
            ApplyLook();
            PlaceCamera();

            // Real time, so the background keeps its gentle life while the game is paused. During a camera move it is
            // drawn every frame, so the flight is smooth.
            untilNext -= Time.unscaledDeltaTime;
            if (untilNext > 0f && !Moving) return;
            untilNext = 1f / config.RefreshFor(dioramaName, config.Current);
            RenderNow();
        }

        /// Draws the diorama now (also used when the scene has just changed a lot, e.g. a new level).
        public void RenderNow()
        {
            if (dioramaCamera == null || texture == null) return;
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
            if (fallbackOnly != null)
                foreach (var go in fallbackOnly)
                    if (go != null) go.SetActive(!on);
            if (on) untilNext = 0f;
        }

        void ApplyPreset(DioramaPreset preset)
        {
            ApplyResolution(preset);
            var key = (preset.Bloom ? 1 : 0) | (preset.Shadows ? 2 : 0) | (preset.Grass ? 4 : 0);
            if (key == presetApplied) return;
            presetApplied = key;

            var data = dioramaCamera.GetUniversalAdditionalCameraData();
            data.renderShadows = preset.Shadows;
            data.renderPostProcessing = true; // colour grading stays; only bloom follows the preset
            if (sun != null) sun.shadows = preset.Shadows ? LightShadows.Hard : LightShadows.None;
            // volume.profile makes this Volume's own copy in Play, so the saved profile asset is never changed.
            if (volume != null && volume.profile != null && volume.profile.TryGet(out Bloom bloom)) bloom.active = preset.Bloom;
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
            if (current.height == preset.Resolution && current.width == preset.Width && current.antiAliasing == preset.AntiAliasing) return;
            ReleaseLiveTexture();
            if (texture.height == preset.Resolution && texture.width == preset.Width && texture.antiAliasing == preset.AntiAliasing) return;
            liveTexture = new RenderTexture(preset.Width, preset.Resolution, 24, texture.format)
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
            return look != null && look.Key != lookApplied;
        }

        // The config's look for this diorama: fog, shadow strength and ink width on every renderer through a property
        // block (so the saved materials keep their own values; renderers saved without ink, the grass, stay without),
        // the sun, the camera's clear colour (which shows past the far plane), and in Play the bloom and grading on the
        // Volume's own copy of its profile. A picture panel (an object named Photo_* in Blender, on DIO_Photo) shows
        // only when the look has a picture, cropped to fill the panel without stretching (10 Nov 2026).
        void ApplyLook()
        {
            var look = config != null ? config.LookFor(dioramaName) : null;
            if (look == null || look.Key == lookApplied) return;
            lookApplied = look.Key;
            if (lookBlock == null) lookBlock = new MaterialPropertyBlock();
            foreach (var r in Renderers())
            {
                if (r == null) continue;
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
            viewMaterial.SetFloat(BlurId, config.Blur);
            viewMaterial.SetFloat(BlurMinId, config.ScreenBlur * Calm);
            viewMaterial.SetFloat(SaturationId, config.Saturation);
            viewMaterial.SetFloat(ContrastId, config.Contrast);
            viewMaterial.SetFloat(BrightnessId, config.Brightness);
            viewMaterial.SetFloat(WashId, config.ScreenWash * Calm);
            viewMaterial.SetColor(WashColorId, config.ScreenWashColour);
            viewMaterial.SetColor(SoftTintId, config.SoftTint);
            viewMaterial.SetFloat(SoftTintAmountId, config.SoftTintAmount);
        }

        void OnDestroy()
        {
            if (viewMaterial != null) Destroy(viewMaterial);
            ReleaseLiveTexture();
        }
    }
}
