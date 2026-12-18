using Recreo.Data;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The soft "photo studio" that shiny 3D models reflect with Studio lighting on (D58). It is made in code as a small
    /// cubemap (a picture of everything around a point, one square per direction), so no image file is needed: a light
    /// ceiling, grey walls, a dark floor, and two soft box lights (one above, one on the left). ModelStage makes it, and
    /// makes it again when its colours change in the Configuration window.
    public static class StudioReflection
    {
        /// The studio's colour seen in this direction (world space, any length). Pure maths, so it is unit tested.
        public static Color ColourFor(Vector3 direction, VisualEffectsConfig look)
        {
            var d = direction.sqrMagnitude > 0f ? direction.normalized : Vector3.up;

            // Floor → walls → ceiling by how far up the direction points.
            var c = d.y >= 0f
                ? Color.Lerp(look.StudioWalls, look.StudioCeiling, Mathf.SmoothStep(0f, 1f, d.y))
                : Color.Lerp(look.StudioWalls, look.StudioFloor, Mathf.SmoothStep(0f, 1f, -d.y * 2f));

            // Soft box 1: a wide panel straight above, a little to the front. Soft box 2: a tall strip on the left.
            var top = SoftBox(Vector3.Dot(d, new Vector3(0f, 0.95f, -0.3f).normalized), 0.82f);
            var side = SoftBox(Vector3.Dot(d, new Vector3(-0.9f, 0.25f, -0.35f).normalized), 0.9f);
            var box = Mathf.Max(top, side) * look.SoftBoxBrightness;
            c = Color.Lerp(c, Color.white, box);
            c.a = 1f;
            return c;
        }

        // 1 inside the panel (cosine above edge), fading to 0 just outside it.
        static float SoftBox(float cosine, float edge) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge - 0.06f, edge + 0.04f, cosine));

        /// A new cubemap of the studio, size × size per face, with mipmaps (blurrier copies for rougher materials).
        public static Cubemap Create(VisualEffectsConfig look, int size = 64)
        {
            var cube = new Cubemap(size, TextureFormat.RGBA32, true) { name = "StudioReflection", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (var face = 0; face < 6; face++)
            {
                for (var y = 0; y < size; y++)
                for (var x = 0; x < size; x++)
                {
                    // Pixel centre in −1…1 on the face; the cubemap's rows run top to bottom.
                    var u = (x + 0.5f) / size * 2f - 1f;
                    var v = (y + 0.5f) / size * 2f - 1f;
                    pixels[y * size + x] = ColourFor(Direction((CubemapFace)face, u, v), look);
                }
                cube.SetPixels(pixels, (CubemapFace)face);
            }
            cube.Apply(true, false);
            return cube;
        }

        // The world direction of a point (u, v) on a cubemap face (the standard cubemap layout).
        static Vector3 Direction(CubemapFace face, float u, float v) => face switch
        {
            CubemapFace.PositiveX => new Vector3(1f, -v, -u),
            CubemapFace.NegativeX => new Vector3(-1f, -v, u),
            CubemapFace.PositiveY => new Vector3(u, 1f, v),
            CubemapFace.NegativeY => new Vector3(u, -1f, -v),
            CubemapFace.PositiveZ => new Vector3(u, -v, 1f),
            _ => new Vector3(-u, -v, -1f),
        };
    }
}
