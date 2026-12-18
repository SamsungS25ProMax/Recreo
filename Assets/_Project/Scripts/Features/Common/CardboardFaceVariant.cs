using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// D109 (18 Dec 2026): adds subtle hand-cut variety to repeated cardboard UI pieces (Recycling Guide cards,
    /// Achievement rows, Leaderboard rows) by flipping only this Image's mesh UVs, nudging vertex shade slightly, and
    /// optionally applying a tiny visual-only tilt — never flipping child text or fighting LayoutGroups.
    [RequireComponent(typeof(Graphic))]
    public class CardboardFaceVariant : BaseMeshEffect
    {
        [SerializeField] bool flipX;
        [SerializeField] bool flipY;
        [SerializeField, Range(0.9f, 1.1f)] float shade = 1f;
        [SerializeField, Range(-3f, 3f)] float tiltDegrees;
        [Tooltip("Maximum visual-only tilt applied by ApplyIndex (0 for wide list rows so edges stay aligned).")]
        [SerializeField, Range(0f, 2f)] float maxTilt = 0.5f;

        // Horizontal flips only: the cardboard sprites have a thick shaded bottom lip lit from above, so vertical
        // flips would put the bottom bevel upside down on the top edge.
        static readonly (bool fx, bool fy, float shade, float tiltSign)[] Patterns =
        {
            (false, false, 1.00f,  0.6f),
            (true,  false, 0.97f, -0.8f),
            (false, false, 1.02f,  1.0f),
            (true,  false, 0.99f, -0.5f),
            (false, false, 0.96f,  0.7f),
            (true,  false, 1.01f, -1.0f),
        };

        /// Deterministic pattern for an item's slot index so adjacent cards/rows don't show clone-stamped creases.
        public static (bool flipX, bool flipY, float shade, float tiltDegrees) PatternFor(int index, float maxTiltDegrees = 0.5f)
        {
            var i = ((index % Patterns.Length) + Patterns.Length) % Patterns.Length;
            var p = Patterns[i];
            return (p.fx, p.fy, p.shade, p.tiltSign * maxTiltDegrees);
        }

        public void ApplyIndex(int index)
        {
            var p = PatternFor(index, maxTilt);
            flipX = p.flipX;
            flipY = p.flipY;
            shade = p.shade;
            tiltDegrees = p.tiltDegrees;
            if (graphic != null) graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;

            var verts = new List<UIVertex>(vh.currentVertCount);
            vh.GetUIVertexStream(verts);
            if (verts.Count == 0) return;

            float minU = float.MaxValue, maxU = float.MinValue;
            float minV = float.MaxValue, maxV = float.MinValue;
            float minX = float.MaxValue, maxX = float.MinValue;
            float minY = float.MaxValue, maxY = float.MinValue;
            for (var i = 0; i < verts.Count; i++)
            {
                var uv = verts[i].uv0;
                if (uv.x < minU) minU = uv.x; if (uv.x > maxU) maxU = uv.x;
                if (uv.y < minV) minV = uv.y; if (uv.y > maxV) maxV = uv.y;
                var pos = verts[i].position;
                if (pos.x < minX) minX = pos.x; if (pos.x > maxX) maxX = pos.x;
                if (pos.y < minY) minY = pos.y; if (pos.y > maxY) maxY = pos.y;
            }

            var cx = (minX + maxX) * 0.5f;
            var cy = (minY + maxY) * 0.5f;
            var rad = tiltDegrees * Mathf.Deg2Rad;
            var cos = Mathf.Cos(rad);
            var sin = Mathf.Sin(rad);
            var doTilt = Mathf.Abs(tiltDegrees) > 0.001f;
            var doShade = Mathf.Abs(shade - 1f) > 0.001f;

            for (var i = 0; i < verts.Count; i++)
            {
                var v = verts[i];
                if (flipX || flipY)
                {
                    var uv = v.uv0;
                    if (flipX) uv.x = minU + maxU - uv.x;
                    if (flipY) uv.y = minV + maxV - uv.y;
                    v.uv0 = uv;
                }
                if (doTilt)
                {
                    var dx = v.position.x - cx;
                    var dy = v.position.y - cy;
                    v.position.x = cx + dx * cos - dy * sin;
                    v.position.y = cy + dx * sin + dy * cos;
                }
                if (doShade)
                {
                    var c = (Color)v.color;
                    v.color = new Color(Mathf.Clamp01(c.r * shade), Mathf.Clamp01(c.g * shade), Mathf.Clamp01(c.b * shade), c.a);
                }
                verts[i] = v;
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }
    }
}
