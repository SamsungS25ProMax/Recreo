using System.Collections.Generic;
using System.IO;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D95 (12 Dec 2026, item 5 of the 9 Dec plan; the beta's F3: "transition from town to level 1, 2 and 3 felt too
    /// quick, they recommend a loading screen"). Builds the loading card on the Systems prefab's dark fade layer, saved
    /// switched off in place, and wires it to SceneLoader. Agreed with the developer on 12 Dec: tap to start, nothing but
    /// the place's name ("Nothing. Keep it simple"), on the plain dark screen; after the first look, the paper only (a
    /// cardboard plate with the level's number above it was removed: "Just the paper UI"). It:
    ///  1. writes the card's three new strings (loading.tap, loading.town, loading.tutorial) in both tables (Malay
    ///     drafts);
    ///  2. builds Systems/Overlay/SceneFade/LoadingCard: a full-screen see-through button (the tap), the place's name on
    ///     the town chips' torn paper in Permanent Marker, a pencil line that draws itself under it while loading (a plain
    ///     tape bar first, "too generic" for the developer), and "Tap to start" in marker pen in its place once loaded;
    ///     and makes SceneFade's CanvasGroup interactable, or the tap button would never work. A child of SceneFade, so
    ///     it fades with the dark screen; the paper is stuck on a little crooked and a little off the middle, the line
    ///     tilted the other way (the 9 Dec look check: no perfectly even, centred layout);
    ///  3. assigns LoadingCardView's slots and SceneLoader → Loading Card, and saves the prefab.
    /// Safe to run again: it rebuilds the card. The look is set by the constants below.
    /// Recreo → Tools → UI kit → Loading card (Systems prefab).
    public static class LoadingCardTool
    {
        const string SystemsPrefab = CursorTool.SystemsPrefab;

        // Canvas units on the Systems overlay (1920 × 1080, matched on width). Positions from the screen's middle.
        static readonly Vector2 PaperPosition = new(10f, 40f);
        static readonly Vector2 PaperSize = new(560f, 212f);   // Paper_Strip is 512 × 194
        const float PaperTilt = 1.2f;
        static readonly Vector4 NameInset = new(44f, 38f, 44f, 38f); // left, bottom, right, top: inside the torn edges
        const float NameMax = 66f, NameMin = 30f;
        static readonly Vector2 LinePosition = new(-8f, -140f);
        static readonly Vector2 LineSize = new(480f, 60f);     // the scribble pictures are 8 : 1
        const float LineTilt = -1.4f;
        static readonly Vector2 HintPosition = new(0f, -150f);
        const float HintSize = 40f;

        // The pencil line. Pencil_Scribble.png is the developer's own scribble (made in Google Flow, Nano Banana, then
        // turned into a white-on-clear mask by ImportScribble); until it exists Build draws the stand-in
        // PH_PencilScribble.png (ASSET_TRACKER), a wavy stroke with graphite grain made here from a fixed seed.
        public const string ScribblePath = UiKitTool.UiFolder + "Pencil_Scribble.png";
        public const string PlaceholderScribblePath = "Assets/_Project/Art/Placeholder/PH_PencilScribble.png";
        const int ScribbleWidth = 1024, ScribbleHeight = 128;

        // V's palette (GAME_SYSTEMS §10.11): ink on the paper; cream on the dark screen, the pencil a little see-through.
        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255);
        static readonly Color32 Cream = new(0xF6, 0xEB, 0xD6, 255);
        static readonly Color Pencil = new Color32(0xF6, 0xEB, 0xD6, 225);

        [MenuItem("Recreo/Tools/UI kit/Loading card (Systems prefab)")]
        static void Menu() => Debug.Log("Loading card: " + Build());

        public static string Build()
        {
            var paper = UiKitTool.LoadSprite(BinChipTool.PaperPath);
            var markerFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(MenuLogoTool.LogoFont);
            if (paper == null || markerFont == null) return "Paper_Strip or Permanent Marker is missing.";
            var scribblePath = File.Exists(ScribblePath) ? ScribblePath : DrawPlaceholderScribble();
            var scribble = UiKitTool.LoadSprite(scribblePath);
            if (scribble == null) return scribblePath + " did not import as a sprite.";
            if (markerFont.TryAddCharacters(UiKitTool.Characters, out _)) EditorUtility.SetDirty(markerFont);
            AssetDatabase.SaveAssetIfDirty(markerFont);

            var strings = UiKitTool.SetStrings(new Dictionary<string, (string ms, string en)>
            {
                { TextKeys.LoadingTap, ("Ketik untuk mula", "Tap to start") },
                { TextKeys.LoadingTown, ("Bandar", "Town") },
                { TextKeys.LoadingTutorial, ("Tutorial", "Tutorial") },
            });
            if (strings != null) return strings;

            var root = PrefabUtility.LoadPrefabContents(SystemsPrefab);
            try
            {
                var loader = root.GetComponent<SceneLoader>();
                var fade = root.transform.Find("Overlay/SceneFade") as RectTransform;
                if (loader == null || fade == null) return "Systems has no SceneLoader or Overlay/SceneFade.";

                // SceneFade's CanvasGroup was saved not interactable, which switches off every button under it: the tap
                // would never register. It holds no other button, and blocksRaycasts (set by SceneLoader) still decides
                // whether it stops clicks.
                var group = fade.GetComponent<CanvasGroup>();
                if (group == null) return "SceneFade has no CanvasGroup.";
                group.interactable = true;

                var old = fade.Find("LoadingCard");
                if (old != null) Object.DestroyImmediate(old.gameObject);

                // 1. The card: the whole screen, so a tap anywhere starts; the button only becomes active once loaded.
                var card = Rect("LoadingCard", fade, typeof(Image), typeof(Button), typeof(UiClickSound), typeof(LoadingCardView));
                card.anchorMin = Vector2.zero; card.anchorMax = Vector2.one;
                card.offsetMin = card.offsetMax = Vector2.zero;
                var catcher = card.GetComponent<Image>();
                catcher.color = Color.clear;
                catcher.raycastTarget = true;
                var button = card.GetComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                button.targetGraphic = catcher;

                // 2. The place's name on the town's torn paper, in marker pen (D92's chips), shrinking to fit one line.
                var paperRt = Rect("Paper", card, typeof(Image));
                Centre(paperRt, PaperPosition, PaperTilt);
                paperRt.sizeDelta = PaperSize;
                var paperImage = paperRt.GetComponent<Image>();
                paperImage.sprite = paper; paperImage.type = Image.Type.Simple; paperImage.raycastTarget = false;
                var place = Text("Name", paperRt, markerFont, NameMax, Ink);
                var placeRt = place.rectTransform;
                placeRt.anchorMin = Vector2.zero; placeRt.anchorMax = Vector2.one;
                placeRt.offsetMin = new Vector2(NameInset.x, NameInset.y);
                placeRt.offsetMax = new Vector2(-NameInset.z, -NameInset.w);
                place.enableAutoSizing = true; place.fontSizeMax = NameMax; place.fontSizeMin = NameMin;
                place.text = "Hentian Bas Kampus"; // Malay, so the prefab reads right in Edit Mode

                // 3. The pencil line, revealed from the left as the scene loads (LoadingCardView sets its fill amount).
                var bar = Rect("PencilLine", card, typeof(Image));
                Centre(bar, LinePosition, LineTilt);
                bar.sizeDelta = LineSize;
                var line = bar.GetComponent<Image>();
                line.sprite = scribble; line.color = Pencil; line.raycastTarget = false;
                line.type = Image.Type.Filled;
                line.fillMethod = Image.FillMethod.Horizontal;
                line.fillOrigin = (int)Image.OriginHorizontal.Left;
                line.fillAmount = 0.6f; // 60 % drawn, so it reads in Edit Mode

                // 4. "Tap to start", where the bar was, switched off until the scene is ready.
                // In marker pen too, not Archivo (the developer, 12 Dec 2026: "Strictly don't use this AI-looking font")
                var hint = Text("TapHint", card, markerFont, HintSize, Cream);
                Centre(hint.rectTransform, HintPosition, 0f);
                hint.rectTransform.sizeDelta = new Vector2(900f, 60f);
                hint.text = "Ketik untuk mula";
                var localized = hint.gameObject.AddComponent<LocalizedText>();
                var lso = new SerializedObject(localized);
                lso.FindProperty("key").stringValue = TextKeys.LoadingTap;
                lso.ApplyModifiedPropertiesWithoutUndo();
                hint.gameObject.SetActive(false);

                var view = card.GetComponent<LoadingCardView>();
                var so = new SerializedObject(view);
                so.FindProperty("paper").objectReferenceValue = paperRt.gameObject;
                so.FindProperty("nameText").objectReferenceValue = place;
                so.FindProperty("bar").objectReferenceValue = bar.gameObject;
                so.FindProperty("line").objectReferenceValue = line;
                so.FindProperty("tapHint").objectReferenceValue = hint;
                so.FindProperty("tapArea").objectReferenceValue = button;
                so.ApplyModifiedPropertiesWithoutUndo();

                var lo = new SerializedObject(loader);
                lo.FindProperty("loadingCard").objectReferenceValue = view;
                lo.ApplyModifiedPropertiesWithoutUndo();

                card.gameObject.SetActive(false); // saved switched off in place; SceneLoader switches it on
                PrefabUtility.SaveAsPrefabAsset(root, SystemsPrefab);
                return $"Systems/Overlay/SceneFade/LoadingCard built and wired to SceneLoader (pencil line: {Path.GetFileName(scribblePath)}); strings loading.tap, loading.town, loading.tutorial";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// Turns the developer's scribble (from Google Flow) into Pencil_Scribble.png: white with the stroke as its alpha,
        /// cropped to the stroke with a little room, so the card can tint it cream. A PNG with a transparent background
        /// keeps its own alpha (the developer, 12 Dec 2026: Nano Banana 3 can make one); graphite on white paper uses the
        /// pencil's darkness. Build uses it from then on (run Build again). The source file stays where it is.
        public static string ImportScribble(string sourcePng)
        {
            if (!File.Exists(sourcePng)) return "no file at " + sourcePng;
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!source.LoadImage(File.ReadAllBytes(sourcePng))) return sourcePng + " is not a PNG or JPG";
            var w = source.width;
            var h = source.height;
            var pixels = source.GetPixels32();
            var alpha = new float[pixels.Length];
            // a transparent background: more than a tenth of the picture see-through
            var clearPixels = 0;
            foreach (var p in pixels) if (p.a < 250) clearPixels++;
            var hasAlpha = clearPixels > pixels.Length / 10;
            // The graphite grain of a transparent picture is in its grey shading, not its alpha (the developer, 12 Dec 2026:
            // "Yes add grain"). The darkness of the stroke's solid pixels is spread between its 5th and 95th percentile,
            // and the lighter grains are drawn fainter (GrainFloor at the lightest), so the cream line keeps the grain.
            float darkLow = 0f, darkHigh = 1f;
            if (hasAlpha)
            {
                var solid = new System.Collections.Generic.List<float>();
                foreach (var p in pixels) if (p.a > 200) solid.Add(Darkness(p));
                if (solid.Count > 20)
                {
                    solid.Sort();
                    darkLow = solid[solid.Count * 5 / 100];
                    darkHigh = solid[solid.Count * 95 / 100];
                }
            }
            int minX = w, minY = h, maxX = -1, maxY = -1;
            for (var i = 0; i < pixels.Length; i++)
            {
                var p = pixels[i];
                if (hasAlpha)
                {
                    var grain = darkHigh - darkLow > 0.02f ? Mathf.Clamp01((Darkness(p) - darkLow) / (darkHigh - darkLow)) : 1f;
                    alpha[i] = p.a / 255f * Mathf.Lerp(GrainFloor, 1f, grain); // its own transparency, with the grain
                }
                else
                {
                    // the paper's near-white goes clear; the darkest graphite is fully drawn
                    alpha[i] = Mathf.Clamp01((Darkness(p) - 0.08f) / 0.55f);
                }
                if (alpha[i] < 0.06f) continue;
                int x = i % w, y = i / w;
                if (x < minX) minX = x; if (x > maxX) maxX = x;
                if (y < minY) minY = y; if (y > maxY) maxY = y;
            }
            Object.DestroyImmediate(source);
            if (maxX < 0) return "no pencil marks found in " + sourcePng;
            const int pad = 8;
            minX = Mathf.Max(0, minX - pad); minY = Mathf.Max(0, minY - pad);
            maxX = Mathf.Min(w - 1, maxX + pad); maxY = Mathf.Min(h - 1, maxY + pad);
            var cw = maxX - minX + 1;
            var ch = maxY - minY + 1;
            var mask = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
            var output = new Color32[cw * ch];
            for (var y = 0; y < ch; y++)
                for (var x = 0; x < cw; x++)
                    output[y * cw + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha[(y + minY) * w + x + minX] * 255f));
            mask.SetPixels32(output);
            mask.Apply();
            File.WriteAllBytes(ScribblePath, mask.EncodeToPNG());
            Object.DestroyImmediate(mask);
            ImportAsLine(ScribblePath, 2048);
            return $"{ScribblePath} made from {sourcePng} ({cw} × {ch}, {(hasAlpha ? "its own transparency" : "graphite on white")}); run Build to use it";
        }

        // How much of the line the lightest graphite grain keeps (the darkest keeps all of it).
        const float GrainFloor = 0.35f;

        static float Darkness(Color32 p) => 1f - (0.299f * p.r + 0.587f * p.g + 0.114f * p.b) / 255f;

        // The stand-in: one stroke left to right, wavy, thicker in the middle and thin at the ends with a small flick
        // up at the end, its edge a little rough and its body streaky like graphite. Fixed seed, so it is the same every
        // time. White with alpha; the card tints it.
        static string DrawPlaceholderScribble()
        {
            var tex = new Texture2D(ScribbleWidth, ScribbleHeight, TextureFormat.RGBA32, false);
            var pixels = new Color32[ScribbleWidth * ScribbleHeight];
            const float left = 24f, right = ScribbleWidth - 24f;
            for (var x = 0; x < ScribbleWidth; x++)
            {
                var t = Mathf.InverseLerp(left, right, x);
                if (x < left || x > right) continue;
                var flick = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.92f, 1f, t));
                var centre = 46f + 14f * t + 11f * Mathf.Sin(6.2832f * (1.3f * t + 0.1f)) + 4f * Mathf.Sin(6.2832f * 3.7f * t)
                             + 22f * flick * flick;
                var pressure = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.05f, t)) * (1f - 0.7f * flick)
                               * (1f + 0.15f * Mathf.Sin(6.2832f * 2.3f * t + 1f));
                var half = Mathf.Max(1.5f, 11f * pressure * (0.88f + 0.24f * Noise(x / 7f, 3.1f)));
                for (var y = 0; y < ScribbleHeight; y++)
                {
                    var edge = half - Mathf.Abs(y - centre);
                    if (edge < -1f) continue;
                    var cover = Mathf.Clamp01(edge / 1.4f + 0.5f);
                    var streak = Noise(x / 16f, y / 1.3f);   // long along the stroke, thin across it
                    var grain = Hash(x, y);
                    var a = cover * Mathf.Lerp(0.35f, 1f, 0.6f * streak + 0.4f * grain);
                    pixels[y * ScribbleWidth + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            File.WriteAllBytes(PlaceholderScribblePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            ImportAsLine(PlaceholderScribblePath, ScribbleWidth);
            return PlaceholderScribblePath;
        }

        // A sprite drawn smaller than its pixels: smooth filtering and mipmaps, no compression (it is a soft mask).
        static void ImportAsLine(string path, int maxSize)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = maxSize;
            importer.SaveAndReimport();
        }

        static float Hash(int x, int y)
        {
            unchecked
            {
                var h = (uint)(x * 374761393 + y * 668265263 + 1013904223);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (h ^ (h >> 16)) / (float)uint.MaxValue;
            }
        }

        static float Noise(float x, float y)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            var a = Mathf.Lerp(Hash(x0, y0), Hash(x0 + 1, y0), fx);
            var b = Mathf.Lerp(Hash(x0, y0 + 1), Hash(x0 + 1, y0 + 1), fx);
            return Mathf.Lerp(a, b, fy);
        }

        static RectTransform Rect(string name, Transform parent, params System.Type[] components)
        {
            var types = new List<System.Type> { typeof(RectTransform), typeof(CanvasRenderer) };
            types.AddRange(components);
            var go = new GameObject(name, types.ToArray());
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        static void Centre(RectTransform rt, Vector2 position, float tilt)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.localRotation = Quaternion.Euler(0f, 0f, tilt);
        }

        static TextMeshProUGUI Text(string name, Transform parent, TMP_FontAsset font, float size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSharedMaterial = font.material;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            return text;
        }
    }
}
