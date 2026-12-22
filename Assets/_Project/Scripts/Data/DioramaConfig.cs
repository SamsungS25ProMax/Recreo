using System;
using System.Collections.Generic;
using Recreo.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Recreo.Data
{
    /// D69: how a menu screen's title, buttons and text come in after a camera move.
    public enum MenuAppearStyle { Fade, FadeAndRise, FadeAndGrow }

    /// D69: the curve of that entrance. Smooth = ease out (fast, then slowing), Gentle = a softer ease out,
    /// Springy = a small overshoot past the place, then back.
    public enum MenuAppearEase { Smooth, Gentle, Springy }

    /// D113: which look the 3D environment is drawn in. ComicInk = D111 (hatched ink shadows). PaintedCartoon = one
    /// blue-violet shadow colour, warm sunlight and brush patches. Switching never changes the other look's values.
    public enum EnvironmentStyle { ComicInk, PaintedCartoon }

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
        [Tooltip("The tilt-shift blur at the top and bottom (the main menu's and town's Depth of Field).")]
        [SerializeField] bool tiltShift = true;

        public DioramaPreset() { }
        public DioramaPreset(float refreshPerSecond, bool bloom, bool shadows, int resolution, int antiAliasing, bool grass, bool tiltShift = true)
        {
            this.tiltShift = tiltShift;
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
        public int Width => WidthOf(Resolution);

        /// The height drawn on a screen this high: no larger than the screen shows, and 1080 on any smaller one, so that
        /// resizing the window does not remake the picture all the time.
        public int HeightFor(int screenHeight) => Mathf.Min(Resolution, Mathf.Max(1080, screenHeight));
        public static int WidthOf(int height) => Mathf.RoundToInt(height * 16f / 9f);
        /// Rounded down to what a render texture accepts: 1, 2, 4 or 8.
        public int AntiAliasing => antiAliasing >= 8 ? 8 : antiAliasing >= 4 ? 4 : antiAliasing >= 2 ? 2 : 1;
        public bool Grass => grass;
        public bool TiltShift => tiltShift;
    }

    /// One diorama's look, tuned in the Configuration window (Visual Effects): its fog (colours fade towards the fog colour with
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
        [Tooltip("An image for the diorama's picture frame (the kitchen has one). Drag an image here, or drop a file on the box in the Configuration window. Empty = the painted landscape.")]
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
    /// (Recreo → Configuration → Visual Effects). The scenes' own colours, haze and lighting are on their saved materials,
    /// Volume profiles and sun lights; this asset holds what is shared and what changes by platform.
    [CreateAssetMenu(menuName = "Recreo/Config/Dioramas")]
    public class DioramaConfig : ScriptableObject
    {
        [Header("Dioramas (D66)")]
        [Tooltip("Off: no diorama is drawn; the plain background (or the level's picture) shows instead.")]
        [SerializeField] bool dioramas = true;
        [Tooltip("Graphics quality High (D105): the full look.")]
        [SerializeField] DioramaPreset pc = new(10f, true, true, 1440, 4, true);
        [Tooltip("Graphics quality Medium: a phone, or a PC without a graphics card.")]
        [SerializeField] DioramaPreset medium = new(10f, true, true, 1080, 1, true);
        [Tooltip("Graphics quality Low: drawn less often, a smaller picture, no bloom, no shadows, no tilt-shift.")]
        [SerializeField] DioramaPreset light = new(5f, false, false, 720, 1, true, false);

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

        [Header("Handheld camera (D86: the walkable town and the tutorial's sky island)")]
        [Tooltip("On: the walking cameras wobble a little, as if held by hand (Cinemachine noise, the Handheld Normal Mild profile). Off, or with Reduce animations on: steady.")]
        [SerializeField] bool handheldCamera = true;
        [Tooltip("How much the walking cameras wobble (1 = the profile as made).")]
        [SerializeField, Range(0f, 3f)] float handheldAmplitude = 0.3f;   // 0.8 until 10 Dec 2026 (D106: it made the developer feel sick)
        [Tooltip("How fast they wobble (1 = the profile as made).")]
        [SerializeField, Range(0f, 3f)] float handheldFrequency = 0.5f;   // 0.6 until 10 Dec 2026 (D106)

        [Header("Menu camera moves (D69)")]
        [Tooltip("On: going from the main menu to Recycling Guide, Achievements, Leaderboard or Settings (and back) flies the camera through the town instead of fading to black. Off, or with Reduce animations on: the usual fade.")]
        [SerializeField] bool menuCameraMoves = true;
        [Tooltip("How long the camera takes to fly from one screen's spot to the next, in seconds (it eases in and out).")]
        [SerializeField, Range(0.3f, 3f)] float moveSeconds = 1.2f;
        [Tooltip("How long the screen's buttons and text take to fade out before the camera flies, in seconds.")]
        [FormerlySerializedAs("uiFadeSeconds")]
        [SerializeField, Range(0f, 1f)] float uiFadeOutSeconds = 0.25f;
        [Tooltip("Not used since D71 B2 (21 Nov 2026): the main menu draws its town directly, and the blur and wash behind Recycling Guide, Achievements, Leaderboard and Settings are the Volume profile DioramaCalm_Menu (shown below in the Configuration window). Before: how much the town behind their text was blurred (mip levels).")]
        [SerializeField, Range(0f, 5f)] float screenBlur = 2f;
        [Tooltip("Not used since D71 B2 (21 Nov 2026): see DioramaCalm_Menu (Color Adjustments). Before: how far the town behind those screens was washed towards Screen Wash Colour.")]
        [SerializeField, Range(0f, 0.8f)] float screenWash = 0.35f;
        [SerializeField] Color screenWashColour = new(0.96f, 0.95f, 0.92f, 1f);

        [Header("Menu screen entrance after a move (D69)")]
        [Tooltip("How the next screen's title, buttons and text come in once the camera has arrived. Fade: they fade in. Fade And Rise: they fade in while sliding up into place, one after another from the top (the lists' rows already come in this way). Fade And Grow: they fade in while growing to full size.")]
        [SerializeField] MenuAppearStyle appearStyle = MenuAppearStyle.FadeAndRise;
        [Tooltip("The curve. Smooth: fast, then gently slowing. Gentle: softer. Springy: a small overshoot past the place, then back.")]
        [SerializeField] MenuAppearEase appearEase = MenuAppearEase.Smooth;
        [Tooltip("How long each element takes to come in, in seconds.")]
        [SerializeField, Range(0.1f, 1.5f)] float appearSeconds = 0.5f;
        [Tooltip("The gap between one element and the next, from the top of the screen down, in seconds. 0 = all together.")]
        [SerializeField, Range(0f, 0.3f)] float appearStagger = 0.07f;
        [Tooltip("Fade And Rise: how far below its place each element starts (UI units; the screen is about 1080 high).")]
        [SerializeField, Range(0f, 120f)] float appearRise = 32f;
        [Tooltip("Fade And Grow: the size each element starts at (1 = full size).")]
        [SerializeField, Range(0.5f, 1f)] float appearGrowFrom = 0.92f;
        [Tooltip("A short wait after the screen opens before it comes in, in seconds. The entrance also waits for the screen's first (often slow) frames to pass.")]
        [SerializeField, Range(0f, 0.5f)] float appearDelay = 0.05f;

        [Header("Tilt-shift and softening (on the picture; the levels only since D71 B2: the main menu uses Depth of Field in DioramaPost_Menu)")]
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

        [Header("Stylised environment — Illustrated Comic Ink (D111)")]
        [Tooltip("Master switch for the Illustrated Comic / Sketchbook Ink 3D environment pass (crisp graphic cast shadows, ink cross-hatching / comic halftone dots inside shadows, bold ink outlines, warm sun vs cool violet shadow split, and subtle sketchbook paper tooth). Toggle off to compare with the original D66 look.")]
        [SerializeField] bool stylisedEnvironment = true;
        [Tooltip("Which look to use (D113). Comic Ink = the 18 Dec look, with its own values below. Painted Cartoon = one blue-violet shadow colour, warm sunlight, brush patches and clean ink. Switch back at any time: each keeps its own values.")]
        [SerializeField] EnvironmentStyle environmentStyle = EnvironmentStyle.ComicInk;
        [Tooltip("Warm sunlit highlight tint on lit comic surfaces.")]
        [SerializeField] Color warmSunTint = new(1.0f, 0.96f, 0.86f, 1f);
        [SerializeField, Range(0f, 0.85f)] float warmSunStrength = 0.38f;
        [Tooltip("Cool indigo-violet shadow tint applied to both cast shadows and shaded faces (replaces realistic dark grey shadows).")]
        [SerializeField] Color coolShadowTint = new(0.45f, 0.54f, 0.88f, 1f);
        [SerializeField, Range(0f, 0.85f)] float coolShadowStrength = 0.62f;
        [Tooltip("Strength of the sketchbook ink cross-hatching / halftone pattern inside cast shadows and shaded faces (0 = off; sunlit surfaces stay clean).")]
        [SerializeField, Range(0f, 0.85f)] float hatchStrength = 0.14f;
        [Tooltip("Pixel spacing between ink hatch lines or halftone dots at 1080p (smaller = denser hatching).")]
        [SerializeField, Range(5f, 18f)] float hatchSpacing = 11.0f;
        [Tooltip("0 = Sketchbook Ink Cross-Hatching, 1 = Comic Ben-Day Halftone Dots, values in between blend both (Spider-Verse hybrid).")]
        [SerializeField, Range(0f, 1f)] float halftoneMix = 0.0f;
        [Tooltip("How crisp and graphic cast shadow edges become (0 = realistic soft Unity shadow, 1 = sharp cutout comic shadow).")]
        [SerializeField, Range(0f, 1f)] float shadowCrispness = 0.92f;
        [Tooltip("Multiplier on diorama ink outline width for bolder comic contours (1 = original thin lines, 1.65 = bold comic ink).")]
        [SerializeField, Range(1f, 2.5f)] float outlineBoost = 1.65f;
        [Tooltip("How far ink outlines tint toward each object's own colour (0 = deep espresso-ink black, 1 = full coloured ink).")]
        [SerializeField, Range(0f, 1f)] float coloredInk = 0.45f;
        [Tooltip("Soft drifting outdoor cloud brightness wash (automatically 0 indoors in Kitchen and Practice).")]
        [SerializeField, Range(0f, 0.5f)] float cloudShadowStrength = 0.12f;
        [Tooltip("World scale of the drifting cloud patches (smaller = wider clouds).")]
        [SerializeField, Range(0.02f, 0.2f)] float cloudShadowScale = 0.055f;
        [Tooltip("Drift speed of the cloud patches (0 = still; paused when Reduce animations is on).")]
        [SerializeField, Range(0f, 1.5f)] float cloudShadowSpeed = 0.14f;
        [Tooltip("Grounded shading on downward-facing undersides (eaves, benches, tree canopies) and gentle upward lift.")]
        [SerializeField, Range(0f, 0.5f)] float groundBounceAO = 0.24f;
        [Tooltip("Whisper-light screen-anchored sketchbook paper tooth tying the 3D world to the cardboard UI (0 = off).")]
        [SerializeField, Range(0f, 0.1f)] float paperGrain = 0.022f;

        [Header("Painted Cartoon style (D113; used when Environment Style is Painted Cartoon)")]
        [Tooltip("The sunlight's colour, multiplied into every sunlit surface.")]
        [SerializeField] Color paintedSunColour = new(1f, 0.95f, 0.84f, 1f);
        [Tooltip("How bright the sunlight is (1 = the paint's own colour).")]
        [SerializeField, Range(0.5f, 2f)] float paintedSunBrightness = 1.22f;
        [Tooltip("The one shadow colour, multiplied into cast shadows and faces turned from the sun.")]
        [SerializeField] Color paintedShadowColour = new(0.46f, 0.46f, 0.74f, 1f);
        [Tooltip("How strong the shadow colour is (0 = no shadows).")]
        [SerializeField, Range(0f, 1f)] float paintedShadowStrength = 0.95f;
        [Tooltip("The same indoors (Kitchen, Practice), where most walls face away from the sun and would turn purple.")]
        [SerializeField, Range(0f, 1f)] float paintedShadowStrengthIndoors = 0.5f;
        [Tooltip("How much the brush patches vary the paint (0 = flat colours; lawns and trees take twice this).")]
        [SerializeField, Range(0f, 0.4f)] float brushStrength = 0.09f;
        [Tooltip("The size of the brush patches, in metres.")]
        [SerializeField, Range(0.1f, 6f)] float brushSize = 1.4f;
        [Tooltip("How far a cast shadow's edge wobbles, in metres, as if painted by hand (0 = straight).")]
        [SerializeField, Range(0f, 0.2f)] float shadowWobble = 0.035f;
        [Tooltip("Large patches of leafy shade drifting over the ground outdoors (0 = none). Their size and speed are Cloud Shadow Scale and Speed above.")]
        [SerializeField, Range(0f, 1f)] float driftingShade = 0.35f;
        [Tooltip("Ink outline width multiplier in this style.")]
        [SerializeField, Range(0.5f, 2.5f)] float paintedOutlineBoost = 1.4f;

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
        public DioramaPreset Medium => medium;
        public float SwayDegrees => swayDegrees;
        public float SwaySpeed => swaySpeed;
        public float DriftMetres => driftMetres;
        public float DriftSpeed => driftSpeed;
        public float CameraSwayDegrees => cameraSwayDegrees;
        public bool HandheldCamera => handheldCamera;
        public float HandheldAmplitude => handheldAmplitude;
        public float HandheldFrequency => handheldFrequency;
        public float FanSpeed => fanSpeed;
        public bool MenuCameraMoves => menuCameraMoves;
        public float MoveSeconds => Mathf.Clamp(moveSeconds, 0.3f, 3f);
        public float UiFadeOutSeconds => Mathf.Clamp(uiFadeOutSeconds, 0f, 1f);
        public MenuAppearStyle AppearStyle => appearStyle;
        public MenuAppearEase AppearEase => appearEase;
        public float AppearSeconds => Mathf.Clamp(appearSeconds, 0.1f, 1.5f);
        public float AppearStagger => Mathf.Clamp(appearStagger, 0f, 0.3f);
        public float AppearRise => Mathf.Clamp(appearRise, 0f, 120f);
        public float AppearGrowFrom => Mathf.Clamp(appearGrowFrom, 0.5f, 1f);
        public float AppearDelay => Mathf.Clamp(appearDelay, 0f, 0.5f);
        public float ScreenBlur => Mathf.Clamp(screenBlur, 0f, 5f);
        public float ScreenWash => Mathf.Clamp(screenWash, 0f, 0.8f);
        public Color ScreenWashColour => screenWashColour;
        public float FocusCenter => focusCenter;
        public float FocusBand => focusBand;
        public float FocusFalloff => focusFalloff;
        public float Blur => blur;
        public float Saturation => saturation;
        public float Contrast => contrast;
        public float Brightness => brightness;
        public Color SoftTint => softTint;
        public float SoftTintAmount => softTintAmount;
        public bool StylisedEnvironment => stylisedEnvironment;
        public EnvironmentStyle EnvironmentStyle => environmentStyle;
        /// What the shader reads: 0 = the original D66 look, 1 = Comic Ink, 2 = Painted Cartoon.
        public int StyleIndex => !stylisedEnvironment ? 0 : environmentStyle == EnvironmentStyle.PaintedCartoon ? 2 : 1;
        public Color PaintedSunColour => paintedSunColour;
        public float PaintedSunBrightness => Mathf.Clamp(paintedSunBrightness, 0.5f, 2f);
        public Color PaintedShadowColour => paintedShadowColour;
        public float PaintedShadowStrengthFor(string diorama) =>
            Mathf.Clamp01(IsIndoorDiorama(diorama) ? paintedShadowStrengthIndoors : paintedShadowStrength);
        public float BrushStrength => Mathf.Clamp(brushStrength, 0f, 0.4f);
        public float BrushSize => Mathf.Clamp(brushSize, 0.1f, 6f);
        public float ShadowWobble => Mathf.Clamp(shadowWobble, 0f, 0.2f);
        public float DriftingShadeFor(string diorama) => IsIndoorDiorama(diorama) ? 0f : Mathf.Clamp01(driftingShade);
        public float PaintedOutlineBoost => Mathf.Clamp(paintedOutlineBoost, 0.5f, 2.5f);
        public Color WarmSunTint => warmSunTint;
        public float WarmSunStrength => stylisedEnvironment ? Mathf.Clamp(warmSunStrength, 0f, 0.85f) : 0f;
        public Color CoolShadowTint => coolShadowTint;
        public float CoolShadowStrength => stylisedEnvironment ? Mathf.Clamp(coolShadowStrength, 0f, 0.85f) : 0f;
        public float HatchStrength => stylisedEnvironment ? Mathf.Clamp(hatchStrength, 0f, 0.85f) : 0f;
        public float HatchSpacing => Mathf.Clamp(hatchSpacing, 5f, 18f);
        public float HalftoneMix => Mathf.Clamp01(halftoneMix);
        public float ShadowCrispness => stylisedEnvironment ? Mathf.Clamp01(shadowCrispness) : 0f;
        public float OutlineBoost => stylisedEnvironment ? Mathf.Clamp(outlineBoost, 1f, 2.5f) : 1f;
        public float CloudShadowScale => Mathf.Clamp(cloudShadowScale, 0.02f, 0.2f);
        public float CloudShadowSpeed => stylisedEnvironment ? Mathf.Clamp(cloudShadowSpeed, 0f, 1.5f) : 0f;
        public float GroundBounceAO => stylisedEnvironment ? Mathf.Clamp(groundBounceAO, 0f, 0.5f) : 0f;
        public float PaperGrain => stylisedEnvironment ? Mathf.Clamp(paperGrain, 0f, 0.1f) : 0f;
        public float ColoredInk => stylisedEnvironment ? Mathf.Clamp01(coloredInk) : 0f;

        /// True for indoor scenes (Kitchen, Practice) where outdoor drifting cloud shadows should not appear.
        public static bool IsIndoorDiorama(string diorama) =>
            string.Equals(diorama, "Kitchen", StringComparison.OrdinalIgnoreCase)
            || string.Equals(diorama, "Practice", StringComparison.OrdinalIgnoreCase);

        /// Cloud shadow strength for a specific diorama (0 when stylised mode is off or the diorama is indoors).
        public float CloudShadowFor(string diorama) =>
            !stylisedEnvironment || IsIndoorDiorama(diorama) ? 0f : Mathf.Clamp(cloudShadowStrength, 0f, 0.5f);

        /// Changes whenever any stylised environment slider changes (so Edit Mode and Play Mode update live).
        public int StylisedKey => HashCode.Combine(
            HashCode.Combine(stylisedEnvironment, warmSunTint, warmSunStrength, coolShadowTint, coolShadowStrength),
            HashCode.Combine(hatchStrength, hatchSpacing, halftoneMix, shadowCrispness, outlineBoost),
            HashCode.Combine(cloudShadowStrength, cloudShadowScale, cloudShadowSpeed, groundBounceAO, paperGrain, coloredInk),
            HashCode.Combine(environmentStyle, paintedSunColour, paintedShadowColour, paintedShadowStrength, brushStrength),
            HashCode.Combine(brushSize, shadowWobble, driftingShade, paintedOutlineBoost, paintedSunBrightness, paintedShadowStrengthIndoors));

        /// The preset of a graphics quality level (Settings → Graphics, D105).
        public DioramaPreset PresetFor(GraphicsLevel level) => PresetFor(level, Application.isMobilePlatform);

        /// A phone at High uses Medium's preset: the PC's 1440 lines are more than its screen shows, and on a Galaxy S25
        /// each redraw made a frame late (46 of 249 at 60 fps; none with Medium's, 22 Dec 2026).
        public DioramaPreset PresetFor(GraphicsLevel level, bool phone) =>
            level == GraphicsLevel.High && !phone ? pc : level == GraphicsLevel.Low ? light : medium;

        /// A diorama's look, or null if it has none (its saved materials, light and profile then apply as they are).
        public DioramaLook LookFor(string diorama) => looks?.Find(f => f != null && f.Diorama == diorama);

        /// The preset of the player's graphics quality.
        public DioramaPreset Current => PresetFor(GraphicsSetting.Level);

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
