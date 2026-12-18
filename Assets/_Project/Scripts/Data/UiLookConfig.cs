using UnityEngine;
using UnityEngine.Rendering;

namespace Recreo.Data
{
    /// How the menu screens look (D59, 3 Nov 2026): four effects that make the flat placeholder UI look finished, each
    /// with its own switch in Recreo → Configuration → Menu Look:
    /// - Soft UI shadows: a soft shadow under buttons, cards, rows and titles (UiSoftShadow, UiTextShadow).
    /// - Backdrop: a vignette and a gentle light gradient over each menu's background, under the buttons (BackdropView).
    /// - Menu 3D bins: the main menu's four bins drawn live in 3D, like in play (MenuBinView).
    /// - Post-processing: URP colour adjustments and bloom on the menu screens (MenuPostView; the effects themselves are
    ///   in the Volume profile, each with its own checkbox).
    /// Every effect reads whatever art is there while the game runs, so replacing a placeholder sprite or background
    /// keeps it working. Read live: changes during Play Mode show at once. The Systems prefab registers this asset as a
    /// service, so any menu component can read it (UNITY_ARCHITECTURE.md §14).
    [CreateAssetMenu(menuName = "Recreo/Config/UI Look")]
    public class UiLookConfig : ScriptableObject
    {
        [Header("Soft UI shadows")]
        [Tooltip("On: buttons, cards, list rows and pop-up cards with a UiSoftShadow component cast a soft shadow.")]
        [SerializeField] bool uiShadows = true;
        [Tooltip("Where the shadow falls, in pixels of the 1920 × 1080 layout (right, up).")]
        [SerializeField] Vector2 shadowOffset = new(0f, -8f);
        [Tooltip("How soft the shadow's edge is, in pixels. 0 = a sharp copy.")]
        [SerializeField, Range(0f, 40f)] float shadowSoftness = 12f;
        [Tooltip("How much bigger than the element the shadow is, in pixels (negative = smaller).")]
        [SerializeField, Range(-20f, 20f)] float shadowSpread = -2f;
        [Tooltip("How dark the shadow is. 0 = invisible.")]
        [SerializeField, Range(0f, 1f)] float shadowStrength = 0.3f;
        [SerializeField] Color shadowColor = new(0.06f, 0.16f, 0.19f);

        [Header("UI ink outlines (D61)")]
        [Tooltip("On: a dark ink line around buttons, cards, rows and icons with a UiSoftShadow component, matching the 3D models' Cel + Ink look, on every screen.")]
        [SerializeField] bool uiInk = true;
        [Tooltip("How thick the ink line is, in pixels of the 1920 × 1080 layout.")]
        [SerializeField, Range(0f, 8f)] float inkWidth = 2.5f;
        [SerializeField] Color inkColor = new(0.1f, 0.08f, 0.11f, 0.9f);
        [Tooltip("On: the titles get an ink outline too (TextMeshPro outline).")]
        [SerializeField] bool titleInk = true;
        [Tooltip("The titles' ink thickness (TextMeshPro outline width, 0–0.5).")]
        [SerializeField, Range(0f, 0.5f)] float titleInkWidth = 0.12f;

        [Header("Text shadows (titles)")]
        [Tooltip("On: texts with a UiTextShadow component (the screen titles) get a soft shadow.")]
        [SerializeField] bool textShadows = true;
        [Tooltip("Where a title's shadow falls (TextMeshPro units, about −1 to 1).")]
        [SerializeField] Vector2 textShadowOffset = new(0.4f, -0.6f);
        [Tooltip("How soft a title's shadow is (0 = sharp, 1 = very soft).")]
        [SerializeField, Range(0f, 1f)] float textShadowSoftness = 0.45f;
        [Tooltip("How dark a title's shadow is.")]
        [SerializeField, Range(0f, 1f)] float textShadowStrength = 0.3f;

        [Header("Backdrop")]
        [Tooltip("On: the screen's edges are gently darkened over the background (not over the buttons).")]
        [SerializeField] bool vignette = true;
        [Tooltip("How dark the corners get.")]
        [SerializeField, Range(0f, 1f)] float vignetteStrength = 0.22f;
        [Tooltip("Where the darkening starts, from the centre (0) to the corners (about 1.4).")]
        [SerializeField, Range(0f, 1.5f)] float vignetteStart = 0.55f;
        [Tooltip("How gradually it darkens towards the corners.")]
        [SerializeField, Range(0.05f, 1.5f)] float vignetteSoftness = 0.8f;
        [SerializeField] Color vignetteColor = new(0.04f, 0.14f, 0.16f);
        [Tooltip("On: a gentle gradient over the background, lighter at the top.")]
        [SerializeField] bool gradient = true;
        [Tooltip("The gradient's colour at the top of the screen (its alpha is how strong it is).")]
        [SerializeField] Color gradientTop = new(1f, 1f, 1f, 0.22f);
        [Tooltip("The gradient's colour at the bottom of the screen (its alpha is how strong it is).")]
        [SerializeField] Color gradientBottom = new(0.05f, 0.25f, 0.25f, 0.08f);

        [Header("Menu 3D bins")]
        [Tooltip("On: the main menu's four bins are the live 3D bins (with the play field's visual effects), and a bin's lid pops open when it wiggles. Off: the still pictures.")]
        [SerializeField] bool menu3DBins = true;
        [Tooltip("Size of a menu bin's 3D picture, as a share of the play field's Bin Size (PlayFieldConfig).")]
        [SerializeField, Range(0.3f, 1.5f)] float menuBinScale = 0.68f;
        [Tooltip("How long a menu bin's lid stays open when it pops (seconds).")]
        [SerializeField, Range(0f, 2f)] float lidPopSeconds = 0.5f;

        [Header("Post-processing")]
        [Tooltip("On: the menu screens use URP post-processing from the profile below. Each effect has its own checkbox in the profile (shown under this asset in the Configuration window).")]
        [SerializeField] bool postProcessing = true;
        [Tooltip("The menus' Volume profile (Art/PostProcessing/MenuPostProfile).")]
        [SerializeField] VolumeProfile postProfile;

        public bool UiShadows => uiShadows;
        public Vector2 ShadowOffset => shadowOffset;
        public float ShadowSoftness => shadowSoftness;
        public float ShadowSpread => shadowSpread;
        public float ShadowStrength => shadowStrength;
        public Color ShadowColor => shadowColor;

        public bool UiInk => uiInk;
        public float InkWidth => inkWidth;
        public Color InkColor => inkColor;
        public bool TitleInk => titleInk;
        public float TitleInkWidth => titleInkWidth;
        public bool TextShadows => textShadows;
        public Vector2 TextShadowOffset => textShadowOffset;
        public float TextShadowSoftness => textShadowSoftness;
        public float TextShadowStrength => textShadowStrength;

        public bool Vignette => vignette;
        public float VignetteStrength => vignetteStrength;
        public float VignetteStart => vignetteStart;
        public float VignetteSoftness => vignetteSoftness;
        public Color VignetteColor => vignetteColor;
        public bool Gradient => gradient;
        public Color GradientTop => gradientTop;
        public Color GradientBottom => gradientBottom;

        public bool Menu3DBins => menu3DBins;
        public float MenuBinScale => menuBinScale;
        public float LidPopSeconds => lidPopSeconds;

        public bool PostProcessing => postProcessing && postProfile != null;
        public VolumeProfile PostProfile => postProfile;
    }
}
