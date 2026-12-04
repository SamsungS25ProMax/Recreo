using System.Linq;
using Recreo.Common;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// The main menu logo (D83, 2 Dec 2026): the developer chose Figma direction U's marker look for the RECREO plate,
    /// with V's "this side up" arrows, for the main menu logo only (every other title keeps V's stencil plate).
    /// Figma: file "Recreo - UI mockup v1.8 (Copy)", frame "Main menu extras · V", component
    /// "Logo/Recreo (U marker + V arrows)" (node 2028:5145). The word "Recreo" in Permanent Marker (Font Diner, Apache 2.0)
    /// on the kraft board, tilted −1.5°, with two strips of cream tape on its top corners and the arrows at the top right.
    ///
    /// Recreo → Tools → UI kit → Main menu logo (MainMenu, open scene) restyles the saved MainMenuCanvas/TitlePlate in
    /// place (the idle motion's reference and the plate's place are kept), adds TapeLeft, TapeRight and Arrows under it,
    /// and saves the scene. Safe to run again: it replaces its own pieces. It also makes the font asset the first time.
    /// All sizes below are Figma's pixels; the whole plate is then scaled by Scale so its right tape clears the icon row.
    public static class MenuLogoTool
    {
        const string FontTtf = "Assets/ThirdParty/PermanentMarker/PermanentMarker-Regular.ttf";
        public const string LogoFont = UiKitTool.FontFolder + "PermanentMarker SDF.asset";
        const string ArrowsSprite = UiKitTool.UiFolder + "Px_TitleArrows.png";
        const string BoardSprite = UiKitTool.UiFolder + "Px_Cardboard.png";
        const string ShadowedMaterial = "Assets/_Project/Art/Materials/M_UiShadowed.mat";

        public const string Word = "Recreo"; // Permanent Marker draws lower case as small capitals, as in the design
        static readonly Vector2 PlateSize = new(866f, 252f);   // the Figma frame
        const float FontSize = 156f;
        const float TextLift = 4f;      // Figma's text box sits about 4 px above the plate's middle
        public const float Tilt = -1.5f; // clockwise (Figma −1.5°; Unity's z angle turns the same way as Figma's)
        public const float Scale = 0.8f; // the whole logo: at full size its right tape would cover the "i" button
        static readonly Color32 Ink = new(0x2C, 0x1E, 0x12, 255);
        static readonly Color32 TapeColour = new(0xF3, 0xE3, 0xB5, 224); // #F3E3B5 at 88 %
        static readonly Vector2 TapeSize = new(150f, 44f);
        // (name, the plate corner it is anchored to, its centre from that corner (x right, y up), its angle)
        static readonly (string name, Vector2 corner, Vector2 centre, float angle)[] Tapes =
        {
            ("TapeLeft", new Vector2(0f, 1f), new Vector2(39f, -16f), -8f),
            ("TapeRight", new Vector2(1f, 1f), new Vector2(-51f, 7f), 7f),
        };
        static readonly Vector2 ArrowsSize = new(70f, 60f);
        // From the plate's top-right corner. The developer, 2 Dec 2026: "Make the upward arrow to the top right tape ...,
        // almost touching" (Figma had them at y −76): the left arrow's tip is now about 3 px under the slanted tape's
        // lower edge, the right one a little more (the tape rises to the right). The arrow tips are 8 px below the
        // sprite's top edge (Px_TitleArrows, 70 × 60).
        static readonly Vector2 ArrowsCentre = new(-93f, -48f);

        [MenuItem("Recreo/Tools/UI kit/Main menu logo (MainMenu, open scene)")]
        static void Menu() => Debug.Log("Main menu logo: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "MainMenu") return "open the MainMenu scene first";
            var font = UiKitTool.MakeFont(FontTtf, LogoFont);
            var arrows = UiKitTool.LoadSprite(ArrowsSprite);
            var board = UiKitTool.LoadSprite(BoardSprite);
            var shadowed = AssetDatabase.LoadAssetAtPath<Material>(ShadowedMaterial);
            if (font == null) return "missing " + FontTtf;
            if (arrows == null || board == null) return "missing Px_TitleArrows or Px_Cardboard in " + UiKitTool.UiFolder;

            // D70: the main menu is one of the menu screens, MenuScreens/Screen_MainMenu/MainMenuCanvas.
            var screens = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "MenuScreens");
            var plate = screens != null ? screens.transform.Find("Screen_MainMenu/MainMenuCanvas/TitlePlate") as RectTransform : null;
            var title = plate != null ? plate.Find("Title")?.GetComponent<TMP_Text>() : null;
            var layout = plate != null ? plate.GetComponent<HorizontalLayoutGroup>() : null;
            if (title == null || layout == null) return "MainMenuCanvas/TitlePlate/Title (with its layout group) not found";

            // The word.
            title.font = font;
            title.fontSharedMaterial = font.material;
            title.text = Word;
            title.fontStyle = FontStyles.Normal;
            title.enableAutoSizing = false;
            title.fontSize = FontSize;
            title.characterSpacing = 0f;
            title.color = Ink;
            title.alignment = TextAlignmentOptions.Center;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.margin = Vector4.zero;
            title.raycastTarget = false;
            var textShadow = title.GetComponent<UiTextShadow>();
            if (textShadow != null) textShadow.enabled = false; // a soft shadow smudges dark lettering on cardboard
            EditorUtility.SetDirty(title);

            // The plate: Figma's size whatever the font's line box, so the padding is worked out from the word's size.
            title.ForceMeshUpdate();
            var word = title.GetPreferredValues(Word);
            var padX = Mathf.RoundToInt((PlateSize.x - word.x) / 2f);
            var padY = (PlateSize.y - word.y) / 2f;
            layout.padding = new RectOffset(padX, padX, Mathf.RoundToInt(padY - TextLift), Mathf.RoundToInt(padY + TextLift));
            EditorUtility.SetDirty(layout);
            var image = plate.GetComponent<Image>();
            image.sprite = board;
            image.type = Image.Type.Tiled;
            image.color = Color.white;
            image.raycastTarget = false;
            plate.localEulerAngles = new Vector3(0f, 0f, Tilt);
            plate.localScale = new Vector3(Scale, Scale, 1f);
            // A soft drop shadow, as in the design (the menu's buttons and cards have one too, D59).
            if (shadowed != null)
            {
                var soft = plate.GetComponent<UiSoftShadow>();
                if (soft == null) soft = plate.gameObject.AddComponent<UiSoftShadow>();
                var so = new SerializedObject(soft);
                so.FindProperty("shadowedMaterial").objectReferenceValue = shadowed;
                so.ApplyModifiedPropertiesWithoutUndo();
                image.material = shadowed;
            }
            EditorUtility.SetDirty(image);
            EditorUtility.SetDirty(plate);

            // The arrows and the two tapes: outside the layout group, drawn over the board (the tapes last, on top).
            foreach (var name in new[] { "Arrows", "TapeLeft", "TapeRight" })
            {
                var old = plate.Find(name);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            var arrowsImage = Piece("Arrows", plate, new Vector2(1f, 1f), ArrowsCentre, ArrowsSize, 0f);
            arrowsImage.sprite = arrows;
            arrowsImage.preserveAspect = true;
            foreach (var (name, corner, centre, angle) in Tapes)
                Piece(name, plate, corner, centre, TapeSize, angle).color = TapeColour;

            LayoutRebuilder.ForceRebuildLayoutImmediate(plate);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return $"word {word.x:F0} × {word.y:F0}, plate {plate.rect.width:F0} × {plate.rect.height:F0} (shown at {Scale:P0}), " +
                   $"padding {layout.padding.left}/{layout.padding.right}/{layout.padding.top}/{layout.padding.bottom}; scene saved";
        }

        static Image Piece(string name, RectTransform plate, Vector2 corner, Vector2 centre, Vector2 size, float angle)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.layer = plate.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(plate, false);
            rt.anchorMin = rt.anchorMax = corner;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = centre;
            rt.localEulerAngles = new Vector3(0f, 0f, angle);
            go.GetComponent<LayoutElement>().ignoreLayout = true;
            var image = go.GetComponent<Image>();
            image.raycastTarget = false;
            return image;
        }
    }
}
