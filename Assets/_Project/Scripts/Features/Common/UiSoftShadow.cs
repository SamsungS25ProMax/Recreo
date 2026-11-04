using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// A soft shadow under a UI element (D59, Soft UI shadows in UiLookConfig). It adds one extra quad to the element's
    /// own mesh, drawn first so it sits behind, and marks it for the Recreo/UI/Shadowed shader, which draws it as:
    /// - a soft rounded rectangle (9-sliced buttons, cards, rows), its corners taken from the picture's border; or
    /// - a blurred copy of the picture's shape (circles, icons, any irregular art).
    /// Nothing is added to the hierarchy, so layout groups, lists and scroll views are unaffected, and the shadow
    /// scales, fades and moves with its element. The element's picture can be replaced freely: the shadow follows
    /// whatever is there. Reads its values from the UiLookConfig service every frame and rebuilds the mesh only when
    /// they change. A small cosmetic helper (UNITY_ARCHITECTURE.md §14).
    [RequireComponent(typeof(Graphic))]
    [DisallowMultipleComponent]
    [ExecuteAlways] // so the shadow also shows in Edit Mode (D60)
    public class UiSoftShadow : BaseMeshEffect
    {
        public enum ShapeChoice { Auto, RoundedRect, Sprite }

        [Tooltip("Auto: a rounded rectangle for a sliced picture, the picture's own shape for a simple one.")]
        [SerializeField] ShapeChoice shape = ShapeChoice.Auto;
        [Tooltip("Corner radius in pixels for a rounded rectangle. Below 0 = from the sliced picture's border.")]
        [SerializeField] float cornerRadius = -1f;
        [Tooltip("Multiplies the shadow's darkness for this element only (1 = the setting in UiLookConfig).")]
        [SerializeField, Range(0f, 2f)] float strength = 1f;
        [Tooltip("The shadow-capable UI material (M_UiShadowed, shader Recreo/UI/Shadowed). It draws the element exactly like Unity's default UI material.")]
        [SerializeField] Material shadowedMaterial;

        const AdditionalCanvasShaderChannels Channels = AdditionalCanvasShaderChannels.TexCoord1 |
                                                         AdditionalCanvasShaderChannels.TexCoord2 |
                                                         AdditionalCanvasShaderChannels.TexCoord3;

        static readonly List<UIVertex> Stream = new();
        static readonly List<UIVertex> Output = new();

        UiLookConfig look;
        bool shownOn;
        Vector2 shownOffset;
        float shownSoftness = -1f;
        float shownSpread;
        float shownStrength;
        Color shownColor;
        float shownAlpha;
        Vector4 shownInk = new(-1f, 0f, 0f, 0f);

        protected override void OnEnable()
        {
            base.OnEnable();
            // The material is saved on the element by the menu tool; this only covers an element set up by hand.
            if (Application.isPlaying && shadowedMaterial != null && graphic != null && graphic.material == graphic.defaultMaterial)
                graphic.material = shadowedMaterial;
            look = UiLookSource.Find();
            shownSoftness = -1f;
        }

        void LateUpdate()
        {
            if (look == null && (look = UiLookSource.Find()) == null) return;
            if (graphic == null) return;

            var canvas = graphic.canvas;
            if (canvas != null && (canvas.additionalShaderChannels & Channels) != Channels)
                canvas.additionalShaderChannels |= Channels;

            var on = look.UiShadows;
            var alpha = graphic.color.a;
            var ink = new Vector4(look.UiInk ? 1f : 0f, look.InkWidth, look.InkColor.a, look.InkColor.r + look.InkColor.g * 2f + look.InkColor.b * 4f);
            if (ink == shownInk && on == shownOn && look.ShadowOffset == shownOffset && Mathf.Approximately(look.ShadowSoftness, shownSoftness) &&
                Mathf.Approximately(look.ShadowSpread, shownSpread) && Mathf.Approximately(look.ShadowStrength, shownStrength) &&
                look.ShadowColor == shownColor && Mathf.Approximately(alpha, shownAlpha))
                return;

            shownOn = on;
            shownOffset = look.ShadowOffset;
            shownSoftness = look.ShadowSoftness;
            shownSpread = look.ShadowSpread;
            shownStrength = look.ShadowStrength;
            shownColor = look.ShadowColor;
            shownAlpha = alpha;
            shownInk = ink;
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (look == null) look = UiLookSource.Find();
            if (!IsActive() || look == null) return;
            var shadowOn = look.UiShadows && look.ShadowStrength * strength > 0f;
            var inkOn = look.UiInk && look.InkWidth > 0f && look.InkColor.a > 0f;
            if (!shadowOn && !inkOn) return;

            vh.GetUIVertexStream(Stream);
            if (Stream.Count == 0) return;

            Vector2 min = Stream[0].position, max = min, uvMin = Stream[0].uv0, uvMax = uvMin;
            foreach (var v in Stream)
            {
                min = Vector2.Min(min, v.position);
                max = Vector2.Max(max, v.position);
                uvMin = Vector2.Min(uvMin, v.uv0);
                uvMax = Vector2.Max(uvMax, v.uv0);
            }
            var size = max - min;
            if (size.x <= 0f || size.y <= 0f) return;

            var image = graphic as Image;
            var hasPicture = (image != null && image.sprite != null) || (graphic is RawImage raw && raw.texture != null);
            var sliced = image != null && image.hasBorder &&
                         (image.type == Image.Type.Sliced || image.type == Image.Type.Tiled);
            var kind = shape switch
            {
                ShapeChoice.RoundedRect => UiShadowGeometry.Shape.RoundedRect,
                ShapeChoice.Sprite => hasPicture ? UiShadowGeometry.Shape.Sprite : UiShadowGeometry.Shape.RoundedRect,
                _ => UiShadowGeometry.AutoShape(hasPicture, sliced),
            };
            var radius = cornerRadius;
            if (radius < 0f)
                radius = sliced
                    ? UiShadowGeometry.CornerRadius(image.sprite.border.x, image.pixelsPerUnit * image.pixelsPerUnitMultiplier, size)
                    : 0f;

            Output.Clear();

            // The shadow (drawn first, furthest back).
            if (shadowOn)
            {
                var softness = look.ShadowSoftness;
                var spread = look.ShadowSpread;
                var offset = look.ShadowOffset;
                var pad = softness + Mathf.Max(0f, spread) + 1f;
                var colour = look.ShadowColor;
                colour.a = Mathf.Clamp01(look.ShadowStrength * strength) * graphic.color.a;
                var half = size * 0.5f + Vector2.one * spread;
                var centre = (min + max) * 0.5f + offset;
                var uvRadius = UiShadowGeometry.UvRadius(softness, size, uvMax - uvMin);
                AddQuad(min - Vector2.one * pad + offset, max + Vector2.one * pad + offset, colour, (v, p) =>
                {
                    if (kind == UiShadowGeometry.Shape.RoundedRect)
                    {
                        v.uv1 = new Vector4(1f, Mathf.Max(0.001f, softness), radius, 0f);
                        v.uv2 = new Vector4(p.x - centre.x, p.y - centre.y, 0f, 0f);
                        v.uv3 = new Vector4(Mathf.Max(0f, half.x), Mathf.Max(0f, half.y), 0f, 0f);
                    }
                    else
                    {
                        v.uv0 = UiShadowGeometry.Uv(p - offset, min, max, uvMin, uvMax);
                        v.uv1 = new Vector4(2f, 0f, 0f, 0f);
                        v.uv2 = new Vector4(uvRadius.x, uvRadius.y, 0f, 0f);
                        v.uv3 = new Vector4(uvMin.x, uvMin.y, uvMax.x, uvMax.y);
                    }
                    return v;
                });
            }

            // The ink outline (D61), between the shadow and the element: the element covers its inside.
            if (inkOn)
            {
                var width = look.InkWidth;
                var colour = look.InkColor;
                colour.a *= graphic.color.a;
                var half = size * 0.5f;
                var centre = (min + max) * 0.5f;
                var uvRadius = UiShadowGeometry.UvRadius(width, size, uvMax - uvMin);
                var pad = width + 1f;
                AddQuad(min - Vector2.one * pad, max + Vector2.one * pad, colour, (v, p) =>
                {
                    if (kind == UiShadowGeometry.Shape.RoundedRect)
                    {
                        v.uv1 = new Vector4(3f, width, radius, 0f);
                        v.uv2 = new Vector4(p.x - centre.x, p.y - centre.y, 0f, 0f);
                        v.uv3 = new Vector4(half.x, half.y, 0f, 0f);
                    }
                    else
                    {
                        v.uv0 = UiShadowGeometry.Uv(p, min, max, uvMin, uvMax);
                        v.uv1 = new Vector4(4f, 0f, 0f, 0f);
                        v.uv2 = new Vector4(uvRadius.x, uvRadius.y, 0f, 0f);
                        v.uv3 = new Vector4(uvMin.x, uvMin.y, uvMax.x, uvMax.y);
                    }
                    return v;
                });
            }

            Output.AddRange(Stream);
            vh.Clear();
            vh.AddUIVertexTriangleStream(Output);
        }

        // Two triangles covering quadMin to quadMax; fill sets each corner's shader data.
        static void AddQuad(Vector2 quadMin, Vector2 quadMax, Color colour, System.Func<UIVertex, Vector2, UIVertex> fill)
        {
            var corners = new[] { quadMin, new Vector2(quadMin.x, quadMax.y), quadMax, new Vector2(quadMax.x, quadMin.y) };
            var quad = new UIVertex[4];
            for (var i = 0; i < 4; i++)
            {
                var v = UIVertex.simpleVert;
                v.position = corners[i];
                v.color = colour;
                v.uv0 = Vector4.zero;
                quad[i] = fill(v, corners[i]);
            }
            Output.Add(quad[0]); Output.Add(quad[1]); Output.Add(quad[2]);
            Output.Add(quad[2]); Output.Add(quad[3]); Output.Add(quad[0]);
        }
    }
}
