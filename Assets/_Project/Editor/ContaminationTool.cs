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
    /// Batch contamination (D89, 3 Dec 2026): Recreo → Tools → Contamination → Build (data, text). Safe to run again (it updates what is there). It sets:
    /// - each level's Contaminate After (Level 1 0 = off, Levels 2–3 3: the developer's answer, 3 Dec 2026);
    /// - AudioConfig → Bin Contaminated and Bin Cleaned (Kenney CC0 clips already in Audio/SFX, placeholders), if empty;
    /// - the text in both string tables (bin tags, feedback, the report, How to Play's fifth step; Malay values are drafts
    ///   for the developer);
    /// - the tutorial's lessons and text (TutorialTool.BuildLessons: lessons 12 "A dirty bin", 13 "A contaminated bin").
    /// It does not open or change a scene. The collection report is saved in UI_ResultsPanel.prefab (Card/Report) and edited
    /// there since D128.
    public static class ContaminationTool
    {
        const string LevelFolder = "Assets/_Project/Data/Levels/";
        const string AudioConfigPath = "Assets/_Project/Data/Config/AudioConfig.asset";
        const string SfxFolder = "Assets/_Project/Audio/SFX/";
        const string BinPrefab = "Assets/_Project/Prefabs/UI/UI_Bin.prefab";

        // The levels' Contaminate After (index = level number − 1).
        static readonly int[] ContaminateAfter = { 0, 3, 3 };


        [MenuItem("Recreo/Tools/Contamination/Build (data, text)")]
        static void BuildMenu() => Debug.Log("Contamination: " + Build());

        public static string Build()
        {
            var report = new List<string>
            {
                SetLevels(),
                SetAudio(),
                UiKitTool.SetStrings(Strings()) ?? "strings set",
                SetBinTag(),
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
            { TextKeys.ResultsNoMistakes, ("Tiada kesilapan. Syabas!", "No mistakes. Well done!") },
        };
    }
}
