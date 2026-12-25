using NUnit.Framework;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Tests
{
    /// D66: the dioramas' presets, one for each graphics quality (D105).
    public class DioramaConfigTests
    {
        DioramaConfig config;

        [SetUp] public void SetUp() => config = ScriptableObject.CreateInstance<DioramaConfig>();
        [TearDown] public void TearDown() => Object.DestroyImmediate(config);

        [Test]
        public void EachGraphicsLevel_GetsItsPreset()
        {
            Assert.AreSame(config.Light, config.PresetFor(GraphicsLevel.Low));
            Assert.AreSame(config.Medium, config.PresetFor(GraphicsLevel.Medium));
            Assert.AreSame(config.Pc, config.PresetFor(GraphicsLevel.High, phone: false));
            Assert.AreSame(config.Medium, config.PresetFor(GraphicsLevel.High, phone: true));
        }

        [TestCase(true, 12000, "Adreno (TM) 735", GraphicsLevel.Medium)]
        [TestCase(true, 4000, "Mali-G52", GraphicsLevel.Low)]
        [TestCase(true, 11300, "Adreno (TM) 830", GraphicsLevel.High)]
        [TestCase(true, 7300, "Samsung Xclipse 940", GraphicsLevel.High)]
        [TestCase(true, 7300, "Adreno (TM) 619", GraphicsLevel.Medium)]
        [TestCase(true, 7300, "Adreno (TM) 720", GraphicsLevel.Medium)]
        [TestCase(true, 5600, "Adreno (TM) 730", GraphicsLevel.Medium)]
        [TestCase(false, 16000, "NVIDIA GeForce RTX 2050", GraphicsLevel.High)]
        [TestCase(false, 16000, "AMD Radeon RX 6600", GraphicsLevel.High)]
        [TestCase(false, 32000, "AMD Radeon(TM) Graphics", GraphicsLevel.Medium)]
        [TestCase(false, 8000, "Intel(R) UHD Graphics 620", GraphicsLevel.Medium)]
        public void TheFirstStart_PicksALevelForTheDevice(bool phone, int memory, string graphics, GraphicsLevel expected) =>
            Assert.AreEqual(expected, GraphicsSetting.DefaultLevel(phone, memory, graphics));

        [Test]
        public void EveryGraphicsLevel_IsAQualityLevel_WithItsOwnPipeline()
        {
            var pipelines = new System.Collections.Generic.HashSet<Object>();
            foreach (var level in System.Enum.GetNames(typeof(GraphicsLevel)))
            {
                var index = System.Array.IndexOf(QualitySettings.names, level);
                Assert.GreaterOrEqual(index, 0, level + " is missing (Recreo → Tools → Graphics quality)");
                Assert.IsTrue(pipelines.Add(QualitySettings.GetRenderPipelineAssetAt(index)), level + " shares a URP asset");
            }
        }

        [Test]
        public void TheLightPreset_IsCheaperThanThePcOne()
        {
            Assert.Less(config.Light.RefreshPerSecond, config.Pc.RefreshPerSecond);
            Assert.IsFalse(config.Light.Bloom, "no bloom on Low");
            Assert.IsFalse(config.Light.Shadows, "no shadows on Low");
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

        [TestCase(768, 1080)]
        [TestCase(1080, 1080)]
        [TestCase(1200, 1200)]
        [TestCase(1440, 1440)]
        [TestCase(2160, 1440)]
        public void ThePicture_IsNoLargerThanTheScreen(int screen, int expected)
        {
            Assert.AreEqual(expected, config.Pc.HeightFor(screen));
            Assert.AreEqual(720, config.Light.HeightFor(screen));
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

        // D113: the style is only a switch, so going to Painted Cartoon and back leaves Comic Ink as it was.
        [Test]
        public void EnvironmentStyle_SwitchesAndBack_WithoutChangingComicInk()
        {
            Assert.AreEqual(1, config.StyleIndex, "Comic Ink");
            var hatch = config.HatchStrength;
            var key = config.StylisedKey;

            var so = new UnityEditor.SerializedObject(config);
            so.FindProperty("environmentStyle").enumValueIndex = (int)EnvironmentStyle.PaintedCartoon;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(2, config.StyleIndex, "Painted Cartoon");
            Assert.AreNotEqual(key, config.StylisedKey, "the rigs must notice the switch");
            Assert.Greater(config.DriftingShadeFor("Menu"), 0f);
            Assert.AreEqual(0f, config.DriftingShadeFor("Kitchen"), "no leafy shade indoors");
            Assert.Less(config.PaintedShadowStrengthFor("Kitchen"), config.PaintedShadowStrengthFor("Menu"), "softer shadows indoors");

            so.FindProperty("environmentStyle").enumValueIndex = (int)EnvironmentStyle.ComicInk;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(1, config.StyleIndex);
            Assert.AreEqual(hatch, config.HatchStrength);
            Assert.AreEqual(key, config.StylisedKey);

            so.FindProperty("stylisedEnvironment").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.AreEqual(0, config.StyleIndex, "the original look");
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
