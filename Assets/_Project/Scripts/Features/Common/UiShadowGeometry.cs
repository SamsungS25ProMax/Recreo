using UnityEngine;

namespace Recreo.Common
{
    /// The maths behind a soft UI shadow (D59), kept apart from the component so it can be unit tested.
    public static class UiShadowGeometry
    {
        /// How the shadow's shape is made.
        public enum Shape
        {
            /// A soft rounded rectangle worked out in the shader (9-sliced buttons, cards, rows).
            RoundedRect,
            /// A blurred copy of the picture's own shape (circles, icons, any irregular art).
            Sprite
        }

        /// The shape to use when the component is left on Auto: a sliced or tiled image (its corners are drawn at a fixed
        /// size, like a rounded button) is a rounded rectangle; a simple picture is blurred as it is; an image without a
        /// picture (a plain colour) is a rectangle.
        public static Shape AutoShape(bool hasSprite, bool slicedOrTiled) =>
            hasSprite && !slicedOrTiled ? Shape.Sprite : Shape.RoundedRect;

        /// The corner radius on screen for a sliced picture: its border (in the picture's pixels) as drawn
        /// (÷ pixelsPerUnit), never more than half the shorter side. Without a border: 0.
        public static float CornerRadius(float borderPixels, float pixelsPerUnit, Vector2 size)
        {
            var half = Mathf.Max(0f, Mathf.Min(size.x, size.y) * 0.5f);
            if (borderPixels <= 0f || pixelsPerUnit <= 0f) return 0f;
            return Mathf.Min(borderPixels / pixelsPerUnit, half);
        }

        /// The texture coordinate at a point of the shadow's quad, for a picture drawn from min to max with texture
        /// coordinates uvMin to uvMax: carried on in a straight line past the picture's edges (the shader treats
        /// anything outside uvMin–uvMax as empty).
        public static Vector2 Uv(Vector2 point, Vector2 min, Vector2 max, Vector2 uvMin, Vector2 uvMax)
        {
            var size = max - min;
            var t = new Vector2(size.x != 0f ? (point.x - min.x) / size.x : 0f,
                                size.y != 0f ? (point.y - min.y) / size.y : 0f);
            return new Vector2(Mathf.LerpUnclamped(uvMin.x, uvMax.x, t.x), Mathf.LerpUnclamped(uvMin.y, uvMax.y, t.y));
        }

        /// How far the blur reaches in texture coordinates, for a blur of pixels on screen over a picture drawn size
        /// pixels wide and tall with texture coordinates spanning uvSize.
        public static Vector2 UvRadius(float pixels, Vector2 size, Vector2 uvSize) =>
            new(size.x > 0f ? pixels / size.x * uvSize.x : 0f, size.y > 0f ? pixels / size.y * uvSize.y : 0f);
    }
}
