using System.Text.RegularExpressions;
using UnityEngine;

namespace Recreo.Core
{
    public enum GraphicsLevel { Low, Medium, High }

    /// The player's Graphics quality and 60 fps choices (D105, 22 Dec 2026), saved on the device; Reset progress keeps
    /// them. Each level is a Unity quality level of the same name with its own URP asset (Assets/Settings/UniversalRP*:
    /// render scale, shadow map, HDR), and DioramaConfig gives the 3D scenes a preset for it. Applied at start
    /// (Bootstrap) and at once when changed in Settings.
    public static class GraphicsSetting
    {
        const string LevelKey = "settings.graphics";
        const string SixtyKey = "settings.sixtyFps";
        static GraphicsLevel? level; // read by the 3D scenes every frame, so kept here after the first read

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => level = null;

        public static GraphicsLevel Level
        {
            get => level ??= (GraphicsLevel)Mathf.Clamp(PlayerPrefs.GetInt(LevelKey, (int)DefaultLevel(
                Application.isMobilePlatform, SystemInfo.systemMemorySize, SystemInfo.graphicsDeviceName)), 0, 2);
            set
            {
                level = value;
                PlayerPrefs.SetInt(LevelKey, (int)value);
                PlayerPrefs.Save();
                Apply();
            }
        }

        /// Off = 30 fps. On by default on a PC and a flagship phone, off on other phones (twice the work, heat and battery).
        public static bool SixtyFps
        {
            get => PlayerPrefs.GetInt(SixtyKey, !Application.isMobilePlatform ||
                Flagship(SystemInfo.systemMemorySize, SystemInfo.graphicsDeviceName) ? 1 : 0) == 1;
            set
            {
                PlayerPrefs.SetInt(SixtyKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Apply();
            }
        }

        /// The first start's level. A phone gets High if it is a flagship, else Medium, or Low
        /// with under 6 GB of memory. A PC gets High with a
        /// graphics card, and Medium when the graphics chip is built into the processor. That is read from the chip's name:
        /// Windows counts the computer's own memory as such a chip's (16 GB on the developer's laptop, measured).
        public static GraphicsLevel DefaultLevel(bool phone, int memoryMb, string graphicsName) =>
            phone ? (Flagship(memoryMb, graphicsName) ? GraphicsLevel.High : memoryMb < 5500 ? GraphicsLevel.Low : GraphicsLevel.Medium)
                  : (BuiltIn(graphicsName) ? GraphicsLevel.Medium : GraphicsLevel.High);

        /// A top phone of about 2022 or later, told by its graphics chip: Snapdragon's Adreno 730 and up (not the mid-range
        /// 710-725 and 810-825), Samsung's Xclipse 9xx, MediaTek's Immortalis; and at least 8 GB of memory (reported as
        /// a little less).
        /// shortcut: a list of names, so a chip family with a new name counts as an ordinary phone until it is added here.
        public static bool Flagship(int memoryMb, string graphicsName) =>
            memoryMb >= 7000 && Regex.IsMatch(graphicsName, @"Adreno.*\b[7-9][3-9]0\b|Xclipse 9|Immortalis");

        // "Intel(R) UHD Graphics 620", "AMD Radeon(TM) Graphics"; a card is "Radeon RX 6600", "GeForce RTX 2050", "Arc".
        static bool BuiltIn(string name) =>
            !name.Contains("Arc") && (name.Contains("Intel") || name.EndsWith("Graphics"));

        public static void Apply() => Apply(Level);

        /// Shows a level without saving it (the benchmark in test builds).
        public static void Apply(GraphicsLevel shown)
        {
            level = shown;
            var index = System.Array.IndexOf(QualitySettings.names, shown.ToString());
            if (index < 0) Debug.LogError($"Quality level '{shown}' is missing (Recreo → Tools → Graphics quality).");
            else
            {
#if UNITY_EDITOR
                KeepEditorLevel();
#endif
                QualitySettings.SetQualityLevel(index, true);
            }
            QualitySettings.vSyncCount = 0; // otherwise targetFrameRate is ignored
            Application.targetFrameRate = SixtyFps ? 60 : 30;
        }

#if UNITY_EDITOR
        // Play Mode's level would stay in the project's settings: put the Editor's own back when Play ends.
        static bool keeping;

        static void KeepEditorLevel()
        {
            if (keeping) return;
            keeping = true;
            var own = QualitySettings.GetQualityLevel();
            var sync = QualitySettings.vSyncCount;
            UnityEditor.EditorApplication.playModeStateChanged += Restore;
            void Restore(UnityEditor.PlayModeStateChange change)
            {
                if (change != UnityEditor.PlayModeStateChange.EnteredEditMode) return;
                UnityEditor.EditorApplication.playModeStateChanged -= Restore;
                keeping = false;
                QualitySettings.vSyncCount = 1; // every level's saved value
                QualitySettings.SetQualityLevel(own, true);
                QualitySettings.vSyncCount = sync;
            }
        }
#endif
    }
}
