using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Recreo.Data
{
    /// How often a diorama is drawn and which effects it uses (D66). One for PC, a lighter one for Web and Android.
    [Serializable]
    public class DioramaPreset
    {
        [Tooltip("How many times a second the diorama is drawn again (its gentle motion). Between draws it is one still picture, so this is the main cost.")]
        [SerializeField, Range(1f, 30f)] float refreshPerSecond = 10f;
        [Tooltip("Bloom: lamps, lanterns and lit windows glow.")]
        [SerializeField] bool bloom = true;
        [Tooltip("Real-time shadows from the diorama's sun.")]
        [SerializeField] bool shadows = true;
        [Tooltip("The picture's height in pixels (its width is 16:9). Higher = sharper but each draw costs more. 1080 matches a Full HD screen.")]
        [SerializeField, Range(360, 2160)] int resolution = 1080;
        [Tooltip("Anti-aliasing samples (1, 2, 4 or 8): smoother edges, more cost.")]
        [SerializeField, Range(1, 8)] int antiAliasing = 4;
        [Tooltip("The grass tufts on the lawns (a few thousand thin blades).")]
        [SerializeField] bool grass = true;

        public DioramaPreset() { }
        public DioramaPreset(float refreshPerSecond, bool bloom, bool shadows, int resolution, int antiAliasing, bool grass)
        {
            this.refreshPerSecond = refreshPerSecond;
            this.bloom = bloom;
            this.shadows = shadows;
            this.resolution = resolution;
            this.antiAliasing = antiAliasing;
            this.grass = grass;
        }

        public float RefreshPerSecond => Mathf.Max(1f, refreshPerSecond);
        public bool Bloom => bloom;
        public bool Shadows => shadows;
        public int Resolution => Mathf.Clamp(resolution, 360, 2160);
        public int Width => Mathf.RoundToInt(Resolution * 16f / 9f);
        /// Rounded down to what a render texture accepts: 1, 2, 4 or 8.
        public int AntiAliasing => antiAliasing >= 8 ? 8 : antiAliasing >= 4 ? 4 : antiAliasing >= 2 ? 2 : 1;
        public bool Grass => grass;
    }

    /// One diorama's look, tuned in the Sandbox (Visual Effects): its fog (colours fade towards the fog colour with
    /// distance, so the far scene melts into the sky: the "render distance"), its sun, its glow and colour, and its
    /// ink and shadows. Applied by its DioramaRig; the saved materials, light and Volume profile keep their values.
    [Serializable]
    public class DioramaLook
    {
        [Tooltip("The diorama it belongs to (Menu, Campus, Kitchen, GotongRoyong).")]
        [SerializeField] string diorama;

        [Header("Fog")]
        [Tooltip("Off: no fog at all; everything stays at full colour however far.")]
        [FormerlySerializedAs("on")]
        [SerializeField] bool fog = true;
        [Tooltip("The colour the distance fades to (near the sky's colour at the horizon).")]
        [FormerlySerializedAs("color")]
        [SerializeField] Color fogColor = new(0.74f, 0.84f, 0.93f, 1f);
        [Tooltip("Distance from the camera, in metres, where the fog begins.")]
        [FormerlySerializedAs("start")]
        [SerializeField, Min(0f)] float fogStart = 30f;
        [Tooltip("Distance where the fog is at its strongest. Smaller = a shorter view.")]
        [FormerlySerializedAs("end")]
        [SerializeField, Min(1f)] float fogEnd = 110f;
        [Tooltip("How much of the colour the fog replaces at its strongest (1 = the far scene disappears into the fog colour).")]
        [FormerlySerializedAs("strength")]
        [SerializeField, Range(0f, 1f)] float fogStrength = 0.75f;

        [Header("Sun")]
        [SerializeField, Range(0f, 3f)] float sunIntensity = 1.2f;
        [SerializeField] Color sunColor = new(1f, 0.95f, 0.86f, 1f);
        [Tooltip("How high the sun is, in degrees (90 = straight down; low = long shadows).")]
        [SerializeField, Range(5f, 90f)] float sunHeight = 42f;
        [Tooltip("Where the sun comes from, in degrees around the scene.")]
        [SerializeField, Range(-180f, 180f)] float sunDirection = -38f;
        [Tooltip("How dark the shadows are (0 = none).")]
        [SerializeField, Range(0f, 1f)] float shadowStrength = 0.55f;

        [Header("Glow and colour")]
        [Tooltip("Bloom strength: how much lamps, lanterns and lit windows glow (when the preset has bloom).")]
        [SerializeField, Range(0f, 3f)] float bloomIntensity = 0.8f;
        [Tooltip("Overall brightness, in stops (0 = as drawn).")]
        [SerializeField, Range(-2f, 2f)] float exposure = 0.1f;
        [Tooltip("Colour strength in the diorama's own grading (-100 grey, 0 as drawn, 100 vivid).")]
        [SerializeField, Range(-100f, 100f)] float saturation = 10f;
        [Tooltip("The ink outline's width in pixels (0 = no outlines).")]
        [SerializeField, Range(0f, 4f)] float inkWidth = 1.2f;

        [Header("Picture in the frame")]
        [Tooltip("An image for the diorama's picture frame (the kitchen has one). Drag an image here, or drop a file on the box in the Sandbox. Empty = the painted landscape.")]
        [SerializeField] Texture2D picture;
        [Tooltip("1 = the image fills the frame, cropped to its shape. Higher zooms in.")]
        [SerializeField, Range(1f, 4f)] float pictureZoom = 1f;
        [Tooltip("Which part of a cropped image shows: -1 = left / bottom, 0 = the middle, 1 = right / top.")]
        [SerializeField] Vector2 pictureOffset = Vector2.zero;

        [Header("Drawn more often (a fast-moving part)")]
        [Tooltip("This diorama is drawn this many times as often as the preset's Refresh Per Second (at most 30 a second). 1 = as the preset. The kitchen uses 2 so its ceiling fan turns smoothly; each extra draw costs frame time, most of all on Web and Android.")]
        [SerializeField, Range(1f, 4f)] float refreshBoost = 1f;

        public DioramaLook() { }
        public DioramaLook(string diorama, float fogStart, float fogEnd, float fogStrength)
        {
            this.diorama = diorama;
            this.fogStart = fogStart;
            this.fogEnd = fogEnd;
            this.fogStrength = fogStrength;
        }

        public string Diorama => diorama;
        public bool Fog => fog;
        public Color FogColor => fogColor;
        public float FogStart => fogStart;
        public float FogEnd => Mathf.Max(fogStart + 1f, fogEnd);
        public float FogStrength => fog ? fogStrength : 0f;
        public float SunIntensity => sunIntensity;
        public Color SunColor => sunColor;
        public Quaternion SunRotation => Quaternion.Euler(sunHeight, sunDirection, 0f);
        public float ShadowStrength => shadowStrength;
        public float BloomIntensity => bloomIntensity;
        public float Exposure => exposure;
        public float Saturation => saturation;
        public float InkWidth => inkWidth;
        public Texture2D Picture => picture;
        public float PictureZoom => Mathf.Max(1f, pictureZoom);
        public Vector2 PictureOffset => new(Mathf.Clamp(pictureOffset.x, -1f, 1f), Mathf.Clamp(pictureOffset.y, -1f, 1f));
        public float RefreshBoost => Mathf.Clamp(refreshBoost, 1f, 4f);
        /// Changes whenever any value changes (the rig re-applies the look only then).
        public int Key => HashCode.Combine(HashCode.Combine(fog, fogColor, fogStart, fogEnd, fogStrength),
            HashCode.Combine(sunIntensity, sunColor, sunHeight, sunDirection, shadowStrength),
            HashCode.Combine(bloomIntensity, exposure, saturation, inkWidth),
            HashCode.Combine(picture != null ? picture.GetInstanceID() : 0, pictureZoom, pictureOffset));

        /// How an image is laid over a frame so it fills it without stretching (the part that doesn't fit is cropped):
        /// the texture's scale (x, y) and offset (z, w), as a material's tiling and offset. Aspects are width / height.
        public static Vector4 PictureTiling(float imageAspect, float frameAspect, float zoom, Vector2 offset)
        {
            imageAspect = Mathf.Max(0.01f, imageAspect);
            frameAspect = Mathf.Max(0.01f, frameAspect);
            var scale = imageAspect > frameAspect
                ? new Vector2(frameAspect / imageAspect, 1f)   // a wider image: its sides are cropped
                : new Vector2(1f, imageAspect / frameAspect);  // a taller image: its top and bottom are cropped
            scale /= Mathf.Max(1f, zoom);
            var free = Vector2.one - scale;                     // what is left over to slide in
            return new Vector4(scale.x, scale.y, free.x * 0.5f * (1f + Mathf.Clamp(offset.x, -1f, 1f)),
                free.y * 0.5f * (1f + Mathf.Clamp(offset.y, -1f, 1f)));
        }
    }

    /// The 3D diorama backgrounds (D66, 8 Nov 2026): small miniature scenes from Blender behind the main menu and the
    /// levels, each drawn by its own camera into a saved render texture (DioramaRig) and shown on a RawImage with a
    /// tilt-shift blur and softer colours (Recreo/UI/DioramaView). Everything here is read while the game runs
    /// (Recreo → Sandbox → Visual Effects). The scenes' own colours, haze and lighting are on their saved materials,
    /// Volume profiles and sun lights; this asset holds what is shared and what changes by platform.
    [CreateAssetMenu(menuName = "Recreo/Config/Dioramas")]
    public class DioramaConfig : ScriptableObject
    {
        [Header("Dioramas (D66)")]
        [Tooltip("Off: no diorama is drawn; the plain background (or the level's picture) shows instead.")]
        [SerializeField] bool dioramas = true;
        [Tooltip("On a PC (Windows, the Editor).")]
        [SerializeField] DioramaPreset pc = new(10f, true, true, 1440, 4, true);
        [Tooltip("In the browser (Web) and on Android: drawn less often, no bloom, no shadows, so play stays smooth.")]
        [SerializeField] DioramaPreset light = new(5f, false, false, 720, 2, true);
        [Tooltip("Editor only: use the Web/Android preset in Play Mode, to see how it looks there.")]
        [SerializeField] bool previewLightPreset;

        [Header("Motion")]
        [Tooltip("How far trees, plants and lanterns (objects named Sway_*) lean, in degrees. 0 = still.")]
        [SerializeField, Range(0f, 10f)] float swayDegrees = 2.5f;
        [Tooltip("Sway cycles per second.")]
        [SerializeField, Range(0f, 2f)] float swaySpeed = 0.35f;
        [Tooltip("How far clouds (objects named Drift_*) drift to each side, in metres.")]
        [SerializeField, Range(0f, 20f)] float driftMetres = 4f;
        [Tooltip("Drift cycles per second (very slow).")]
        [SerializeField, Range(0f, 0.5f)] float driftSpeed = 0.02f;
        [Tooltip("A tiny camera sway, in degrees, so the scene feels alive. 0 = still.")]
        [SerializeField, Range(0f, 2f)] float cameraSwayDegrees = 0.25f;
        [Tooltip("How fast fans turn (objects named Spin_*: the kitchen's ceiling fan), in turns per second. 0 = still. The background is drawn only a few times a second, so above about 1 the blades look jumpy.")]
        [SerializeField, Range(0f, 3f)] float fanSpeed = 0.5f;

        [Header("Tilt-shift and softening (on the picture)")]
        [Tooltip("Where the sharp band is, from the bottom (0) to the top (1) of the screen.")]
        [SerializeField, Range(0f, 1f)] float focusCenter = 0.42f;
        [Tooltip("Half the height of the sharp band.")]
        [SerializeField, Range(0f, 0.5f)] float focusBand = 0.28f;
        [Tooltip("How quickly the blur grows outside the band.")]
        [SerializeField, Range(0.01f, 1f)] float focusFalloff = 0.35f;
        [Tooltip("The strongest blur at the top and bottom edges (0 = no tilt-shift).")]
        [SerializeField, Range(0f, 5f)] float blur = 1.2f;
        [Tooltip("Colour strength of the background (1 = as drawn). Lower keeps the items and bins in front.")]
        [SerializeField, Range(0f, 2f)] float saturation = 1.05f;
        [SerializeField, Range(0f, 2f)] float contrast = 1.05f;
        [SerializeField, Range(0f, 2f)] float brightness = 0.97f;
        [SerializeField] Color softTint = new(0.93f, 0.96f, 1f, 1f);
        [SerializeField, Range(0f, 1f)] float softTintAmount = 0.04f;

        [Header("Each diorama's look (fog, sun, glow, colour, ink)")]
        [Tooltip("One entry per diorama: its fog (the render distance), sun, shadows, bloom, exposure, saturation and ink width.")]
        [FormerlySerializedAs("fog")]
        [SerializeField] List<DioramaLook> looks = new()
        {
            new DioramaLook("Menu", 30f, 110f, 0.75f),
            new DioramaLook("Campus", 35f, 140f, 0.7f),
            new DioramaLook("Kitchen", 14f, 70f, 0.55f),
            new DioramaLook("GotongRoyong", 35f, 140f, 0.7f),
        };

        public bool Dioramas => dioramas;
        public DioramaPreset Pc => pc;
        public DioramaPreset Light => light;
        public bool PreviewLightPreset => previewLightPreset;
        public float SwayDegrees => swayDegrees;
        public float SwaySpeed => swaySpeed;
        public float DriftMetres => driftMetres;
        public float DriftSpeed => driftSpeed;
        public float CameraSwayDegrees => cameraSwayDegrees;
        public float FanSpeed => fanSpeed;
        public float FocusCenter => focusCenter;
        public float FocusBand => focusBand;
        public float FocusFalloff => focusFalloff;
        public float Blur => blur;
        public float Saturation => saturation;
        public float Contrast => contrast;
        public float Brightness => brightness;
        public Color SoftTint => softTint;
        public float SoftTintAmount => softTintAmount;

        /// The preset for a platform: Web and Android get the light one; in the Editor, the light one only when
        /// Preview Light Preset is on.
        public DioramaPreset PresetFor(RuntimePlatform platform, bool inEditor)
        {
            if (inEditor) return previewLightPreset ? light : pc;
            return platform is RuntimePlatform.WebGLPlayer or RuntimePlatform.Android ? light : pc;
        }

        /// A diorama's look, or null if it has none (its saved materials, light and profile then apply as they are).
        public DioramaLook LookFor(string diorama) => looks?.Find(f => f != null && f.Diorama == diorama);

        /// The preset for this device.
        public DioramaPreset Current => PresetFor(Application.platform, Application.isEditor);

        /// The most draws a second any diorama gets, whatever its boost.
        public const float MaxRefreshPerSecond = 30f;

        /// How many times a second a diorama is drawn: the preset's rate times that diorama's Refresh Boost (10 Nov
        /// 2026: the kitchen's fan looked jumpy at 10 draws a second), never above MaxRefreshPerSecond.
        public float RefreshFor(string diorama, DioramaPreset preset)
        {
            var look = LookFor(diorama);
            return Mathf.Min(MaxRefreshPerSecond, preset.RefreshPerSecond * (look != null ? look.RefreshBoost : 1f));
        }
    }
}
