using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// One toon style the developer can pick from the dropdown (D60): a template material (its shader and its own look)
    /// and how a model's picture and colour are put into it.
    [Serializable]
    public class ToonStyle
    {
        [Tooltip("The name shown in the dropdown.")]
        [SerializeField] string name = "Style";
        [Tooltip("A material with the style's shader and look (Art/Materials/ToonStyles/). Each model gets a copy.")]
        [SerializeField] Material template;
        [Tooltip("On for a shader made for this project (URP Lit's property names): every same-named value is copied from the model's material, including its see-through settings. Off for a downloaded shader: only the picture and colour below.")]
        [SerializeField] bool copyAllProperties;
        [Tooltip("The shader's texture slots that get the model's picture (e.g. _BaseMap; Unity Toon Shader: _MainTex, _1st_ShadeMap, _2nd_ShadeMap).")]
        [SerializeField] string[] textureProperties = { "_BaseMap" };
        [Tooltip("The shader's colour slots that get the model's colour (e.g. _BaseColor).")]
        [SerializeField] string[] colorProperties = { "_BaseColor" };
        [Tooltip("On if the shader can draw see-through materials (glass, clear plastic). Off: those materials use Recreo Toon in this style.")]
        [SerializeField] bool supportsTransparency;
        [Tooltip("The intentional low resolution (D61): the 3D pictures are shown in square blocks this many texels wide (texels of a normal-size picture; Sharper pictures is taken into account). 1 = off, a smooth picture.")]
        [SerializeField, Range(1f, 12f)] float pixelSize = 1f;

        public string Name => name;
        public Material Template => template;
        public bool CopyAllProperties => copyAllProperties;
        public IReadOnlyList<string> TextureProperties => textureProperties ?? Array.Empty<string>();
        public IReadOnlyList<string> ColorProperties => colorProperties ?? Array.Empty<string>();
        public bool SupportsTransparency => supportsTransparency;
        public float PixelSize => Mathf.Max(1f, pixelSize);
    }

    /// Shows an int field as a dropdown of the toon styles' names (Editor/ToonStylePopupDrawer.cs).
    public class ToonStylePopupAttribute : PropertyAttribute
    {
        public readonly string StylesField;
        public ToonStylePopupAttribute(string stylesField) => StylesField = stylesField;
    }

    /// How the 3D items and bins look (D58, 3 Nov 2026): four effects that make the low-poly models look finished, each
    /// with its own switch so the developer can compare them in Recreo → Configuration → Visual Effects:
    /// - Toon shading: the models are lit in a few flat bands with a rim of light, instead of URP Lit's smooth shading.
    /// - Studio lighting: a back light behind the models and a soft "photo studio" reflection for shiny materials.
    /// - Sharper pictures: each model is drawn into a bigger render texture and scaled down (supersampling).
    /// - Soft shadows: a soft dark copy of each item's and bin's shape behind it, so they stand off the background.
    /// Everything is read while the game runs: the switches and strengths apply at once in Play Mode, except Sharper
    /// pictures, which applies to the next item (and to the bins when the scene starts again). Only the play field
    /// (Gameplay, Challenge) has 3D, so only it uses this asset.
    [CreateAssetMenu(menuName = "Recreo/Config/Visual Effects")]
    public class VisualEffectsConfig : ScriptableObject
    {
        [Header("Toon style (D60)")]
        [Tooltip("Which toon style the 3D items and bins use, in play and on the main menu. Changes at once in Play Mode. The list of styles is below.")]
        [SerializeField, ToonStylePopup(nameof(styles))] int selectedStyle;
        [Tooltip("The styles in the dropdown. Recreo Toon uses the band, rim and highlight values under Toon shading; the others have their own look in their template material.")]
        [SerializeField] List<ToonStyle> styles = new();

        [Header("Toon shading")]
        [Tooltip("On: the 3D models use the toon style picked above. Off: the models' own URP Lit materials.")]
        [SerializeField] bool toonShading = true;
        [Tooltip("The toon shader (Recreo/3D/Toon). Referenced here so it is included in builds; also used for see-through materials in a style that can't draw them.")]
        [SerializeField] Shader toonShader;
        [Tooltip("How many bands of light from the dark side to the lit side. 2 = very graphic, 5 = nearly smooth.")]
        [SerializeField, Range(2, 5)] int toonBands = 3;
        [Tooltip("How soft the step between two bands is. 0 = a hard line, 0.5 = almost a smooth gradient.")]
        [SerializeField, Range(0f, 0.5f)] float bandSoftness = 0.08f;
        [Tooltip("How bright the crisp highlight on shiny materials is (cans, glass, glossy paper). 0 = none.")]
        [SerializeField, Range(0f, 1f)] float highlightStrength = 0.5f;
        [Tooltip("How bright the rim of light along the model's edges is. 0 = none.")]
        [SerializeField, Range(0f, 1f)] float rimStrength = 0.3f;
        [Tooltip("How far the rim reaches in from the edges. Small = a thin line, 1 = most of the model. Above about 0.25 it also catches the bins' lid tops (the camera looks down at them) and washes them out.")]
        [SerializeField, Range(0.05f, 1f)] float rimWidth = 0.22f;
        [SerializeField] Color rimColor = new(1f, 0.98f, 0.94f);

        [Header("Studio lighting")]
        [Tooltip("On: the back light shines and shiny materials reflect a soft studio. Off: only the key and fill lights, as in v1.6.")]
        [SerializeField] bool studioLighting = true;
        [Tooltip("Brightness of the light behind the models (its edges catch it). It shines from behind, upper right, opposite the key light.")]
        [SerializeField, Range(0f, 3f)] float backLightIntensity = 0.7f;
        [SerializeField] Color backLightColor = new(1f, 0.96f, 0.9f);
        [Tooltip("The back light's angle (X = down from level, Y = turn; 207 = from behind, on the right). Keep X low: a light from high up also lights the tops of the bins' lids and washes them out (27 did).")]
        [SerializeField] Vector3 backLightAngles = new(12f, 207f, 0f);
        [Tooltip("How strongly shiny materials reflect the studio. 0 = no reflection.")]
        [SerializeField, Range(0f, 1f)] float reflectionStrength = 0.6f;
        [Tooltip("The studio's colours, as reflected: the ceiling (with a soft box light), the walls at eye level, the floor.")]
        [SerializeField] Color studioCeiling = new(0.85f, 0.87f, 0.9f);
        [SerializeField] Color studioWalls = new(0.5f, 0.52f, 0.56f);
        [SerializeField] Color studioFloor = new(0.16f, 0.16f, 0.18f);
        [Tooltip("Brightness of the two soft box lights in the reflection (one above, one on the left). 0 = no soft boxes.")]
        [SerializeField, Range(0f, 1f)] float softBoxBrightness = 1f;

        [Header("Sharper pictures")]
        [Tooltip("On: each model is drawn Picture Scale times bigger than its texture size in Items & 3D, then scaled down. Sharper edges and labels, more so on big screens; costs memory, especially on phones.")]
        [SerializeField] bool sharperPictures = true;
        [Tooltip("How much bigger the pictures are drawn (2 = twice as wide and tall, 4 × the pixels). Applies to the next item, and to the bins when the scene starts again.")]
        [SerializeField, Range(1f, 3f)] float pictureScale = 2f;

        [Header("Soft shadows")]
        [Tooltip("On: a soft dark copy of each item's and bin's shape is drawn behind it, offset away from the key light.")]
        [SerializeField] bool softShadows = true;
        [Tooltip("Where an item's shadow falls, in pixels of the 1920 × 1080 layout (right, up). The key light is upper left, so it falls down and right.")]
        [SerializeField] Vector2 itemShadowOffset = new(8f, -14f);
        [Tooltip("Where a bin's shadow falls (right, up). Keep it to the right: a bin's shadow is drawn under the next bin, not over the one before.")]
        [SerializeField] Vector2 binShadowOffset = new(14f, -4f);
        [Tooltip("How blurred the shadow is, in pixels on screen. 0 = a sharp copy.")]
        [SerializeField, Range(0f, 40f)] float shadowSoftness = 10f;
        [Tooltip("How dark the shadow is. 0 = invisible.")]
        [SerializeField, Range(0f, 1f)] float shadowStrength = 0.35f;
        [SerializeField] Color shadowColor = new(0.05f, 0.06f, 0.08f);

        public bool ToonShading => toonShading && toonShader != null;
        public IReadOnlyList<ToonStyle> Styles => styles;
        /// The picked style's index, kept within the list (0 if the list is empty).
        public int SelectedStyleIndex => styles == null || styles.Count == 0 ? 0 : Mathf.Clamp(selectedStyle, 0, styles.Count - 1);
        /// The picked style, or null with no styles (then Recreo Toon is used).
        public ToonStyle SelectedStyle => styles == null || styles.Count == 0 ? null : styles[SelectedStyleIndex];
        public Shader ToonShader => toonShader;
        public int ToonBands => toonBands;
        public float BandSoftness => bandSoftness;
        public float HighlightStrength => highlightStrength;
        public float RimStrength => rimStrength;
        public float RimWidth => rimWidth;
        public Color RimColor => rimColor;

        public bool StudioLighting => studioLighting;
        public float BackLightIntensity => backLightIntensity;
        public Color BackLightColor => backLightColor;
        public Vector3 BackLightAngles => backLightAngles;
        public float ReflectionStrength => reflectionStrength;
        public Color StudioCeiling => studioCeiling;
        public Color StudioWalls => studioWalls;
        public Color StudioFloor => studioFloor;
        public float SoftBoxBrightness => softBoxBrightness;

        public bool SharperPictures => sharperPictures;
        /// How many times bigger the 3D pictures are drawn than their texture size: Picture Scale with Sharper
        /// pictures on, otherwise 1.
        public float PictureScale => sharperPictures ? Mathf.Max(1f, pictureScale) : 1f;

        public bool SoftShadows => softShadows;
        public Vector2 ItemShadowOffset => itemShadowOffset;
        public Vector2 BinShadowOffset => binShadowOffset;
        public float ShadowSoftness => shadowSoftness;
        public float ShadowStrength => shadowStrength;
        public Color ShadowColor => shadowColor;
    }
}
