using UnityEngine;

namespace Recreo.Core
{
    public interface IAudioService
    {
        void PlaySfx(AudioClip clip);
        /// Plays a sound effect at a share of the effects volume (0–1), for a sound that comes often (the town tap).
        void PlaySfx(AudioClip clip, float volumeScale);
        void PlayMusic(AudioClip clip);

        /// The player's music volume, 0 (off) to 1 (full). Saved on the device; Reset progress keeps it.
        float MusicVolume { get; set; }
        /// The player's sound-effects volume, 0 (off) to 1 (full). Saved on the device; Reset progress keeps it.
        float SfxVolume { get; set; }
    }

    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class AudioService : MonoBehaviour, IAudioService
    {
        // A slider sends a new value every frame while it is dragged; the device is written once it settles.
        const float SaveDelaySeconds = 0.5f;

        [SerializeField] AudioSource musicSource;
        [SerializeField] AudioSource sfxSource;
        [SerializeField] string musicVolumeKey = "audio.musicVolume";
        [SerializeField] string sfxVolumeKey = "audio.sfxVolume";

        // The mix set on the AudioSources in the Inspector (music quieter than effects); the player's volume scales it.
        float musicBase;
        float sfxBase;
        float musicVolume;
        float sfxVolume;
        float saveAt = -1f;

        void Awake()
        {
            musicBase = musicSource.volume;
            sfxBase = sfxSource.volume;
            musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(musicVolumeKey, 1f));
            sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(sfxVolumeKey, 1f));
            Apply();
            Services.Register<IAudioService>(this);
        }

        public float MusicVolume
        {
            get => musicVolume;
            set
            {
                musicVolume = Mathf.Clamp01(value);
                Apply();
                saveAt = Time.unscaledTime + SaveDelaySeconds;
            }
        }

        public float SfxVolume
        {
            get => sfxVolume;
            set
            {
                sfxVolume = Mathf.Clamp01(value);
                Apply();
                saveAt = Time.unscaledTime + SaveDelaySeconds;
            }
        }

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null && sfxVolume > 0f) sfxSource.PlayOneShot(clip);
        }

        public void PlaySfx(AudioClip clip, float volumeScale)
        {
            if (clip != null && sfxVolume > 0f && volumeScale > 0f) sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }

        public void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip) return;

            musicSource.clip = clip;
            if (clip != null) musicSource.Play();
            else musicSource.Stop();
        }

        void Update()
        {
            if (saveAt < 0f || Time.unscaledTime < saveAt) return;

            Save();
        }

        // Also save when the game closes, in case a slider was let go less than half a second earlier.
        void OnApplicationQuit()
        {
            if (saveAt >= 0f) Save();
        }

        void Save()
        {
            saveAt = -1f;
            PlayerPrefs.SetFloat(musicVolumeKey, musicVolume);
            PlayerPrefs.SetFloat(sfxVolumeKey, sfxVolume);
            PlayerPrefs.Save();
        }

        void Apply()
        {
            musicSource.volume = musicBase * musicVolume;
            sfxSource.volume = sfxBase * sfxVolume;
        }
    }
}
