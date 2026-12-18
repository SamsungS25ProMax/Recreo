using System.Collections.Generic;
using Recreo.Common;
using Recreo.Data;
using Recreo.Gameplay;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Batch contamination and the results' collection report (D89, 3 Dec 2026): Recreo → Tools → Contamination → Build
    /// (data, text, results card). Safe to run again (it updates what is there). It sets:
    /// - each level's Contaminate After (Level 1 0 = off, Levels 2–3 3: the developer's answer, 3 Dec 2026);
    /// - AudioConfig → Bin Contaminated and Bin Cleaned (Kenney CC0 clips already in Audio/SFX, placeholders), if empty;
    /// - the text in both string tables (bin tags, feedback, the report, How to Play's fifth step; Malay values are drafts
    ///   for the developer);
    /// - UI_ResultsPanel.prefab → Card/Report: a second kraft card on the results card's right, saved switched off, with a
    ///   title plate, the verdict, and a paper panel with the mistakes title and six rows (the last one also shows
    ///   "+N more"); ResultsView's report slots wired;
    /// - the tutorial's lessons and text (TutorialTool.BuildLessons: lessons 12 "A dirty bin", 13 "A contaminated bin").
    /// It does not open or change a scene.
    public static class ContaminationTool
    {
        const string ResultsPrefab = "Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab";
        const string LevelFolder = "Assets/_Project/Data/Levels/";
        const string AudioConfigPath = "Assets/_Project/Data/Config/AudioConfig.asset";
        const string SfxFolder = "Assets/_Project/Audio/SFX/";
        const string BinPrefab = "Assets/_Project/Prefabs/UI/UI_Bin.prefab";

        // The levels' Contaminate After (index = level number − 1).
        static readonly int[] ContaminateAfter = { 0, 3, 3 };

        // The report card beside the results card.
        const float ReportWidth = 540f;
        const float ReportGap = 24f;
        const int RowCount = 6;
        const float FirstRowY = -90f;
        const float RowStep = 70f;

        [MenuItem("Recreo/Tools/Contamination/Build (data, text, results card)")]
        static void BuildMenu() => Debug.Log("Contamination: " + Build());

        public static string Build()
        {
            var report = new List<string>
            {
                SetLevels(),
                SetAudio(),
                UiKitTool.SetStrings(Strings()) ?? "strings set",
                SetBinTag(),
                BuildResultsReport(),
                "tutorial: " + TutorialTool.BuildLessons()
            };
            AssetDatabase.SaveAssets();
            return string.Join("; ", report);
        }

        static string SetLevels()
        {
            var done = new List<string>();
            for (var i = 0; i < ContaminateAfter.Length; i++)
            {
                var level = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelFolder}Level_{i + 1}.asset");
                if (level == null)
                {
                    done.Add($"Level_{i + 1} missing");
                    continue;
                }
                var so = new SerializedObject(level);
                so.FindProperty("contaminateAfter").intValue = ContaminateAfter[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(level);
                done.Add($"L{i + 1}={ContaminateAfter[i]}");
            }
            return "contaminate after " + string.Join(", ", done);
        }

        static string SetAudio()
        {
            var config = AssetDatabase.LoadAssetAtPath<AudioConfig>(AudioConfigPath);
            if (config == null) return "AudioConfig missing";
            var so = new SerializedObject(config);
            var set = new List<string>();
            void Fill(string field, string clip)
            {
                var slot = so.FindProperty(field);
                if (slot == null || slot.objectReferenceValue != null) return;
                slot.objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(SfxFolder + clip);
                set.Add($"{field}={clip}");
            }
            Fill("binContaminated", "lowDown.ogg");
            Fill("binCleaned", "maximize_004.ogg");
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
            return set.Count > 0 ? "audio " + string.Join(", ", set) : "audio already set";
        }

        /// Card/Report in UI_ResultsPanel, made from the card's own pieces (kraft card, title plate, paper fact panel and
        /// the score lines), so it matches the kit (D72).
        /// The bin's tag (UI_Bin → FullTag) also says "Contaminated! / Hold to clean" on two lines, so its box is taller
        /// (100 instead of 70) and 15 higher, keeping clear of the drop feedback under it (Play check, 3 Dec 2026).
        static string SetBinTag()
        {
            var root = PrefabUtility.LoadPrefabContents(BinPrefab);
            try
            {
                var tag = root.transform.Find("FullTag") as RectTransform;
                if (tag == null) return "UI_Bin/FullTag not found";
                tag.anchoredPosition = new Vector2(tag.anchoredPosition.x, 275f);
                tag.sizeDelta = new Vector2(tag.sizeDelta.x, 100f);
                PrefabUtility.SaveAsPrefabAsset(root, BinPrefab);
                return "bin tag box 100 high at y 275";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        static string BuildResultsReport()
        {
            var root = PrefabUtility.LoadPrefabContents(ResultsPrefab);
            try
            {
                var view = root.GetComponent<ResultsView>();
                var card = root.transform.Find("Card") as RectTransform;
                var plateSource = card != null ? card.Find("TitlePlate") : null;
                var panelSource = card != null ? card.Find("FactPanel") : null;
                var lineSource = card != null ? card.Find("Missed") : null;
                var greySource = card != null ? card.Find("BestLabel") : null;
                if (view == null || card == null || plateSource == null || panelSource == null || lineSource == null || greySource == null)
                    return "results prefab: ResultsView, Card, TitlePlate, FactPanel, Missed or BestLabel not found";

                var old = card.Find("Report");
                if (old != null) Object.DestroyImmediate(old.gameObject);

                // The second card, on the results card's right edge.
                var reportGo = new GameObject("Report", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                var rt = (RectTransform)reportGo.transform;
                rt.SetParent(card, false);
                rt.anchorMin = rt.anchorMax = new Vector2(1f, 0.5f);
                rt.pivot = new Vector2(0f, 0.5f);
                rt.anchoredPosition = new Vector2(ReportGap, 0f);
                rt.sizeDelta = new Vector2(ReportWidth, card.sizeDelta.y);
                var cardImage = card.GetComponent<Image>();
                var image = reportGo.GetComponent<Image>();
                image.sprite = cardImage.sprite;
                image.type = cardImage.type;
                image.color = cardImage.color;
                image.pixelsPerUnitMultiplier = cardImage.pixelsPerUnitMultiplier;
                image.raycastTarget = cardImage.raycastTarget;

                // Its title, on a cardboard plate like the card's.
                var plate = Object.Instantiate(plateSource.gameObject, rt);
                plate.name = "TitlePlate";
                var title = plate.GetComponentInChildren<TMP_Text>(true);
                if (title != null)
                {
                    title.fontSize = 44;
                    title.fontSizeMax = 44;
                    title.text = "Laporan Kutipan";
                    SetLocalized(title.gameObject, TextKeys.ResultsReportTitle);
                }

                // The verdict.
                var verdict = Line(lineSource, rt, "Verdict", -140f, 130f, 30f, 22f);
                verdict.text = "Semua tong bersih: kitar semula anda sampai ke pusat kitar semula.";

                // The mistakes, on a paper panel like the fact's.
                var panel = Object.Instantiate(panelSource.gameObject, rt);
                panel.name = "MistakesPanel";
                var panelRt = (RectTransform)panel.transform;
                panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 1f);
                panelRt.pivot = new Vector2(0.5f, 1f);
                panelRt.anchoredPosition = new Vector2(0f, -290f);
                panelRt.sizeDelta = new Vector2(ReportWidth - 60f, 560f);
                var factText = panel.transform.Find("FactText");
                if (factText != null) Object.DestroyImmediate(factText.gameObject);
                var heading = panel.transform.Find("FactTitle");
                if (heading != null)
                {
                    heading.name = "MistakesTitle";
                    var headingText = heading.GetComponent<TMP_Text>();
                    headingText.text = "Kesilapan anda";
                    SetLocalized(heading.gameObject, TextKeys.ResultsMistakesTitle);
                }

                var rows = new TMP_Text[RowCount];
                for (var i = 0; i < RowCount; i++)
                {
                    rows[i] = Line(lineSource, panelRt, $"Row_{i + 1}", FirstRowY - i * RowStep, 64f, 28f, 18f, 24f);
                    rows[i].alignment = TextAlignmentOptions.Left;
                    rows[i].textWrappingMode = TextWrappingModes.NoWrap; // one line each, shrunk to fit
                    rows[i].text = i == 0 ? "Tin sardin: Plastik & Logam" : "";   // a colon since D96 (Patrick Hand has no arrow)
                    rows[i].gameObject.SetActive(i == 0);
                }
                // "+N more" sits where the last row is (that row is then left empty).
                var more = Line(greySource, panelRt, "More", FirstRowY - (RowCount - 1) * RowStep, 64f, 26f, 18f, 24f);
                more.alignment = TextAlignmentOptions.Left;
                more.text = "+2 lagi";
                more.gameObject.SetActive(false);

                reportGo.SetActive(false);

                var so = new SerializedObject(view);
                so.FindProperty("card").objectReferenceValue = card;
                so.FindProperty("cardShift").floatValue = -(ReportWidth + ReportGap) / 2f;
                so.FindProperty("reportColumn").objectReferenceValue = reportGo;
                so.FindProperty("verdictLabel").objectReferenceValue = verdict;
                var list = so.FindProperty("mistakeRows");
                list.arraySize = RowCount;
                for (var i = 0; i < RowCount; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = rows[i];
                so.FindProperty("moreMistakesLabel").objectReferenceValue = more;
                so.ApplyModifiedPropertiesWithoutUndo();

                PrefabUtility.SaveAsPrefabAsset(root, ResultsPrefab);
                return "results report built (Card/Report, " + RowCount + " rows)";
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // A copy of a score line, stretched across its parent at y (top anchored), height h, auto-sized min..max.
        static TMP_Text Line(Transform source, RectTransform parent, string name, float y, float h, float max, float min,
            float side = 30f)
        {
            var go = Object.Instantiate(source.gameObject, parent);
            go.name = name;
            go.SetActive(true);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, y - h / 2f);
            rt.sizeDelta = new Vector2(-2f * side, h);
            var text = go.GetComponent<TMP_Text>();
            text.enableAutoSizing = true;
            text.fontSizeMax = max;
            text.fontSizeMin = min;
            text.fontSize = max;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.alignment = TextAlignmentOptions.Center;
            var localized = go.GetComponent<LocalizedText>();
            if (localized != null) Object.DestroyImmediate(localized);
            return text;
        }

        static void SetLocalized(GameObject go, string key)
        {
            var localized = go.GetComponent<LocalizedText>();
            if (localized == null) localized = go.AddComponent<LocalizedText>();
            var so = new SerializedObject(localized);
            so.FindProperty("key").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// The text (Malay drafts for the developer to review, and English).
        static Dictionary<string, (string ms, string en)> Strings() => new()
        {
            { TextKeys.BinContaminatedTag, ("Tercemar!\nTahan untuk bersihkan", "Contaminated!\nHold to clean") },
            { TextKeys.BinCleanTitle, ("Bersihkan tong!", "Clean the bin!") },
            { TextKeys.BinCleaned, ("Tong dibersihkan. Isinya ke tapak pelupusan.", "Bin cleaned. Its contents went to landfill.") },
            { TextKeys.BinStillContaminated, ("Masih tercemar. Tahan sekali lagi", "Still contaminated. Hold it again") },
            { TextKeys.FeedbackBinContaminated, ("Tercemar!", "Contaminated!") },
            { TextKeys.FeedbackBatchLost, ("−{0}", "−{0}") },
            { TextKeys.ResultsReportTitle, ("Laporan Kutipan", "Collection Report") },
            { TextKeys.ResultsVerdictClean, ("Semua tong bersih: kitar semula anda sampai ke pusat kitar semula.",
                "All bins clean: your recycling reached the recycling centre.") },
            { TextKeys.ResultsVerdictOne, ("1 tong tercemar. Barang ke tapak pelupusan: {0} (−{1} mata).",
                "1 bin contaminated. Items sent to landfill: {0} (−{1} points).") },
            { TextKeys.ResultsVerdictMany, ("{0} tong tercemar. Barang ke tapak pelupusan: {1} (−{2} mata).",
                "{0} bins contaminated. Items sent to landfill: {1} (−{2} points).") },
            { TextKeys.ResultsVerdictNoLoss, ("Tong tercemar: {0}. Tong itu kosong, jadi tiada mata hilang.",
                "Contaminated bins: {0}. They were empty, so no points were lost.") },
            { TextKeys.ResultsMistakesTitle, ("Kesilapan anda", "Your mistakes") },
            { TextKeys.ResultsMistakeRow, ("{0} → {1}", "{0} → {1}") },
            { TextKeys.ResultsMistakesMore, ("+{0} lagi", "+{0} more") },
            { TextKeys.ResultsNoMistakes, ("Tiada kesilapan. Syabas!", "No mistakes. Well done!") },
            { "howto.steps", (TutorialTool.HowToStepsMs, TutorialTool.HowToStepsEn) }, // D86: six steps (TutorialTool)
        };
    }
}
