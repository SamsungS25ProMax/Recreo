using System.Collections.Generic;
using System.Linq;
using Recreo.MainMenu;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// The main menu's hover labels in a pencil-like hand (12 Dec 2026, with D95). The developer, of the "RECYCLING GUIDE"
    /// card: "it's too big that it almost touching the UI border, replace the font to pencil-like font and make it
    /// smaller"; and "Remove play button "Play" card hint". In the open MainMenu scene it:
    ///  1. makes the Patrick Hand TextMeshPro font asset (Art/Fonts/PatrickHand SDF.asset) from
    ///     Assets/ThirdParty/PatrickHand (SIL OFL 1.1), unless it exists; it is also item 6's text font (D96);
    ///  2. removes Play's tooltip (MenuPlayTool.RemoveTooltip);
    ///  3. restyles every other Tooltip under the menu canvas (Credits, Recycling Guide, Achievements, Leaderboard,
    ///     Settings, Quit): the label in Patrick Hand at LabelSize, as written (no forced capitals, no letter spacing),
    ///     and the kraft card fitted to its word with CardPadding each side (a HorizontalLayoutGroup and a
    ///     ContentSizeFitter), so a short word gets a short card and a long one never reaches the edge, in either
    ///     language. The card keeps its height and stays centred under its button.
    /// Safe to run again. Save the scene afterwards. Recreo → Tools → UI kit → Main menu: hover labels (MainMenu, open scene).
    public static class MenuTooltipTool
    {
        const float LabelSize = 24f;
        const int CardPadding = 26;

        [MenuItem("Recreo/Tools/UI kit/Main menu: hover labels (MainMenu, open scene)")]
        static void Menu() => Debug.Log("MenuTooltipTool: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "MainMenu") return "open the MainMenu scene first";
            var view = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MainMenuView>(true)).FirstOrDefault();
            if (view == null) return "MainMenuView not found";

            var hand = UiKitTool.MakeFont(UiKitTool.HandFontTtf, UiKitTool.HandFont);
            if (hand == null) return "no " + UiKitTool.HandFontTtf;
            if (hand.TryAddCharacters(UiKitTool.Characters, out _)) EditorUtility.SetDirty(hand);
            AssetDatabase.SaveAssetIfDirty(hand);

            var report = new List<string>();
            var canvas = view.transform;
            if (canvas.Find("MenuButtons/PlayButton") is RectTransform play)
                report.Add(MenuPlayTool.RemoveTooltip(play) ? "Play's tooltip removed" : "Play has no tooltip");
            else report.Add("MenuButtons/PlayButton not found");

            var restyled = 0;
            foreach (var tooltip in canvas.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Tooltip"))
            {
                var label = tooltip.GetComponentInChildren<TMP_Text>(true);
                if (label == null) { report.Add(tooltip.parent.name + "/Tooltip has no label"); continue; }
                Undo.RecordObject(label, "Hover label in Patrick Hand");
                label.font = hand;
                label.fontSharedMaterial = hand.material;
                label.fontStyle &= ~(FontStyles.UpperCase | FontStyles.Bold);
                label.characterSpacing = 0f;
                label.enableAutoSizing = false;   // a fixed size, so the card can measure the word
                label.fontSize = LabelSize;
                label.margin = Vector4.zero;
                label.alignment = TextAlignmentOptions.Center;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                UiKitTool.Mark(label);

                // the card hugs the word: its width is the label's plus the padding
                var row = tooltip.GetComponent<HorizontalLayoutGroup>();
                if (row == null) row = Undo.AddComponent<HorizontalLayoutGroup>(tooltip.gameObject);
                else Undo.RecordObject(row, "Hover card fits its word");
                row.padding = new RectOffset(CardPadding, CardPadding, 0, 0);
                row.childAlignment = TextAnchor.MiddleCenter;
                row.childControlWidth = row.childControlHeight = true;
                row.childForceExpandWidth = false;
                row.childForceExpandHeight = true;
                var fitter = tooltip.GetComponent<ContentSizeFitter>();
                if (fitter == null) fitter = Undo.AddComponent<ContentSizeFitter>(tooltip.gameObject);
                else Undo.RecordObject(fitter, "Hover card fits its word");
                fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
                UiKitTool.Mark(row);
                UiKitTool.Mark(fitter);
                restyled++;
            }
            report.Add($"{restyled} hover labels in Patrick Hand, each card fitted to its word");

            EditorSceneManager.MarkSceneDirty(scene);
            return string.Join("; ", report) + ". Save the scene.";
        }
    }
}
