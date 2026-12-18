using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Data;
using Recreo.MainMenu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D93 (10 Dec 2026, item 3 of the 9 Dec plan): Play goes straight to the town. Builds, in the open MainMenu scene:
    /// - MenuButtons/PlayButton as an icon-only button: its Label switched off and an Icon (the play triangle, cream); its
    ///   Tooltip ("Main" / "Play") was removed on 12 Dec 2026 at the developer's word;
    /// - MenuButtons/JourneyButton (green) and MenuButtons/ChallengeButton (kraft): two half tiles of UI_Button.prefab,
    ///   270 × 150, side by side where Play is (together as wide as How to Play), the icon above a short word; saved
    ///   switched off (MainMenuView.ShowModes switches them on once Level 3 is finished);
    /// - removes ModePanel (the mode card) and its three strings (menu.chooseMode, menu.journeyDesc, menu.challengeDesc);
    /// - wires MainMenuView (playButton, journeyButton, challengeButton) and MainMenuInstaller.lastJourneyLevel (Level_3).
    /// Safe to run again: it rebuilds the icon, the tooltip and the two tiles. Save the scene afterwards.
    public static class MenuPlayTool
    {
        const string ButtonPrefab = "Assets/_Project/Prefabs/UI/UI_Button.prefab";
        const string LastLevel = "Assets/_Project/Data/Levels/Level_3.asset";
        const string PlayIcon = UiKitTool.UiFolder + "Px_IconPlay.png";
        const string TrophyIcon = UiKitTool.UiFolder + "Px_IconTrophy.png";
        // D97 (13 Dec 2026): the green tint on green (was cream) and dark kraft on kraft (was ink), as every button now
        static readonly Color32 Cream = CardboardKitTool.GreenTint;
        static readonly Color32 Ink = CardboardKitTool.DarkKraft;
        static readonly string[] RetiredStrings = { "menu.chooseMode", "menu.journeyDesc", "menu.challengeDesc" };

        // The two tiles: 270 wide with a 20 gap, so together 560, the width of Play and How to Play.
        const float TileWidth = 270f;
        const float TileHeight = 150f;
        const float TileGap = 20f;

        [MenuItem("Recreo/Tools/UI kit/Main menu: Play, Journey and Challenge (MainMenu, open scene)")]
        public static void BuildFromMenu() => Debug.Log("MenuPlayTool: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "MainMenu") return "open the MainMenu scene first";
            var roots = scene.GetRootGameObjects();
            var view = roots.SelectMany(r => r.GetComponentsInChildren<MainMenuView>(true)).FirstOrDefault();
            var installer = roots.SelectMany(r => r.GetComponentsInChildren<MainMenuInstaller>(true)).FirstOrDefault();
            if (view == null || installer == null) return "MainMenuView or MainMenuInstaller not found";

            var canvas = view.transform;
            var buttons = canvas.Find("MenuButtons") as RectTransform;
            var play = canvas.Find("MenuButtons/PlayButton") as RectTransform;
            var kraft = canvas.Find("IconButtons/SettingsButton");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ButtonPrefab);
            var playSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PlayIcon);
            var trophySprite = AssetDatabase.LoadAssetAtPath<Sprite>(TrophyIcon);
            var lastLevel = AssetDatabase.LoadAssetAtPath<LevelData>(LastLevel);
            if (buttons == null || play == null) return "MenuButtons/PlayButton not found";
            if (kraft == null) return "IconButtons/SettingsButton not found (the Challenge tile copies its kraft look)";
            if (prefab == null) return "missing " + ButtonPrefab;
            if (playSprite == null || trophySprite == null) return "missing Px_IconPlay or Px_IconTrophy";
            if (lastLevel == null) return "missing " + LastLevel;

            var report = new List<string>();

            // ---- 1. Play: icon only, and no tooltip (the developer, 12 Dec 2026: "Remove play button "Play" card hint")
            var label = play.Find("Label");
            if (label != null && label.gameObject.activeSelf)
            {
                Undo.RecordObject(label.gameObject, "Play label off");
                label.gameObject.SetActive(false);
            }
            Icon(play, playSprite, Cream, 110f, new Vector2(0f, 3f));
            RemoveTooltip(play);
            report.Add("Play: icon only, no tooltip");

            // ---- 2. Journey (green, like Play) and Challenge (kraft, like the icon row), saved switched off
            var x = (TileWidth + TileGap) / 2f;
            var journey = Tile(buttons, prefab, play, "JourneyButton", -x, play.GetComponent<Image>(), playSprite, 88f, Cream,
                "menu.journey", "Kembara");
            var challenge = Tile(buttons, prefab, play, "ChallengeButton", x, kraft.GetComponent<Image>(), trophySprite, 60f, Ink,
                "menu.challenge", "Cabaran");
            report.Add("JourneyButton and ChallengeButton built (off)");

            // ---- 3. the mode card goes (D93: "Challenge card need to be removed")
            var modePanel = canvas.Find("ModePanel");
            if (modePanel != null)
            {
                Undo.DestroyObjectImmediate(modePanel.gameObject);
                report.Add("ModePanel removed");
            }
            var gone = RemoveStrings(RetiredStrings);
            report.Add(gone > 0 ? $"{gone} retired strings removed" : "retired strings already gone");

            // ---- 4. wiring
            SetRef(view, "playButton", play.GetComponent<Button>());
            SetRef(view, "journeyButton", journey);
            SetRef(view, "challengeButton", challenge);
            SetRef(installer, "lastJourneyLevel", lastLevel);
            report.Add("MainMenuView and MainMenuInstaller wired");

            EditorSceneManager.MarkSceneDirty(scene);
            return string.Join("; ", report) + ". Save the scene.";
        }

        // A half tile: a fresh UI_Button.prefab copy (so it keeps following the prefab), with Play's components (click
        // sound, hover, soft shadow), the given box look, an icon above the word and the word's string key.
        static Button Tile(RectTransform parent, GameObject prefab, RectTransform play, string name, float x, Image look,
            Sprite iconSprite, float iconSize, Color32 ink, string key, string malay)
        {
            var old = parent.Find(name);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            Undo.RegisterCreatedObjectUndo(go, name);
            go.name = name;
            go.transform.SetSiblingIndex(play.GetSiblingIndex() + 1);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, play.anchoredPosition.y);
            rect.sizeDelta = new Vector2(TileWidth, TileHeight);
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;

            var image = go.GetComponent<Image>();
            if (image != null && look != null)
            {
                EditorUtility.CopySerialized(look, image);
                image.raycastTarget = true;
            }
            Copy<UiClickSound>(play, go);
            Copy<UiSoftShadow>(play, go);
            Copy<HoverFeedback>(play, go);
            var hover = go.GetComponent<HoverFeedback>();
            if (hover != null)
            {
                SetRef(hover, "tooltip", null);   // the word is on the tile, so no tooltip
                var so = new SerializedObject(hover);
                so.FindProperty("hoverScale").floatValue = 1.06f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            var button = go.GetComponent<Button>();
            if (button != null)
            {
                button.targetGraphic = image;
                button.onClick = new Button.ButtonClickedEvent();   // MainMenuView adds its listener in Awake
            }

            // the word: Play's label settings (ExtraBold capitals), smaller, along the bottom above the box's lip
            var word = go.transform.Find("Label") as RectTransform;
            var playLabel = play.Find("Label")?.GetComponent<TMP_Text>();
            if (word != null)
            {
                var text = word.GetComponent<TMP_Text>();
                if (text != null && playLabel != null) EditorUtility.CopySerialized(playLabel, text);
                word.gameObject.SetActive(true);
                word.anchorMin = new Vector2(0f, 0f);
                word.anchorMax = new Vector2(1f, 0f);
                word.pivot = new Vector2(0.5f, 0f);
                word.anchoredPosition = new Vector2(0f, 15f);
                // 22 in from each side, clear of the dashed cut line; at most 30 so "JOURNEY" and "CHALLENGE" come out the
                // same size (the first build let each fill its tile: CHALLENGE touched the cut line, JOURNEY was bigger)
                word.sizeDelta = new Vector2(-44f, 44f);
                if (text != null)
                {
                    text.text = malay;
                    text.color = ink;
                    text.enableAutoSizing = true;
                    text.fontSizeMin = 22f;
                    text.fontSizeMax = 30f;
                    text.fontSize = 30f;
                    text.raycastTarget = false;
                }
                var localized = word.GetComponent<LocalizedText>();
                if (localized == null) localized = word.gameObject.AddComponent<LocalizedText>();
                var so = new SerializedObject(localized);
                so.FindProperty("key").stringValue = key;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            Icon(rect, iconSprite, ink, iconSize, new Vector2(0f, 20f));
            go.SetActive(false);
            return button;
        }

        // An Icon child (replaced if it is there): the kit's white line icon, tinted, centred at `at`.
        static void Icon(RectTransform button, Sprite sprite, Color32 color, float size, Vector2 at)
        {
            var old = button.Find("Icon");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var go = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(go, "Icon");
            go.layer = button.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(button, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = at;
            rect.sizeDelta = new Vector2(size, size);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        // D93 gave Play a tooltip ("Main" / "Play", a kraft card to its right); the developer had it removed on 12 Dec
        // 2026 ("Remove play button "Play" card hint"): the triangle says it. Removes the card and HoverFeedback's
        // reference to it; the button still grows on hover. Public: MenuTooltipTool calls it too.
        public static bool RemoveTooltip(RectTransform play)
        {
            var hover = play.GetComponent<HoverFeedback>();
            if (hover != null) SetRef(hover, "tooltip", null);
            var old = play.Find("Tooltip");
            if (old == null) return false;
            Undo.DestroyObjectImmediate(old.gameObject);
            return true;
        }

        static void Copy<T>(Component from, GameObject to) where T : Component
        {
            var source = from.GetComponent<T>();
            var target = to.GetComponent<T>();
            if (source == null) return;
            if (target == null) target = to.AddComponent<T>();
            EditorUtility.CopySerialized(source, target);
        }

        static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var property = so.FindProperty(field);
            if (property == null) return;
            property.objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }

        // Removes the keys from both string tables; returns how many entries went.
        static int RemoveStrings(IReadOnlyCollection<string> keys)
        {
            var removed = 0;
            foreach (var code in new[] { "ms", "en" })
            {
                var table = AssetDatabase.LoadAssetAtPath<ScriptableObject>($"Assets/_Project/Data/Localization/StringTable_{code}.asset");
                if (table == null) continue;
                var so = new SerializedObject(table);
                var list = so.FindProperty("entries");
                for (var i = list.arraySize - 1; i >= 0; i--)
                    if (keys.Contains(list.GetArrayElementAtIndex(i).FindPropertyRelative("key").stringValue))
                    {
                        list.DeleteArrayElementAtIndex(i);
                        removed++;
                    }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(table);
            }
            if (removed > 0) AssetDatabase.SaveAssets();
            return removed;
        }
    }
}
