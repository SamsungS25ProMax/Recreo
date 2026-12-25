using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.MainMenu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds the credits (D82, 2 Dec 2026) in the open MainMenu scene: Recreo → Tools → Credits → Build credits.
    /// Safe to run again (it rebuilds what it made). It makes or updates:
    /// - the credits text in both string tables (keys menu.credits and credits.*; Malay values are drafts for the
    ///   developer; the names in credits.team.body are placeholders until the developer gives them);
    /// - MainMenuCanvas/IconButtons/InfoButton: a copy of SettingsButton with the "i" icon (Art/UI/Px_IconInfo.png, drawn
    ///   in Figma) and its own tooltip, left of the Recycling Guide; the row's five buttons are moved to fit;
    /// - MainMenuCanvas/CreditsPanel: a copy of ModePanel (dark layer, PopupPanel, kraft card, stencil title plate, close
    ///   button) with a scrolling list (Scroll/Viewport/Content: a heading and a body text per section, and a slim
    ///   scrollbar), 1240 × 740 just below the middle, saved switched off;
    /// - MainMenuView's credits slots. Then it saves the scene.
    /// The text itself is edited in the string tables (Data/Localization), not here: running this again sets it back.
    public static class CreditsTool
    {
        const string IconPath = UiKitTool.UiFolder + "Px_IconInfo.png";
        const string IconTemplatePath = UiKitTool.UiFolder + "Px_IconGear.png";
        // D96 (13 Dec 2026): the headings in marker pen, the rest in Patrick Hand (was Archivo Bold and Medium).
        const string HeadingFont = MenuLogoTool.LogoFont;
        const string BodyFont = UiKitTool.BodyFont;

        // V's palette (CardboardKitTool, GAME_SYSTEMS §10.11)
        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255), Muted = new(0x6A, 0x56, 0x42, 255),
            Track = new(0xC1, 0xA4, 0x7E, 255);

        // The icon row (IconButtons, top right): five 110 px buttons, 140 px apart, left to right.
        static readonly string[] IconRow = { "InfoButton", "RecyclingGuideButton", "AchievementsButton", "LeaderboardButton", "SettingsButton" };
        const float IconStep = 140f, IconRight = -65f, IconRowHeight = 130f;

        // The sections of the list, top to bottom: (heading key or null, body key). The text is in Strings().
        static readonly (string heading, string body)[] Sections =
        {
            (null, "credits.intro"),
            ("credits.team.heading", "credits.team.body"),
            ("credits.models.heading", "credits.models.body"),
            ("credits.motion.heading", "credits.motion.body"),
            ("credits.fonts.heading", "credits.fonts.body"),
            ("credits.sound.heading", "credits.sound.body"),
            ("credits.code.heading", "credits.code.body"),
            ("credits.tools.heading", "credits.tools.body"),
            (null, "credits.thanks"),
            (null, "credits.claude"),
        };

        [MenuItem("Recreo/Tools/Credits/Build credits (MainMenu, open scene)")]
        static void BuildMenu() => Debug.Log("Credits: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "MainMenu") return "open the MainMenu scene first";

            var report = new List<string>();
            var strings = Strings();
            report.Add(UiKitTool.SetStrings(strings) ?? "strings set");

            var view = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MainMenuView>(true)).FirstOrDefault();
            if (view == null) return string.Join("; ", report) + "; MainMenuView not found";
            var canvas = view.transform;
            var icons = canvas.Find("IconButtons") as RectTransform;
            var settings = canvas.Find("IconButtons/SettingsButton");
            // The pop-up was first copied from the mode card (ModePanel); D93 (10 Dec 2026) removed that card, so a rebuild
            // copies the credits' own panel instead.
            var modePanel = canvas.Find("ModePanel") ?? canvas.Find("CreditsPanel");
            if (icons == null || settings == null || modePanel == null)
                return string.Join("; ", report) + "; IconButtons, IconButtons/SettingsButton or CreditsPanel not found";

            var icon = ImportIcon(report);
            var infoButton = BuildInfoButton(icons, settings, icon, report);
            var (panel, close, scroll) = BuildPanel(canvas, modePanel, strings, report);

            var so = new SerializedObject(view);
            so.FindProperty("creditsButton").objectReferenceValue = infoButton;
            so.FindProperty("creditsPanel").objectReferenceValue = panel;
            so.FindProperty("creditsCloseButton").objectReferenceValue = close;
            so.FindProperty("creditsScroll").objectReferenceValue = scroll;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            return string.Join("; ", report);
        }

        // ---------------------------------------------------------------- the "i" button

        /// Px_IconInfo.png (exported from Figma, white on transparent) gets the same import settings as the other icons.
        static Sprite ImportIcon(List<string> report)
        {
            var importer = AssetImporter.GetAtPath(IconPath) as TextureImporter;
            var template = AssetImporter.GetAtPath(IconTemplatePath) as TextureImporter;
            if (importer == null || template == null) { report.Add("Px_IconInfo.png or Px_IconGear.png missing"); return null; }
            var settings = new TextureImporterSettings();
            template.ReadTextureSettings(settings);
            importer.SetTextureSettings(settings);
            importer.textureCompression = template.textureCompression;
            importer.SaveAndReimport();
            return UiKitTool.LoadSprite(IconPath);
        }

        static Button BuildInfoButton(RectTransform icons, Transform settings, Sprite icon, List<string> report)
        {
            var old = icons.Find("InfoButton");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var copy = Object.Instantiate(settings.gameObject, icons);
            Undo.RegisterCreatedObjectUndo(copy, "Credits info button");
            copy.name = "InfoButton";
            copy.transform.SetAsFirstSibling();

            var image = copy.transform.Find("Icon")?.GetComponent<Image>();
            if (image != null && icon != null) image.sprite = icon;
            var label = copy.transform.Find("Tooltip/Label");
            if (label != null)
            {
                SetLocalized(label.gameObject, "menu.credits");
                label.GetComponent<TMP_Text>().text = "Kredit";
            }

            // The row is laid out by hand (no layout group): the container grows to the left, each button keeps its place.
            Undo.RecordObject(icons, "Icon row");
            icons.sizeDelta = new Vector2(IconRow.Length * IconStep, IconRowHeight);
            for (var i = 0; i < IconRow.Length; i++)
            {
                if (!(icons.Find(IconRow[i]) is RectTransform button)) { report.Add(IconRow[i] + " not found"); continue; }
                Undo.RecordObject(button, "Icon row");
                button.anchoredPosition = new Vector2(IconRight - (IconRow.Length - 1 - i) * IconStep, button.anchoredPosition.y);
            }

            var result = copy.GetComponent<Button>();
            result.onClick = new Button.ButtonClickedEvent();   // the copy keeps none of the Settings button's listeners
            report.Add("InfoButton made");
            return result;
        }

        // ---------------------------------------------------------------- the pop-up

        static (GameObject panel, Button close, ScrollRect scroll) BuildPanel(Transform canvas, Transform modePanel,
            Dictionary<string, (string ms, string en)> strings, List<string> report)
        {
            var old = canvas.Find("CreditsPanel");
            var panel = Object.Instantiate(modePanel.gameObject, canvas);   // copied before the old panel goes (it may be the template)
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            Undo.RegisterCreatedObjectUndo(panel, "Credits panel");
            panel.name = "CreditsPanel";
            panel.transform.SetAsLastSibling();

            var card = panel.transform.Find("Card") as RectTransform;
            if (card == null) { report.Add("ModePanel/Card not found"); return (panel, null, null); }
            // 740 high and 40 below the middle: the card's top stays under the icon row (its bottom edge is 150 from the
            // top of the screen), also on a 19.5:9 phone where the canvas is only about 980 high.
            card.sizeDelta = new Vector2(1240f, 740f);
            card.anchoredPosition = new Vector2(0f, -40f);
            foreach (var name in new[] { "JourneyButton", "ChallengeButton", "Scroll" })   // Scroll: when copied from the credits
            {
                var child = card.Find(name);
                if (child != null) Object.DestroyImmediate(child.gameObject);
            }

            var title = card.Find("TitlePlate/Title");
            if (title != null)
            {
                SetLocalized(title.gameObject, "credits.title");
                title.GetComponent<TMP_Text>().text = strings["credits.title"].ms;
            }

            var close = card.Find("CloseButton")?.GetComponent<Button>();
            if (close != null)
            {
                close.onClick = new Button.ButtonClickedEvent();
                close.transform.SetAsLastSibling();   // drawn over the list
            }

            var scroll = BuildList(card, strings);
            panel.SetActive(false);   // saved switched off; MainMenuView.ShowCredits opens it
            report.Add("CreditsPanel made");
            return (panel, close, scroll);
        }

        /// Card/Scroll (ScrollRect) → Viewport (RectMask2D, a clear Image that catches drags) → Content (a vertical
        /// layout that grows with its text), and a slim ink scrollbar on a kraft track at the right.
        static ScrollRect BuildList(RectTransform card, Dictionary<string, (string ms, string en)> strings)
        {
            var headingFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(HeadingFont);
            var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyFont);

            var scrollRect = Rect("Scroll", card);
            Stretch(scrollRect, new Vector2(70f, 46f), new Vector2(-70f, -168f));
            var scroll = scrollRect.gameObject.AddComponent<ScrollRect>();

            var viewport = Rect("Viewport", scrollRect);
            Stretch(viewport, Vector2.zero, new Vector2(-40f, 0f));
            var catcher = viewport.gameObject.AddComponent<Image>();
            catcher.color = new Color(1f, 1f, 1f, 0f);   // clear: it only catches drags between the lines
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(4, 4, 4, 24);
            layout.spacing = 6f;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            foreach (var (heading, body) in Sections)
            {
                if (heading != null)
                    Text(heading, content, heading, strings[heading].ms, headingFont, 34f, Ink, TextAlignmentOptions.Left, 22f);
                // the intro and the thanks, centred, were Archivo Bold: Patrick Hand in its drawn bold now (D96)
                var centred = heading == null;
                var bodyText = Text(body, content, body, strings[body].ms, bodyFont, UiKitTool.BodySize(centred ? 30f : 26f),
                    Ink, centred ? TextAlignmentOptions.Center : TextAlignmentOptions.Left, centred ? 14f : 0f);
                bodyText.lineSpacing = UiKitTool.BodyLineSpacing;
                if (centred) bodyText.fontStyle |= FontStyles.Bold;
            }

            // the scrollbar: a kraft track the height of the list, a muted brown handle (ink was too heavy beside the text)
            var bar = Rect("Scrollbar", scrollRect);
            bar.anchorMin = new Vector2(1f, 0f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(1f, 0.5f);
            bar.anchoredPosition = Vector2.zero;
            bar.sizeDelta = new Vector2(14f, 0f);
            var track = bar.gameObject.AddComponent<Image>();
            track.color = Track;
            var area = Rect("Sliding Area", bar);
            Stretch(area, Vector2.zero, Vector2.zero);
            var handle = Rect("Handle", area);
            Stretch(handle, Vector2.zero, Vector2.zero);
            var handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.color = Muted;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = handle;
            scrollbar.targetGraphic = handleImage;
            var colours = scrollbar.colors;
            colours.highlightedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colours.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
            scrollbar.colors = colours;

            scroll.content = content;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.elasticity = 0.1f;
            scroll.inertia = true;
            scroll.scrollSensitivity = 40f;   // one mouse-wheel step moves about a line and a half
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            return scroll;
        }

        static TextMeshProUGUI Text(string name, RectTransform parent, string key, string value, TMP_FontAsset font, float size,
            Color colour, TextAlignmentOptions alignment, float spaceAbove)
        {
            var rect = Rect(name, parent);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) text.font = font;
            text.fontSize = size;
            text.color = colour;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.paragraphSpacing = 10f;
            text.margin = new Vector4(0f, spaceAbove, 0f, 0f);
            text.raycastTarget = false;
            text.text = value;   // the Malay text, so the scene reads right in Edit Mode; LocalizedText sets the language
            SetLocalized(rect.gameObject, key);
            return text;
        }

        // ---------------------------------------------------------------- the text (both string tables)

        /// Every line of the credits, Malay first (the drafts are for the developer to review) and English. Names, titles,
        /// links and licence names stay untranslated. The sources: Assets/ThirdParty/*/SOURCE.md, DEVELOPMENT_LOG §A8,
        /// REPORT_CHANGES U106a–i and Packages/manifest.json.
        internal static Dictionary<string, (string ms, string en)> Strings() => new()
        {
            { "menu.credits", ("Kredit", "Credits") },
            { "credits.title", ("Kredit", "Credits") },
            { "credits.intro", ("Recreo: permainan mengasing sisa untuk orang dewasa di Malaysia.",
                "Recreo: a waste-sorting game for adults in Malaysia.") },

            { "credits.team.heading", ("Dibangunkan oleh", "Made by") },
            // The names as they appear on the report's title and approval pages (the developer, 6 Dec 2026: "Use the one inside the report").
            { "credits.team.body", (
                "Pembangun: Amirul Hamizan bin Asmat\nPenyelia: Encik Syamsul Ariffin bin Yahaya\nProjek Tahun Akhir, Ijazah Sarjana Muda Sains Komputer (Kepujian) Pengkomputeran Multimedia, Fakulti Sains Komputer dan Matematik, Universiti Teknologi MARA (UiTM)",
                "Developer: Amirul Hamizan bin Asmat\nSupervisor: Mr. Syamsul Ariffin bin Yahaya\nFinal Year Project, Bachelor of Computer Science (Hons.) Multimedia Computing, Faculty of Computer and Mathematical Sciences, Universiti Teknologi MARA (UiTM)") },

            { "credits.models.heading", ("Model 3D", "3D models") },
            // The two CC BY 4.0 models must be credited (title, creator, source, licence, changes): don't drop them.
            { "credits.models.body", (
                "“Free Low Poly Forest” (skfb.ly/oq6IA) oleh purepoly, berlesen CC BY 4.0, diubah suai: pokok dan rumput di pekan.\n" +
                "“Old red bicycle” (sketchfab.com/3d-models/old-red-bicycle-577376dfd2f142359dbac143a49a2489) oleh patrakeevasveta, berlesen CC BY 4.0, diubah suai: basikal di pekan.\n" +
                "“Painted Wooden Cabinet” dan “Painted Wooden Shelves” oleh Kirill Sannikov (polyhaven.com), CC0: Bilik Latihan.\n" +
                "“Island Tree 02”, “Celandine 01”, “Dandelion 01” dan “Fern 02” oleh Rob Tuytel dan Rico Cilliers, “Flower Gazania” oleh James Ray Cock dan Jenelle van Heerden, “Periwinkle Plant” oleh Amal Kumar, “Wooden Lantern 01” oleh James Ray Cock dan “Rock Moss Set 01” oleh Kless Gyzen (polyhaven.com), CC0, diringankan untuk permainan: pokok, bunga, paku-pakis, tanglung dan batu di pulau langit.\n" +
                "Tekstur batu, rumput, bumbung, kayu dan denai oleh Rob Tuytel, Charlotte Baglioni dan Amal Kumar (polyhaven.com), CC0: pulau langit.\n" +
                "CC BY 4.0: creativecommons.org/licenses/by/4.0\n" +
                "Model 3D lain, pekan, pulau langit dan bilik-bilik dibuat untuk Recreo dalam Blender.",
                "“Free Low Poly Forest” (skfb.ly/oq6IA) by purepoly, licensed under CC BY 4.0, modified: the town's trees and grass.\n" +
                "“Old red bicycle” (sketchfab.com/3d-models/old-red-bicycle-577376dfd2f142359dbac143a49a2489) by patrakeevasveta, licensed under CC BY 4.0, modified: the town's bicycle.\n" +
                "“Painted Wooden Cabinet” and “Painted Wooden Shelves” by Kirill Sannikov (polyhaven.com), CC0: the Practice Room.\n" +
                "“Island Tree 02”, “Celandine 01”, “Dandelion 01” and “Fern 02” by Rob Tuytel and Rico Cilliers, “Flower Gazania” by James Ray Cock and Jenelle van Heerden, “Periwinkle Plant” by Amal Kumar, “Wooden Lantern 01” by James Ray Cock and “Rock Moss Set 01” by Kless Gyzen (polyhaven.com), CC0, made lighter for the game: the sky island's trees, flowers, ferns, lanterns and rocks.\n" +
                "Stone, grass, roof, wood and trail textures by Rob Tuytel, Charlotte Baglioni and Amal Kumar (polyhaven.com), CC0: the sky island.\n" +
                "CC BY 4.0: creativecommons.org/licenses/by/4.0\n" +
                "All other 3D models, the town, the sky island and the rooms were made for Recreo in Blender.") },

            { "credits.motion.heading", ("Animasi", "Animation") },
            { "credits.motion.body", (
                "Gerakan semasa berbual dari Mixamo oleh Adobe (mixamo.com), diubah suai untuk watak-watak Recreo.",
                "Talking movements from Mixamo by Adobe (mixamo.com), adapted for Recreo's characters.") },

            { "credits.fonts.heading", ("Fon", "Fonts") },
            { "credits.fonts.body", (
                "Saira Stencil One oleh Omnibus-Type, SIL Open Font License 1.1.\n" +
                "Permanent Marker oleh Font Diner, Apache License 2.0 (logo permainan dan butang).\n" +
                "Patrick Hand oleh Patrick Wagesreiter, SIL Open Font License 1.1.",
                "Saira Stencil One by Omnibus-Type, SIL Open Font License 1.1.\n" +
                "Permanent Marker by Font Diner, Apache License 2.0 (game logo and buttons).\n" +
                "Patrick Hand by Patrick Wagesreiter, SIL Open Font License 1.1.") },

            { "credits.sound.heading", ("Bunyi dan muzik", "Sound and music") },
            { "credits.sound.body", (
                "Kesan bunyi, bunyi latar pekan dan muzik latar: dijana oleh AI dengan ElevenLabs (elevenlabs.io).",
                "Sound effects, town ambience and background music: AI-generated with ElevenLabs (elevenlabs.io).") },

            { "credits.code.heading", ("Perisian dan kod", "Software and code") },
            { "credits.code.body", (
                "Unity 6.3, Universal Render Pipeline, Cinemachine, AI Navigation, Input System, TextMeshPro dan Unity Toon Shader (Unity Companion License) oleh Unity Technologies.\n" +
                "PrimeTween oleh Kyrylo Kuzyk.\n" +
                "UIEffect, ParticleEffectForUGUI dan SoftMaskForUGUI oleh mob-sakai, Lesen MIT.\n" +
                "URP Toon Shader oleh Vladislav Kantaev (Delt06), Lesen MIT.\n" +
                "URP Toon Lit Shader Example oleh ColinLeung-NiloCat, Lesen MIT.",
                "Unity 6.3, Universal Render Pipeline, Cinemachine, AI Navigation, Input System, TextMeshPro and Unity Toon Shader (Unity Companion License) by Unity Technologies.\n" +
                "PrimeTween by Kyrylo Kuzyk.\n" +
                "UIEffect, ParticleEffectForUGUI and SoftMaskForUGUI by mob-sakai, MIT License.\n" +
                "URP Toon Shader by Vladislav Kantaev (Delt06), MIT License.\n" +
                "URP Toon Lit Shader Example by ColinLeung-NiloCat, MIT License.") },

            { "credits.tools.heading", ("Alat", "Tools") },
            { "credits.tools.body", (
                "Blender (Blender Foundation), Figma, Nano Banana 3 oleh Google (seni UI kadbod dan ikon lukisan tangan) dan ElevenLabs (kesan bunyi, bunyi latar dan muzik).",
                "Blender (Blender Foundation), Figma, Nano Banana 3 by Google (cardboard UI art and hand-drawn icons), and ElevenLabs (sound effects, ambience and music).") },

            { "credits.thanks", ("Terima kasih kerana bermain!", "Thank you for playing!") },
            // Not the official Claude logo, which needs Anthropic's permission. The mascot under it (ClaudeMascot) is in the scene, not made here.
            { "credits.claude", (
                "Permainan ini dibangunkan dengan bantuan Claude oleh Anthropic. Tanpanya, permainan ini tidak akan sekemas ini dan pembangunannya tidak akan selancar ini.",
                "This game was developed with the assistance of Claude by Anthropic. Without it, the game would not be as polished, and its development would not have gone as smoothly.") },
        };

        // ---------------------------------------------------------------- helpers

        static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        static void Stretch(RectTransform rect, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        static void SetLocalized(GameObject go, string key)
        {
            var localized = go.GetComponent<LocalizedText>();
            if (localized == null) localized = go.AddComponent<LocalizedText>();
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
