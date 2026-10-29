using System;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Common
{
    /// Connects the volume sliders to the audio service: a slider move changes the volume at once (the service
    /// saves it on the device). Created by the Settings, Gameplay and Challenge installers.
    public class AudioSettingsController : IDisposable
    {
        readonly AudioSettingsView view;
        readonly IAudioService audio;
        readonly ILocalizationService text;

        public AudioSettingsController(AudioSettingsView view, IAudioService audio, ILocalizationService text)
        {
            this.view = view;
            this.audio = audio;
            this.text = text;

            view.ShowVolumes(audio.MusicVolume, audio.SfxVolume);
            view.ShowMusicValue(Percent(audio.MusicVolume));
            view.ShowSfxValue(Percent(audio.SfxVolume));

            view.MusicChanged += OnMusicChanged;
            view.SfxChanged += OnSfxChanged;
        }

        void OnMusicChanged(float value)
        {
            audio.MusicVolume = value;
            view.ShowMusicValue(Percent(value));
        }

        void OnSfxChanged(float value)
        {
            audio.SfxVolume = value;
            view.ShowSfxValue(Percent(value));
        }

        string Percent(float volume) => text.Format(TextKeys.SettingsVolumePercent, Mathf.RoundToInt(volume * 100f));

        public void Dispose()
        {
            view.MusicChanged -= OnMusicChanged;
            view.SfxChanged -= OnSfxChanged;
        }
    }
}
