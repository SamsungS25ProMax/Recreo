using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.HowToPlay;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds How to Play as a screen of the menu scene (D115, 22 Dec 2026): MenuScreens/Screen_HowToPlay, a copy of the
    /// Achievements screen's canvas (backdrop, title plate, Back) with five paper notes that show the rules in pictures,
    /// the four bins and the green Tutorial button. Also its texts, its camera shot, UI_CategoryCard and the dirty bin's
    /// picture. Safe to run again with MainMenu open; it saves the scene.
    public static class HowToPlayTool
    {
        const string Art = "Assets/_Project/Art/";
        const string CardPrefab = "Assets/_Project/Prefabs/UI/UI_CategoryCard.prefab";
        static readonly Color Ink = new Color32(0x2A, 0x1D, 0x11, 255);
        static readonly Color Green = new Color32(0x33, 0x74, 0x44, 255);

        [MenuItem("Recreo/Tools/Menu screens/Build How to Play (D115)")]
        static void Menu() => Debug.Log("How to Play: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            var screens = Object.FindAnyObjectByType<MenuScreens>(FindObjectsInactive.Include);
            if (scene.name != "MainMenu" || screens == null) return "open MainMenu first";
            var holder = screens.transform;
            var template = holder.Find("Screen_Achievements");
            var tutorialSource = holder.Find("Screen_Settings/SettingsCanvas/ResetButton");
            if (template == null || tutorialSource == null) return "Screen_Achievements or Settings' ResetButton not found";

            var strings = UiKitTool.SetStrings(new Dictionary<string, (string ms, string en)>
            {
                // Malay drafts for the developer to review
                { TextKeys.HowToDrag, ("Seret ke tong yang betul", "Drag it to the right bin") },
                { TextKeys.HowToClean, ("Tahan tong tercemar untuk bersihkan", "Hold a contaminated bin to clean it") },
                { TextKeys.HowToCat, ("Ketik beg dan kucing", "Tap the bag and the cat") },
                { TextKeys.HowToPasser, ("Asingkan sampah yang dilempar", "Sort the rubbish thrown at you") },
                { TextKeys.HowToRush, ("Pecutan akhir: mata berganda", "Final rush: double points") },
                { TextKeys.HowToBin(WasteCategory.Paper), ("Kertas dan kotak bersih, kering", "Clean, dry paper and cardboard") },
                { TextKeys.HowToBin(WasteCategory.PlasticMetal), ("Botol plastik dan tin yang dibilas", "Rinsed plastic and metal cans") },
                { TextKeys.HowToBin(WasteCategory.Glass), ("Botol dan balang kaca yang kosong", "Empty glass bottles and jars") },
                { TextKeys.HowToBin(WasteCategory.General), ("Sisa makanan dan barang kotor", "Food waste and dirty items") },
            });
            if (strings != null) return strings;
            if (AssetDatabase.LoadAssetAtPath<Sprite>(MenuLookTool.DirtyBinPicture) == null)
                return "render the dirty bin first (Recreo → Tools → Render bin still pictures), imported as a Sprite";
            BuildBinPrefab();

            var old = holder.Find("Screen_HowToPlay");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = Object.Instantiate(template.gameObject, holder);
            root.name = "Screen_HowToPlay";
            root.SetActive(false);
            var canvas = (RectTransform)root.transform.Find("AchievementsCanvas");
            canvas.name = "HowToPlayCanvas";
            Object.DestroyImmediate(canvas.GetComponent<Achievements.AchievementsView>());
            foreach (var name in new[] { "CountLabel", "RankLabel", "Rows" }) Object.DestroyImmediate(canvas.Find(name).gameObject);
            Object.DestroyImmediate(root.transform.Find("AchievementsInstaller").gameObject);
            SetKey(canvas.Find("TitlePlate/Title").gameObject, "howto.title");

            BuildNotes(canvas);
            var bins = BuildBins(canvas);

            var tutorial = Object.Instantiate(tutorialSource.gameObject, canvas).GetComponent<Button>();
            tutorial.name = "TutorialButton";
            Place((RectTransform)tutorial.transform, new Vector2(0f, -455f), new Vector2(370f, 110f));
            tutorial.image.color = Green;
            var tint = CardboardKitTool.LabelColourFor(tutorial.image);
            var icon = tutorial.transform.Find("Icon").GetComponent<Image>();
            icon.sprite = Load("UI/Px_IconPlay.png");
            icon.color = tint;
            tutorial.transform.Find("Label").GetComponent<TMP_Text>().color = tint;
            SetKey(tutorial.transform.Find("Label").gameObject, TextKeys.HowToTutorial);

            var view = canvas.gameObject.AddComponent<HowToPlayView>();
            Wire(view, ("backButton", canvas.Find("BackButton").GetComponent<Button>()), ("tutorialButton", tutorial));
            var installer = new GameObject("HowToPlayInstaller").AddComponent<HowToPlayInstaller>();
            installer.transform.SetParent(root.transform, false);
            Wire(installer, ("view", view), ("screens", screens),
                ("categories", AssetDatabase.LoadAssetAtPath<CategoryCatalog>("Assets/_Project/Data/Config/CategoryCatalog.asset")),
                ("dioramas", AssetDatabase.LoadAssetAtPath<DioramaConfig>("Assets/_Project/Data/Config/DioramaConfig.asset")));
            var so = new SerializedObject(installer);
            var cards = so.FindProperty("cards");
            cards.arraySize = bins.Length;
            for (var i = 0; i < bins.Length; i++) cards.GetArrayElementAtIndex(i).objectReferenceValue = bins[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            var spot = Register(screens, root, canvas.GetComponent<CanvasGroup>());
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return "Screen_HowToPlay built, shot at " + spot;
        }

        // Five paper notes: what each rule looks like, and a few words.
        static void BuildNotes(RectTransform canvas)
        {
            var bottle = Load("Items/Item_plastic_water_bottle.png");
            var orangeBin = Load("Bins/Bin_PlasticMetal.png");

            var drag = Note(canvas, "Note_Drag", -736f, -1.2f, TextKeys.HowToDrag);
            Picture(drag, "Item", bottle, new Vector2(-145f, 36f), 160f, Color.white);
            Picture(drag, "Arrow", Load("UI/Px_IconNext.png"), new Vector2(-15f, 36f), 96f, Ink);
            Picture(drag, "Bin", orangeBin, new Vector2(125f, 34f), 176f, Color.white);

            var clean = Note(canvas, "Note_Clean", -368f, -0.7f, TextKeys.HowToClean);
            Picture(clean, "DirtyBin", AssetDatabase.LoadAssetAtPath<Sprite>(MenuLookTool.DirtyBinPicture), new Vector2(-125f, 34f), 176f, Color.white);
            Radial(Picture(clean, "HoldRing", Load("UI/Px_Ring.png"), new Vector2(-125f, 30f), 116f, Green), 0.7f);
            Picture(clean, "Hand", Load("UI/Px_Cursor.png"), new Vector2(-108f, 8f), 84f, Color.white);
            Picture(clean, "Arrow", Load("UI/Px_IconNext.png"), new Vector2(15f, 36f), 96f, Ink);
            Picture(clean, "CleanBin", Load("Bins/Bin_Paper.png"), new Vector2(145f, 34f), 176f, Color.white);

            var cat = Note(canvas, "Note_Cat", 0f, 1f, TextKeys.HowToCat); // D116
            Picture(cat, "Cat", AssetDatabase.LoadAssetAtPath<Sprite>(CatTool.Picture), new Vector2(110f, 36f), 190f, Color.white);
            Picture(cat, "Bag", AssetDatabase.LoadAssetAtPath<Sprite>(BagTool.Tied), new Vector2(-125f, 38f), 172f, Color.white); // D117
            Picture(cat, "HandBag", Load("UI/Px_Cursor.png"), new Vector2(-100f, 4f), 84f, Color.white);
            Picture(cat, "Hand", Load("UI/Px_Cursor.png"), new Vector2(135f, 0f), 84f, Color.white);

            var passer = Note(canvas, "Note_Passer", 368f, 0.6f, TextKeys.HowToPasser); // D120
            Picture(passer, "PasserBy", AssetDatabase.LoadAssetAtPath<Sprite>(PasserByTool.Picture), new Vector2(75f, 44f), 210f, Color.white);
            Picture(passer, "Thrown", bottle, new Vector2(-135f, 30f), 170f, Color.white).transform.localEulerAngles = new Vector3(0f, 0f, 35f);

            var rush = Note(canvas, "Note_Rush", 736f, -0.8f, TextKeys.HowToRush); // D119
            Picture(rush, "Can", Load("Items/Item_drink_can.png"), new Vector2(-175f, 40f), 130f, Color.white);
            Picture(rush, "Jar", Load("Items/Item_jam_jar.png"), new Vector2(-75f, 62f), 130f, Color.white);
            Picture(rush, "Bottle", bottle, new Vector2(25f, 40f), 130f, Color.white);
            Text(rush, "Double", "PermanentMarker SDF", 96f, new Vector2(160f, 42f), new Vector2(170f, 130f), null).text = "×2";
        }

        static RectTransform Note(RectTransform canvas, string name, float x, float tilt, string key)
        {
            var note = Picture(canvas, name, Load("UI/Cardboard/Cb_Paper_560x260.png"), new Vector2(x, 235f), 260f, new Color32(0xFB, 0xF3, 0xE0, 255)).rectTransform;
            note.sizeDelta = new Vector2(560f, 350f);
            note.localScale = Vector3.one * 0.64f; // five in a row; the caption is bigger to make up for it
            note.GetComponent<Image>().preserveAspect = false;
            note.localEulerAngles = new Vector3(0f, 0f, tilt);
            Text(note, "Caption", "PatrickHand SDF", 46f, new Vector2(0f, -108f), new Vector2(520f, 110f), key);
            ScrapbookPolishTool.EnsureTape(note, "TapeTop", new Vector2(0.5f, 1f), new Vector2(0f, 2f), new Vector2(116f, 28f), -2f, false);
            return note;
        }

        static CategoryCardView[] BuildBins(RectTransform canvas)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CardPrefab);
            var row = new GameObject("Bins", typeof(RectTransform)) { layer = canvas.gameObject.layer };
            row.transform.SetParent(canvas, false);
            Place((RectTransform)row.transform, new Vector2(0f, -145f), new Vector2(1800f, 460f));
            return ((WasteCategory[])System.Enum.GetValues(typeof(WasteCategory))).Select((category, i) =>
            {
                var bin = (GameObject)PrefabUtility.InstantiatePrefab(prefab, row.transform);
                bin.name = "Bin_" + category;
                ((RectTransform)bin.transform).anchoredPosition = new Vector2((i - 1.5f) * 460f, 0f);
                var view = bin.GetComponent<CategoryCardView>();
                var so = new SerializedObject(view);
                so.FindProperty("category").intValue = (int)category;
                so.ApplyModifiedPropertiesWithoutUndo();
                // the saved pictures and Malay words, so the screen reads right in Edit Mode
                var entry = AssetDatabase.LoadAssetAtPath<CategoryCatalog>("Assets/_Project/Data/Config/CategoryCatalog.asset").Get(category);
                view.Setup(Malay(TextKeys.CategoryName(category)), Malay(TextKeys.HowToBin(category)), entry.BinColor, entry.BinPicture);
                foreach (var c in bin.GetComponentsInChildren<Graphic>(true)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
                return view;
            }).ToArray();
        }

        // UI_CategoryCard since D115: the bin with no card behind it, its name and line on the torn paper the levels' bins use.
        static void BuildBinPrefab()
        {
            var root = PrefabUtility.LoadPrefabContents(CardPrefab);
            foreach (var c in root.GetComponents<UiSoftShadow>()) Object.DestroyImmediate(c);
            foreach (var c in root.GetComponents<Image>()) Object.DestroyImmediate(c);
            foreach (var child in root.transform.Cast<Transform>().ToArray()) Object.DestroyImmediate(child.gameObject);
            var rect = (RectTransform)root.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(410f, 460f);
            var bin = Picture(rect, "Bin", Load("Bins/Bin_Paper.png"), new Vector2(0f, 92f), 280f, Color.white);
            var paper = Picture(rect, "NamePaper", Load("UI/Paper_Strip.png"), new Vector2(0f, -112f), 128f, Color.white);
            paper.rectTransform.sizeDelta = new Vector2(410f, 128f);
            paper.preserveAspect = false;
            var name = Text(paper.rectTransform, "Name", "PermanentMarker SDF", 36f, new Vector2(0f, 24f), new Vector2(380f, 56f), null);
            var reason = Text(paper.rectTransform, "Reason", "PatrickHand SDF", 30f, new Vector2(0f, -27f), new Vector2(390f, 44f), null);
            Wire(root.GetComponent<CategoryCardView>(), ("binImage", bin), ("nameLabel", name), ("reasonLabel", reason));
            PrefabUtility.SaveAsPrefabAsset(root, CardPrefab);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // The screen's entry in MenuScreens, with a shot of its own at another screen's spot (MenuLookTool.HowToPlaySpot).
        static string Register(MenuScreens screens, GameObject root, CanvasGroup ui)
        {
            var so = new SerializedObject(screens);
            var list = so.FindProperty("screens");
            SerializedProperty entry = null;
            Transform spot = null;
            for (var i = 0; i < list.arraySize; i++)
            {
                var e = list.GetArrayElementAtIndex(i);
                var id = (MenuScreen)e.FindPropertyRelative("id").intValue;
                if (id == MenuScreen.HowToPlay) entry = e;
                if (id == MenuLookTool.HowToPlaySpot) spot = ((CinemachineCamera)e.FindPropertyRelative("shot").objectReferenceValue).transform.parent;
            }
            if (entry == null)
            {
                list.arraySize++;
                entry = list.GetArrayElementAtIndex(list.arraySize - 1);
            }
            var cam = ((CinemachineBrain)so.FindProperty("brain").objectReferenceValue).GetComponent<Camera>();
            entry.FindPropertyRelative("id").intValue = (int)MenuScreen.HowToPlay;
            entry.FindPropertyRelative("root").objectReferenceValue = root;
            entry.FindPropertyRelative("ui").objectReferenceValue = ui;
            entry.FindPropertyRelative("shot").objectReferenceValue = MenuLookTool.AddShot(spot, "Shot_HowToPlay", spot.gameObject.layer, cam, 0);
            so.ApplyModifiedPropertiesWithoutUndo();
            return spot.name;
        }

        static Image Picture(RectTransform parent, string name, Sprite sprite, Vector2 position, float size, Color colour)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image)) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, position, new Vector2(size, size));
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = colour;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        static void Radial(Image image, float amount)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Radial360;
            image.fillOrigin = (int)Image.Origin360.Top;
            image.fillAmount = amount;
        }

        static TMP_Text Text(RectTransform parent, string name, string font, float size, Vector2 position, Vector2 box, string key)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)) { layer = parent.gameObject.layer };
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, position, box);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{Art}Fonts/{font}.asset");
            text.fontSize = size;
            text.color = Ink;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            if (key == null) return text;
            SetKey(go, key);
            text.text = Malay(key);
            return text;
        }

        static void SetKey(GameObject go, string key)
        {
            var localized = go.GetComponent<LocalizedText>();
            if (localized == null) localized = go.AddComponent<LocalizedText>();
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.GetComponent<TMP_Text>().text = Malay(key);
        }

        static string Malay(string key) =>
            AssetDatabase.LoadAssetAtPath<StringTable>("Assets/_Project/Data/Localization/StringTable_ms.asset").ToDictionary()[key];

        static void Place(RectTransform rect, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        static void Wire(Object target, params (string field, Object value)[] slots)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in slots) so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Sprite Load(string path)
        {
            var sprite = AssetDatabase.LoadAllAssetsAtPath(Art + path).OfType<Sprite>().FirstOrDefault();
            if (sprite == null) Debug.LogError("How to Play: no sprite at " + Art + path);
            return sprite;
        }
    }
}
