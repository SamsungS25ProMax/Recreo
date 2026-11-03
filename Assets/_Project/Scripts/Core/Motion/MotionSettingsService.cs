using System;
using UnityEngine;

namespace Recreo.Core
{
    /// The player's Reduce animations choice (D37). When it is on, UI animations jump straight to their end, the idle
    /// motion on the menu stays still and a scene change is a cut instead of a fade; since v1.5 the 3D items don't spin
    /// and the bin lids snap open (D48). Gameplay timings (how long items last, the timer outline, the pause before the
    /// results) don't change.
    public interface IMotionSettings
    {
        bool ReduceMotion { get; }
        event Action Changed;
        /// Switches the setting, saves it on the device and raises Changed.
        void SetReduceMotion(bool on);
    }

    /// Lives on the Systems prefab, like LocalizationService. Reset progress doesn't clear it (like the language).
    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class MotionSettingsService : MonoBehaviour, IMotionSettings
    {
        [SerializeField] string prefsKey = "settings.reduceMotion";

        public bool ReduceMotion { get; private set; }
        public event Action Changed;

        void Awake()
        {
            ReduceMotion = PlayerPrefs.GetInt(prefsKey, 0) == 1;
            Services.Register<IMotionSettings>(this);
        }

        public void SetReduceMotion(bool on)
        {
            if (on == ReduceMotion) return;

            ReduceMotion = on;
            PlayerPrefs.SetInt(prefsKey, on ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }

    /// A quick read of the setting for the animation helpers (UiTween and the scene fade). False when no service is
    /// registered, e.g. in unit tests.
    public static class MotionPreference
    {
        public static bool Reduced => Services.TryGet(out IMotionSettings settings) && settings.ReduceMotion;
    }
}
