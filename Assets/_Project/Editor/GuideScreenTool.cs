using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D72 follow-up (23 Nov 2026, the developer: "Update the Recycling guide to be like this too please, along with the
    /// back button", with the V mockup's Recycling Guide): builds the screen's saved objects in Edit Mode.
    /// - *Recycling Guide: tabs, grid and pop-up*: four bin tabs under the title, a 6 × 2 grid of portrait cards, the
    ///   detail panel turned into a pop-up card (saved inactive) with the item's description and the developer's note, the
    ///   count line and the "pick a card" line removed (the developer's choices), `UI_GuideCard` restyled (picture on top,
    ///   name below, a blank circle when locked, no bin strip), and `RecyclingGuideView` wired.
    /// - *Back buttons as icons*: every screen's Back button (the four menu screens and How to Play) becomes a small
    ///   square kraft button with the back arrow, bottom left, as in the mockup.
    /// Both are safe to run again: they find what they made before and set it up again.
    public static class GuideScreenTool
    {
        const string MainMenu = "Assets/_Project/Scenes/MainMenu.unity";
        const string HowToPlay = "Assets/_Project/Scenes/HowToPlay.unity";
        const string CardPrefab = "Assets/_Project/Prefabs/UI/UI_GuideCard.prefab";
        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255), Muted = new(0x6A, 0x56, 0x42, 255),
            Cream = new(0xF6, 0xEB, 0xD6, 255), Green = new(0x2F, 0x6B, 0x3F, 255);
        static readonly string[] Stems = { "paper", "plasticmetal", "glass", "general" };

        static Sprite Kit(string name) => UiKitTool.LoadSprite(UiKitTool.UiFolder + name + ".png");
        static TMP_FontAsset Font(string path) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);

        static bool OpenSceneIsDirty() =>
            EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty);

        [MenuItem("Recreo/Tools/UI kit/Recycling Guide: tabs, grid and pop-up (D72)")]
        static void GuideMenu() => Debug.Log("Recycling Guide: " + BuildGuide());

        [MenuItem("Recreo/Tools/UI kit/Back buttons as icons (D72)")]
        static void BackMenu() => Debug.Log("Back buttons: " + BackButtonsAsIcons());

        public static string BuildGuide()
        {
            if (OpenSceneIsDirty()) return "the open scene has unsaved changes: save it first";
            var box = Kit("Px_Box"); var card = Kit("Px_Card"); var circle = Kit("Px_Circle"); var cross = Kit("Px_IconCross");
            var body = Font(UiKitTool.BodyFont); var bold = Font(UiKitTool.BodyBoldFont); var button = Font(UiKitTool.ButtonFont);
            if (box == null || card == null || circle == null || cross == null || body == null || bold == null || button == null)
                return "missing a kit sprite or font";
            var report = new List<string> { RestyleCard(card, circle, bold) };

            var openScene = EditorSceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.OpenScene(MainMenu, OpenSceneMode.Single);
            var view = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<RecyclingGuide.RecyclingGuideView>(true)).FirstOrDefault();
            if (view == null) return "no RecyclingGuideView in MainMenu";
            var canvas = (RectTransform)view.transform;
            var back = canvas.Find("BackButton");

            // The developer's choices: no count line; the "pick a card" line goes with the side panel.
            var count = canvas.Find("CountLabel");
            if (count != null) { Object.DestroyImmediate(count.gameObject); report.Add("CountLabel removed"); }

            // Bin tabs under the title.
            var tabsRow = Child(canvas, "Tabs", typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            var title = canvas.Find("TitlePlate");
            tabsRow.SetSiblingIndex(title != null ? title.GetSiblingIndex() + 1 : 1);
            tabsRow.anchorMin = tabsRow.anchorMax = new Vector2(0.5f, 1f);
            tabsRow.pivot = new Vector2(0.5f, 0.5f);
            tabsRow.anchoredPosition = new Vector2(0f, -248f);
            tabsRow.sizeDelta = new Vector2(tabsRow.sizeDelta.x, 64f);
            var row = tabsRow.GetComponent<HorizontalLayoutGroup>();
            row.spacing = 22f; row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = false; row.childForceExpandHeight = true;
            var fit = tabsRow.GetComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize; fit.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            var tabs = new Button[4]; var tabLabels = new TMP_Text[4];
            for (var i = 0; i < 4; i++)
            {
                var tab = Child(tabsRow, "Tab_" + Stems[i], typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup));
                tab.SetSiblingIndex(i);
                var image = tab.GetComponent<Image>();
                image.sprite = card; image.type = Image.Type.Tiled; image.color = Color.white; image.pixelsPerUnitMultiplier = 1f;
                tabs[i] = tab.GetComponent<Button>();
                tabs[i].targetGraphic = image;
                var pad = tab.GetComponent<HorizontalLayoutGroup>();
                pad.padding = new RectOffset(30, 30, 10, 15); // the board's lip is at the bottom
                pad.childAlignment = TextAnchor.MiddleCenter;
                pad.childControlWidth = pad.childControlHeight = true;
                pad.childForceExpandWidth = pad.childForceExpandHeight = false;
                CopyFeedback(back, tab);
                var label = Child(tab, "Label", typeof(TextMeshProUGUI), typeof(Common.LocalizedText));
                tabLabels[i] = label.GetComponent<TMP_Text>();
                // D97: the button font is Permanent Marker, as written, 1.15 x the Archivo size (26)
                Style(tabLabels[i], button, 30f, Ink, TextAlignmentOptions.Center, false);
                tabLabels[i].fontStyle = FontStyles.Normal; tabLabels[i].characterSpacing = 0f;
                tabLabels[i].text = Malay("category." + Stems[i]);
                SetKey(label.gameObject, "category." + Stems[i]);
            }
            report.Add("4 tabs");

            // The grid: six portrait cards a row, two rows (the biggest bin has 11 items).
            var cards = (RectTransform)canvas.Find("Cards");
            if (cards == null) return "no Cards grid";
            cards.anchorMin = cards.anchorMax = cards.pivot = new Vector2(0.5f, 0.5f);
            cards.anchoredPosition = new Vector2(0f, -100f);
            cards.sizeDelta = new Vector2(6 * 230f + 5 * 28f, 2 * 272f + 27f);
            var grid = cards.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(230f, 272f); grid.spacing = new Vector2(28f, 27f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 6;
            grid.childAlignment = TextAnchor.UpperLeft;

            // The detail panel becomes a pop-up card over the grid.
            var popup = Child(canvas, "DetailPopup", typeof(CanvasGroup), typeof(Common.PopupPanel));
            Stretch(popup);
            popup.SetAsLastSibling();
            var backdrop = Child(popup, "Backdrop", typeof(Image), typeof(Button));
            backdrop.SetSiblingIndex(0);
            Stretch(backdrop);
            var dim = backdrop.GetComponent<Image>();
            // A light cream wash, like the menu screens' washed town (a dark dim barely shows over the menu since the
            // renderer move; seen 23 Nov 2026, cause not looked into).
            dim.sprite = null; dim.color = new Color(0.965f, 0.922f, 0.839f, 0.6f); dim.raycastTarget = true;
            var backdropButton = backdrop.GetComponent<Button>();
            backdropButton.transition = Selectable.Transition.None; backdropButton.targetGraphic = dim;
            var popupCard = Child(popup, "Card", typeof(Image));
            popupCard.SetSiblingIndex(1);
            popupCard.anchorMin = popupCard.anchorMax = popupCard.pivot = new Vector2(0.5f, 0.5f);
            popupCard.anchoredPosition = Vector2.zero; popupCard.sizeDelta = new Vector2(1240f, 680f);
            var cardImage = popupCard.GetComponent<Image>();
            cardImage.sprite = card; cardImage.type = Image.Type.Tiled; cardImage.color = Color.white; cardImage.raycastTarget = true;
            var shadow = back != null ? back.GetComponent<Common.UiSoftShadow>() : null;
            if (shadow != null && popupCard.GetComponent<Common.UiSoftShadow>() == null && ComponentUtility.CopyComponent(shadow))
                ComponentUtility.PasteComponentAsNew(popupCard.gameObject);

            var oldDetail = canvas.Find("Detail");
            Transform Find(string name) => popupCard.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name)
                                           ?? (oldDetail != null ? oldDetail.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name) : null);
            // The item's picture is a direct child of the card once moved (the ✕ button has an "Icon" of its own).
            var icon = (RectTransform)(popupCard.Find("Icon") ?? Find("Icon"));
            var name = (RectTransform)Find("Name");
            var pill = (RectTransform)Find("BinPill");
            var explanation = (RectTransform)Find("Explanation");
            var hint = (RectTransform)Find("Hint");
            if (icon == null || name == null || pill == null || explanation == null || hint == null) return "the old detail panel's parts were not found";

            icon.SetParent(popupCard, false);
            icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f); icon.pivot = new Vector2(0.5f, 0.5f);
            icon.anchoredPosition = new Vector2(260f, 0f); icon.sizeDelta = new Vector2(360f, 360f);
            icon.GetComponent<Image>().preserveAspect = true;

            var column = Child(popupCard, "Text", typeof(VerticalLayoutGroup));
            column.anchorMin = Vector2.zero; column.anchorMax = Vector2.one; column.pivot = new Vector2(0.5f, 0.5f);
            column.offsetMin = new Vector2(480f, 50f); column.offsetMax = new Vector2(-120f, -56f);
            var stack = column.GetComponent<VerticalLayoutGroup>();
            stack.spacing = 14f; stack.childAlignment = TextAnchor.MiddleLeft;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = stack.childForceExpandHeight = false;

            var description = (RectTransform)Find("Description");
            if (description == null) description = (RectTransform)Object.Instantiate(explanation.gameObject, column).transform;
            description.name = "Description";
            var note = (RectTransform)Find("Note");
            if (note == null) note = (RectTransform)Object.Instantiate(explanation.gameObject, column).transform;
            note.name = "Note";
            var order = new[] { name, pill, description, explanation, hint, note };
            for (var i = 0; i < order.Length; i++) { order[i].SetParent(column, false); order[i].SetSiblingIndex(i); }

            var nameText = name.GetComponent<TMP_Text>();
            Style(nameText, bold, 52f, Ink, TextAlignmentOptions.TopLeft, true, true);
            nameText.text = "Nama item";
            Style(description.GetComponent<TMP_Text>(), body, 32f, Ink, TextAlignmentOptions.TopLeft, true);
            description.GetComponent<TMP_Text>().text = "Penerangan item.";
            Style(explanation.GetComponent<TMP_Text>(), body, 28f, Muted, TextAlignmentOptions.TopLeft, true);
            Style(hint.GetComponent<TMP_Text>(), bold, 28f, Green, TextAlignmentOptions.TopLeft, true, true);
            var noteText = note.GetComponent<TMP_Text>();
            Style(noteText, body, 24f, Muted, TextAlignmentOptions.TopLeft, true);
            noteText.fontStyle = FontStyles.Italic;
            noteText.text = "Catatan pembangun.";

            // The bin pill grows with its label.
            var pillImage = pill.GetComponent<Image>();
            pillImage.sprite = box; pillImage.type = Image.Type.Sliced; pillImage.raycastTarget = false;
            var pillPad = pill.GetComponent<HorizontalLayoutGroup>();
            if (pillPad == null) pillPad = pill.gameObject.AddComponent<HorizontalLayoutGroup>(); // (?? would miss the Editor's fake null)
            pillPad.padding = new RectOffset(24, 24, 9, 14);
            pillPad.childAlignment = TextAnchor.MiddleCenter;
            pillPad.childControlWidth = pillPad.childControlHeight = true;
            pillPad.childForceExpandWidth = pillPad.childForceExpandHeight = false;
            var binLabel = pill.GetComponentInChildren<TMP_Text>(true);
            if (binLabel != null)
            {
                Style(binLabel, button, 27.5f, Cream, TextAlignmentOptions.Center, false);   // D97: marker, as written
                binLabel.fontStyle = FontStyles.Normal; binLabel.characterSpacing = 0f;
            }

            var close = Child(popupCard, "CloseButton", typeof(Image), typeof(Button));
            close.anchorMin = close.anchorMax = new Vector2(1f, 1f); close.pivot = new Vector2(0.5f, 0.5f);
            close.anchoredPosition = new Vector2(-62f, -62f); close.sizeDelta = new Vector2(88f, 88f);
            var closeImage = close.GetComponent<Image>();
            closeImage.sprite = card; closeImage.type = Image.Type.Tiled; closeImage.color = Color.white;
            close.GetComponent<Button>().targetGraphic = closeImage;
            CopyFeedback(back, close);
            IconChild(close, cross, 22f);

            if (oldDetail != null) { Object.DestroyImmediate(oldDetail.gameObject); report.Add("side panel turned into the pop-up"); }

            var panel = new SerializedObject(popup.GetComponent<Common.PopupPanel>());
            panel.FindProperty("card").objectReferenceValue = popupCard;
            panel.ApplyModifiedPropertiesWithoutUndo();

            // Wire the view.
            var so = new SerializedObject(view);
            so.FindProperty("cardEntrance").objectReferenceValue = cards.GetComponent<Common.ListStagger>();
            SetArray(so.FindProperty("tabs"), tabs);
            SetArray(so.FindProperty("tabLabels"), tabLabels);
            so.FindProperty("openTabSprite").objectReferenceValue = box;
            so.FindProperty("closedTabSprite").objectReferenceValue = card;
            so.FindProperty("detailPopup").objectReferenceValue = popup.gameObject;
            so.FindProperty("closeButton").objectReferenceValue = close.GetComponent<Button>();
            so.FindProperty("backdropButton").objectReferenceValue = backdropButton;
            so.FindProperty("detailIcon").objectReferenceValue = icon.GetComponent<Image>();
            so.FindProperty("detailName").objectReferenceValue = nameText;
            so.FindProperty("binPill").objectReferenceValue = pill.gameObject;
            so.FindProperty("binPillBackground").objectReferenceValue = pillImage;
            so.FindProperty("binLabel").objectReferenceValue = binLabel;
            so.FindProperty("descriptionLabel").objectReferenceValue = description.GetComponent<TMP_Text>();
            so.FindProperty("explanationLabel").objectReferenceValue = explanation.GetComponent<TMP_Text>();
            so.FindProperty("hintLabel").objectReferenceValue = hint.GetComponent<TMP_Text>();
            so.FindProperty("noteLabel").objectReferenceValue = noteText;
            so.FindProperty("lockedIcon").objectReferenceValue = circle;
            so.FindProperty("lockedIconColor").colorValue = new Color32(0xB3, 0x98, 0x74, 170);
            so.ApplyModifiedPropertiesWithoutUndo();

            // Edit Mode shows the first tab open, as the screen opens in Play.
            var paperBlue = new Color(0.141f, 0.49f, 0.867f);
            var catalogAsset = AssetDatabase.FindAssets("t:CategoryCatalog").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<Data.CategoryCatalog>).FirstOrDefault(c => c != null);
            if (catalogAsset != null) paperBlue = catalogAsset.Get(Data.WasteCategory.Paper).BinColor;
            for (var i = 0; i < 4; i++)
            {
                var image = tabs[i].GetComponent<Image>();
                image.sprite = i == 0 ? box : card;
                image.color = i == 0 ? new Color(Mathf.Min(1f, paperBlue.r / (235f / 255f)), Mathf.Min(1f, paperBlue.g / (235f / 255f)), Mathf.Min(1f, paperBlue.b / (235f / 255f)), 1f) : Color.white;
                tabLabels[i].color = i == 0 ? (Color)Cream : Ink;
            }

            popup.gameObject.SetActive(false); // a pop-up that starts hidden is saved inactive, in place
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            if (!string.IsNullOrEmpty(openScene) && openScene != MainMenu) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return string.Join("; ", report);
        }

        static string RestyleCard(Sprite card, Sprite circle, TMP_FontAsset bold)
        {
            var root = PrefabUtility.LoadPrefabContents(CardPrefab);
            try
            {
                var rt = (RectTransform)root.transform;
                rt.sizeDelta = new Vector2(230f, 272f); // the grid sets it too
                var strip = root.transform.Find("BinStrip");
                if (strip != null) strip.gameObject.SetActive(false); // the open tab says the bin
                if (root.transform.Find("Icon") is RectTransform icon)
                {
                    icon.anchorMin = icon.anchorMax = new Vector2(0.5f, 1f); icon.pivot = new Vector2(0.5f, 1f);
                    icon.anchoredPosition = new Vector2(0f, -26f); icon.sizeDelta = new Vector2(150f, 150f);
                    icon.GetComponent<Image>().preserveAspect = true;
                }
                if (root.transform.Find("Name") is RectTransform name)
                {
                    name.anchorMin = Vector2.zero; name.anchorMax = new Vector2(1f, 0f); name.pivot = new Vector2(0.5f, 0f);
                    name.offsetMin = new Vector2(16f, 24f); name.offsetMax = new Vector2(-16f, 90f); // two lines fit under the picture
                    var text = name.GetComponent<TMP_Text>();
                    Style(text, bold, 24f, Ink, TextAlignmentOptions.Center, true, true);
                    text.enableAutoSizing = true; text.fontSizeMin = UiKitTool.BodySize(14f); text.fontSizeMax = UiKitTool.BodySize(24f);
                }
                var view = new SerializedObject(root.GetComponent<RecyclingGuide.GuideCardView>());
                view.FindProperty("lockedIcon").objectReferenceValue = circle;
                view.FindProperty("lockedIconColor").colorValue = new Color32(0xB3, 0x98, 0x74, 150);
                view.FindProperty("lockedBackground").colorValue = new Color32(221, 213, 213, 205);
                view.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, CardPrefab);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            return "UI_GuideCard restyled";
        }

        public static string BackButtonsAsIcons()
        {
            if (OpenSceneIsDirty()) return "the open scene has unsaved changes: save it first";
            var arrow = Kit("Px_IconBack");
            if (arrow == null) return "missing Px_IconBack";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();
            foreach (var path in new[] { MainMenu, HowToPlay })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var buttons = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Button>(true)).Where(b => b.name == "BackButton").ToList();
                foreach (var b in buttons)
                {
                    var rt = (RectTransform)b.transform;
                    if (rt.anchorMin != Vector2.zero || rt.anchorMax != Vector2.zero) { report.Add($"{scene.name}/{b.transform.parent.name}: not anchored bottom left, skipped"); continue; }
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.sizeDelta = new Vector2(112f, 112f);
                    rt.anchoredPosition = new Vector2(100f, 96f);
                    var label = b.transform.Find("Label");
                    if (label != null) label.gameObject.SetActive(false); // the arrow says it; the key stays for later
                    IconChild(rt, arrow, 26f);
                    Mark(rt); Mark(b.image);
                    report.Add($"{scene.name}/{b.transform.parent.name}");
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            return string.Join(", ", report);
        }

        static void IconChild(RectTransform parent, Sprite sprite, float inset)
        {
            var icon = Child(parent, "Icon", typeof(Image));
            icon.anchorMin = Vector2.zero; icon.anchorMax = Vector2.one; icon.pivot = new Vector2(0.5f, 0.5f);
            icon.offsetMin = new Vector2(inset, inset + 3f); icon.offsetMax = new Vector2(-inset, -inset + 3f); // above the lip
            var image = icon.GetComponent<Image>();
            image.sprite = sprite; image.color = Ink; image.raycastTarget = false; image.preserveAspect = true;
            image.type = Image.Type.Simple;
            Mark(image);
        }

        static void CopyFeedback(Transform from, RectTransform to)
        {
            if (from == null) return;
            foreach (var type in new[] { typeof(Common.UiClickSound), typeof(Common.HoverFeedback), typeof(Common.UiSoftShadow) })
            {
                var source = from.GetComponent(type);
                if (source == null || to.GetComponent(type) != null) continue;
                if (ComponentUtility.CopyComponent(source)) ComponentUtility.PasteComponentAsNew(to.gameObject);
            }
        }

        static RectTransform Child(Transform parent, string name, params System.Type[] components)
        {
            var found = parent.Find(name);
            if (found != null)
            {
                foreach (var c in components) if (found.GetComponent(c) == null) found.gameObject.AddComponent(c);
                return (RectTransform)found;
            }
            var go = new GameObject(name, new[] { typeof(RectTransform) }.Concat(components).ToArray()) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        /// size is the Archivo-era size: a text in the body font (Patrick Hand, D96) gets UiKitTool.BodySize of it and the
        /// tighter line spacing; boldStyle stands in for the old Archivo Bold (Patrick Hand has one weight).
        static void Style(TMP_Text text, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align, bool wrap,
            bool boldStyle = false)
        {
            if (text == null) return;
            var isBody = AssetDatabase.GetAssetPath(font) == UiKitTool.BodyFont;
            text.font = font; text.fontSharedMaterial = font.material;
            text.enableAutoSizing = false; text.fontSize = isBody ? UiKitTool.BodySize(size) : size; text.color = color; text.alignment = align;
            if (isBody) text.lineSpacing = UiKitTool.BodyLineSpacing;
            if (boldStyle) text.fontStyle |= FontStyles.Bold;
            text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            text.margin = Vector4.zero; text.raycastTarget = false;
            Mark(text);
        }

        static void SetKey(GameObject go, string key)
        {
            var localized = go.GetComponent<Common.LocalizedText>();
            if (localized == null) return;
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray<T>(SerializedProperty list, T[] values) where T : Object
        {
            list.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        static string Malay(string key)
        {
            var table = AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Project/Data/Localization/StringTable_ms.asset");
            if (table == null) return key;
            var list = new SerializedObject(table).FindProperty("entries");
            for (var i = 0; i < list.arraySize; i++)
            {
                var e = list.GetArrayElementAtIndex(i);
                if (e.FindPropertyRelative("key").stringValue == key) return e.FindPropertyRelative("value").stringValue;
            }
            return key;
        }

        static void Mark(Object o)
        {
            if (o == null) return;
            EditorUtility.SetDirty(o);
            if (PrefabUtility.IsPartOfPrefabInstance(o)) PrefabUtility.RecordPrefabInstancePropertyModifications(o);
        }
    }
}
