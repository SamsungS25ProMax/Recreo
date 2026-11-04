using NUnit.Framework;
using Recreo.Common;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Tests
{
    /// The menu look's rules that are plain maths (D59): which shadow shape an element gets, its corner radius, and
    /// how the blurred-picture shadow maps texture coordinates. The look itself is checked by eye in Play Mode.
    public class UiLookTests
    {
        [Test]
        public void AutoShape_SlicedIsARoundedRect_SimpleIsTheSprite_NoPictureIsARect()
        {
            Assert.AreEqual(UiShadowGeometry.Shape.RoundedRect, UiShadowGeometry.AutoShape(true, true));
            Assert.AreEqual(UiShadowGeometry.Shape.Sprite, UiShadowGeometry.AutoShape(true, false));
            Assert.AreEqual(UiShadowGeometry.Shape.RoundedRect, UiShadowGeometry.AutoShape(false, false));
        }

        [Test]
        public void CornerRadius_IsTheBorderAsDrawn()
        {
            // A 32-pixel border drawn at 2 picture pixels per screen pixel is a 16-pixel corner.
            Assert.AreEqual(16f, UiShadowGeometry.CornerRadius(32f, 2f, new Vector2(300f, 100f)), 1e-4f);
        }

        [Test]
        public void CornerRadius_NeverMoreThanHalfTheShorterSide_AndZeroWithoutABorder()
        {
            Assert.AreEqual(20f, UiShadowGeometry.CornerRadius(200f, 1f, new Vector2(300f, 40f)), 1e-4f);
            Assert.AreEqual(0f, UiShadowGeometry.CornerRadius(0f, 1f, new Vector2(300f, 40f)));
            Assert.AreEqual(0f, UiShadowGeometry.CornerRadius(10f, 0f, new Vector2(300f, 40f)));
        }

        [Test]
        public void Uv_MatchesThePictureInside_AndCarriesOnPastItsEdges()
        {
            var min = new Vector2(0f, 0f);
            var max = new Vector2(100f, 50f);
            var uvMin = new Vector2(0.2f, 0.4f);
            var uvMax = new Vector2(0.6f, 0.8f);
            AssertVector(uvMin, UiShadowGeometry.Uv(min, min, max, uvMin, uvMax));
            AssertVector(uvMax, UiShadowGeometry.Uv(max, min, max, uvMin, uvMax));
            // 10 pixels left of the picture is a tenth of its width, so 0.04 below its first texture coordinate.
            AssertVector(new Vector2(0.16f, 0.4f), UiShadowGeometry.Uv(new Vector2(-10f, 0f), min, max, uvMin, uvMax));
        }

        [Test]
        public void UvRadius_IsTheBlurInTextureUnits()
        {
            AssertVector(new Vector2(0.04f, 0.08f),
                UiShadowGeometry.UvRadius(10f, new Vector2(100f, 50f), new Vector2(0.4f, 0.4f)));
        }

        [Test]
        public void Config_WithoutAProfile_HasPostProcessingOff()
        {
            var look = ScriptableObject.CreateInstance<UiLookConfig>();
            try
            {
                Assert.IsFalse(look.PostProcessing, "with no Volume profile there is nothing to show");
                Assert.IsTrue(look.UiShadows && look.Vignette && look.Gradient && look.Menu3DBins, "the other effects ship on");
            }
            finally
            {
                Object.DestroyImmediate(look);
            }
        }

        static void AssertVector(Vector2 expected, Vector2 actual)
        {
            Assert.AreEqual(expected.x, actual.x, 1e-4f, "x");
            Assert.AreEqual(expected.y, actual.y, 1e-4f, "y");
        }
    }
}
