using NUnit.Framework;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Tests
{
    /// D66: which diorama preset a device gets (the light one in the browser and on Android).
    public class DioramaConfigTests
    {
        DioramaConfig config;

        [SetUp] public void SetUp() => config = ScriptableObject.CreateInstance<DioramaConfig>();
        [TearDown] public void TearDown() => Object.DestroyImmediate(config);

        [Test]
        public void WebAndAndroid_GetThePcPreset_ByDefault()
        {
            Assert.IsTrue(config.WebAndAndroidUsePcLook, "the developer's choice, 14 Nov 2026");
            Assert.AreSame(config.Pc, config.PresetFor(RuntimePlatform.WebGLPlayer, false));
            Assert.AreSame(config.Pc, config.PresetFor(RuntimePlatform.Android, false));
        }

        [Test]
        public void WebAndAndroid_GetTheLightPreset_WhenTheSwitchIsOff()
        {
            var so = new UnityEditor.SerializedObject(config);
            so.FindProperty("webAndAndroidUsePcLook").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.AreSame(config.Light, config.PresetFor(RuntimePlatform.WebGLPlayer, false));
            Assert.AreSame(config.Light, config.PresetFor(RuntimePlatform.Android, false));
            Assert.AreSame(config.Pc, config.PresetFor(RuntimePlatform.WindowsPlayer, false), "a PC is never affected");
        }

        [Test]
        public void WindowsAndTheEditor_GetThePcPreset()
        {
            Assert.AreSame(config.Pc, config.PresetFor(RuntimePlatform.WindowsPlayer, false));
            Assert.AreSame(config.Pc, config.PresetFor(RuntimePlatform.WindowsEditor, true));
        }

        [Test]
        public void TheLightPreset_IsCheaperThanThePcOne()
        {
            Assert.Less(config.Light.RefreshPerSecond, config.Pc.RefreshPerSecond);
            Assert.IsFalse(config.Light.Bloom, "no bloom on Web/Android");
            Assert.IsFalse(config.Light.Shadows, "no shadows on Web/Android");
            Assert.IsTrue(config.Pc.Bloom);
        }

        [Test]
        public void TheLightPreset_DrawsASmallerPicture_AndAntiAliasingIsAValidCount()
        {
            Assert.Less(config.Light.Resolution, config.Pc.Resolution);
            Assert.AreEqual(Mathf.RoundToInt(config.Pc.Resolution * 16f / 9f), config.Pc.Width, "the picture is 16:9");
            foreach (var preset in new[] { config.Pc, config.Light })
                CollectionAssert.Contains(new[] { 1, 2, 4, 8 }, preset.AntiAliasing);
        }

        [TestCase("Menu")]
        [TestCase("Campus")]
        [TestCase("Kitchen")]
        [TestCase("GotongRoyong")]
        public void EveryDiorama_HasItsOwnFog_ThatEndsAfterItStarts(string diorama)
        {
            var fog = config.LookFor(diorama);
            Assert.IsNotNull(fog, $"{diorama} has no fog settings.");
            Assert.Greater(fog.FogEnd, fog.FogStart);
            Assert.That(fog.FogStrength, Is.InRange(0f, 1f));
        }

        [Test]
        public void AnUnknownDiorama_HasNoFog() => Assert.IsNull(config.LookFor("Nowhere"));

        // 10 Nov 2026: the kitchen's ceiling fan (objects named Spin_*).
        [Test]
        public void TheFan_TurnsSlowlyByDefault() => Assert.That(config.FanSpeed, Is.InRange(0.1f, 1f));

        // 10 Nov 2026: a diorama with a fast-moving part can be drawn more often than the preset (Refresh Boost).
        [Test]
        public void ADiorama_IsDrawnAtThePresetsRate_UnlessItIsBoosted()
        {
            Assert.AreEqual(1f, new DioramaLook().RefreshBoost, "a new look is not boosted");
            Assert.AreEqual(config.Pc.RefreshPerSecond, config.RefreshFor("Menu", config.Pc));
            Assert.AreEqual(config.Light.RefreshPerSecond, config.RefreshFor("Nowhere", config.Light), "no look = the preset");
        }

        [Test]
        public void TheSavedKitchen_IsDrawnTwiceAsOften_AndNeverAboveTheLimit()
        {
            var saved = UnityEditor.AssetDatabase.LoadAssetAtPath<DioramaConfig>("Assets/_Project/Data/Config/DioramaConfig.asset");
            Assert.IsNotNull(saved);
            Assert.AreEqual(2f, saved.LookFor("Kitchen").RefreshBoost, "the kitchen's fan needs the extra draws");
            Assert.AreEqual(1f, saved.LookFor("Menu").RefreshBoost);
            Assert.AreEqual(Mathf.Min(DioramaConfig.MaxRefreshPerSecond, saved.Pc.RefreshPerSecond * 2f), saved.RefreshFor("Kitchen", saved.Pc));
            Assert.LessOrEqual(saved.RefreshFor("Kitchen", new DioramaPreset(30f, true, true, 1080, 4, true)), DioramaConfig.MaxRefreshPerSecond);
        }

        // 10 Nov 2026: an image in a picture frame fills it without stretching. A wider image loses its sides, a
        // taller one its top and bottom; what shows always has the frame's own shape.
        [TestCase(2.0f, 1.5f)]
        [TestCase(0.75f, 1.5f)]
        [TestCase(1.5f, 1.5f)]
        public void APicture_FillsItsFrame_WithoutStretching(float imageAspect, float frameAspect)
        {
            var tiling = DioramaLook.PictureTiling(imageAspect, frameAspect, 1f, Vector2.zero);
            Assert.That(tiling.x, Is.InRange(0.01f, 1f));
            Assert.That(tiling.y, Is.InRange(0.01f, 1f));
            Assert.AreEqual(1f, Mathf.Max(tiling.x, tiling.y), 1e-4f, "One side of the image is used in full.");
            Assert.AreEqual(frameAspect, imageAspect * tiling.x / tiling.y, 1e-3f, "The part shown has the frame's shape.");
            Assert.AreEqual(0.5f, tiling.z + tiling.x * 0.5f, 1e-4f, "Centred across.");
            Assert.AreEqual(0.5f, tiling.w + tiling.y * 0.5f, 1e-4f, "Centred up and down.");
        }

        [Test]
        public void APicturesZoomAndOffset_StayInsideTheImage()
        {
            foreach (var offset in new[] { new Vector2(-1f, -1f), new Vector2(1f, 1f), new Vector2(5f, -5f) })
            {
                var tiling = DioramaLook.PictureTiling(2f, 1.5f, 2f, offset);
                Assert.GreaterOrEqual(tiling.z, -1e-4f);
                Assert.GreaterOrEqual(tiling.w, -1e-4f);
                Assert.LessOrEqual(tiling.z + tiling.x, 1f + 1e-4f);
                Assert.LessOrEqual(tiling.w + tiling.y, 1f + 1e-4f);
            }
        }

        // The saved asset (Configuration → Visual Effects) has fog for every diorama, so a scene never loses its haze.
        [Test]
        public void TheSavedConfig_HasFogForEveryDiorama()
        {
            var saved = UnityEditor.AssetDatabase.LoadAssetAtPath<DioramaConfig>("Assets/_Project/Data/Config/DioramaConfig.asset");
            Assert.IsNotNull(saved);
            foreach (var name in new[] { "Menu", "Campus", "Kitchen", "GotongRoyong" })
                Assert.IsNotNull(saved.LookFor(name), $"DioramaConfig.asset has no fog for {name}.");
        }

        [Test]
        public void StylisedEnvironment_SuppressesCloudShadowsIndoors_AndZeroesAllEffectsWhenOff()
        {
            Assert.IsTrue(config.StylisedEnvironment);
            Assert.Greater(config.CloudShadowFor("Menu"), 0f, "outdoor town gets cloud shadows");
            Assert.Greater(config.CloudShadowFor("Campus"), 0f, "outdoor campus gets cloud shadows");
            Assert.AreEqual(0f, config.CloudShadowFor("Kitchen"), "indoor kitchen must not have cloud shadows");
            Assert.AreEqual(0f, config.CloudShadowFor("Practice"), "indoor practice room must not have cloud shadows");
            Assert.Greater(config.ColoredInk, 0f);
            Assert.Greater(config.PaperGrain, 0f);
            Assert.Greater(config.HatchStrength, 0f);
            Assert.Greater(config.ShadowCrispness, 0f);
            Assert.Greater(config.OutlineBoost, 1f);

            var so = new UnityEditor.SerializedObject(config);
            so.FindProperty("stylisedEnvironment").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.AreEqual(0f, config.WarmSunStrength);
            Assert.AreEqual(0f, config.CoolShadowStrength);
            Assert.AreEqual(0f, config.HatchStrength);
            Assert.AreEqual(0f, config.ShadowCrispness);
            Assert.AreEqual(1f, config.OutlineBoost);
            Assert.AreEqual(0f, config.CloudShadowFor("Menu"));
            Assert.AreEqual(0f, config.GroundBounceAO);
            Assert.AreEqual(0f, config.PaperGrain);
            Assert.AreEqual(0f, config.ColoredInk);
        }
    }
}
