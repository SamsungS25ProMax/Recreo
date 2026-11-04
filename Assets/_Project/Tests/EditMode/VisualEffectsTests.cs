using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Recreo.Tests
{
    /// The visual effects' rules that are plain maths (D58): how much bigger the 3D pictures are drawn, and the studio
    /// reflection's colours. The look itself is checked by eye in Play Mode.
    public class VisualEffectsTests
    {
        VisualEffectsConfig effects;

        [SetUp]
        public void SetUp() => effects = ScriptableObject.CreateInstance<VisualEffectsConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(effects);

        void Set(string field, System.Action<SerializedProperty> change)
        {
            var so = new SerializedObject(effects);
            change(so.FindProperty(field));
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void PictureScale_IsTheSettingWithSharperPicturesOn()
        {
            Set("pictureScale", p => p.floatValue = 2f);
            Assert.AreEqual(2f, effects.PictureScale);
        }

        [Test]
        public void PictureScale_IsOneWithSharperPicturesOff()
        {
            Set("pictureScale", p => p.floatValue = 2f);
            Set("sharperPictures", p => p.boolValue = false);
            Assert.AreEqual(1f, effects.PictureScale);
        }

        [Test]
        public void SelectedStyle_WithNoStyles_IsNone_AndAPickOutsideTheListIsKeptInside()
        {
            Assert.IsNull(effects.SelectedStyle, "no styles: Recreo Toon is used");
            Assert.AreEqual(0, effects.SelectedStyleIndex);

            var so = new SerializedObject(effects);
            var styles = so.FindProperty("styles");
            styles.arraySize = 2;
            styles.GetArrayElementAtIndex(0).FindPropertyRelative("name").stringValue = "A";
            styles.GetArrayElementAtIndex(1).FindPropertyRelative("name").stringValue = "B";
            so.FindProperty("selectedStyle").intValue = 7;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(1, effects.SelectedStyleIndex);
            Assert.AreEqual("B", effects.SelectedStyle.Name);
        }

        [Test]
        public void ToonShading_IsOffWithoutAShader()
        {
            // A config made in code has no shader, so the models keep their own materials instead of breaking.
            Assert.IsFalse(effects.ToonShading);
        }

        [Test]
        public void Studio_CeilingIsBrighterThanTheFloor()
        {
            var up = StudioReflection.ColourFor(Vector3.up, effects);
            var down = StudioReflection.ColourFor(Vector3.down, effects);
            Assert.Greater(up.grayscale, down.grayscale);
        }

        [Test]
        public void Studio_WithoutSoftBoxes_IsTheSetColours()
        {
            Set("softBoxBrightness", p => p.floatValue = 0f);
            AssertColour(effects.StudioCeiling, StudioReflection.ColourFor(Vector3.up, effects));
            AssertColour(effects.StudioWalls, StudioReflection.ColourFor(Vector3.right, effects));
            AssertColour(effects.StudioFloor, StudioReflection.ColourFor(Vector3.down, effects));
        }

        [Test]
        public void Studio_SoftBoxAboveIsWhite_AndColoursAreOpaque()
        {
            var top = StudioReflection.ColourFor(new Vector3(0f, 0.95f, -0.3f), effects);
            AssertColour(Color.white, top);
            Assert.AreEqual(1f, StudioReflection.ColourFor(Vector3.zero, effects).a, "a zero direction still gives a colour");
        }

        static void AssertColour(Color expected, Color actual)
        {
            Assert.AreEqual(expected.r, actual.r, 0.01f, "red");
            Assert.AreEqual(expected.g, actual.g, 0.01f, "green");
            Assert.AreEqual(expected.b, actual.b, 0.01f, "blue");
        }
    }
}
