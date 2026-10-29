using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// Two volume sliders, Music and Sound effects, each with its percentage. Used on the Settings screen and in
    /// the pause menu's settings card (UI_AudioSettings.prefab). Reports slider moves; the controller decides.
    public class AudioSettingsView : MonoBehaviour
    {
        [SerializeField] Slider musicSlider;
        [SerializeField] TMP_Text musicValueLabel;
        [SerializeField] Slider sfxSlider;
        [SerializeField] TMP_Text sfxValueLabel;

        public event Action<float> MusicChanged;
        public event Action<float> SfxChanged;

        void Awake()
        {
            musicSlider.onValueChanged.AddListener(value => MusicChanged?.Invoke(value));
            sfxSlider.onValueChanged.AddListener(value => SfxChanged?.Invoke(value));
        }

        /// Sets the sliders without raising the Changed events.
        public void ShowVolumes(float music, float sfx)
        {
            musicSlider.SetValueWithoutNotify(music);
            sfxSlider.SetValueWithoutNotify(sfx);
        }

        public void ShowMusicValue(string text) => musicValueLabel.text = text;
        public void ShowSfxValue(string text) => sfxValueLabel.text = text;
    }
}
