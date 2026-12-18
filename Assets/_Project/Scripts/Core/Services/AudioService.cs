using System.Collections;
using UnityEngine;

namespace Recreo.Core
{
    public interface IAudioService
    {
        void PlaySfx(AudioClip clip);
        /// Plays a sound effect at a share of the effects volume (0–1), for a sound that comes often (the town tap).
        void PlaySfx(AudioClip clip, float volumeScale);
        /// Plays a sound effect on a dedicated pitched source so overlapping SFX stay at pitch 1.
        void PlaySfxPitched(AudioClip clip, float pitch, float volumeScale = 1f);
        void PlayMusic(AudioClip clip);
        /// Smoothly muffles (low-pass filters) background music while paused during gameplay.
        void SetMusicMuffled(bool muffled);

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
        const float MusicFadeSeconds = 0.35f;
        const float UnmuffledCutoffHz = 22000f;
        const float MuffledCutoffHz = 650f;
        const float MuffledVolumeScale = 0.72f;
        const float MuffleSpeed = 5.5f;

        [SerializeField] AudioSource musicSource;
        [SerializeField] AudioLowPassFilter musicLowPass;
        [SerializeField] AudioSource sfxSource;
        [SerializeField] AudioSource pitchedSfxSource;
        [SerializeField] string musicVolumeKey = "audio.musicVolume";
        [SerializeField] string sfxVolumeKey = "audio.sfxVolume";

        // The mix set on the AudioSources in the Inspector (music quieter than effects); the player's volume scales it.
        float musicBase;
        float sfxBase;
        float musicVolume;
        float sfxVolume;
        float musicFadeScale = 1f;
        float muffleAmount;
        bool musicMuffled;
        float saveAt = -1f;
        AudioClip targetMusic;
        Coroutine musicFade;

        void Awake()
        {
            musicBase = musicSource.volume;
            sfxBase = sfxSource.volume;
            musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(musicVolumeKey, 1f));
            sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(sfxVolumeKey, 1f));
            if (musicLowPass != null) musicLowPass.cutoffFrequency = UnmuffledCutoffHz;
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

        public void PlaySfxPitched(AudioClip clip, float pitch, float volumeScale = 1f)
        {
            if (clip == null || sfxVolume <= 0f || volumeScale <= 0f) return;
            var src = pitchedSfxSource != null ? pitchedSfxSource : sfxSource;
            src.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            src.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
        }

        public void SetMusicMuffled(bool muffled) => musicMuffled = muffled;

        public void PlayMusic(AudioClip clip)
        {
            if (targetMusic == clip && (musicFade != null || musicSource.clip == clip)) return;
            targetMusic = clip;

            if (musicFade != null) StopCoroutine(musicFade);
            musicFade = null;

            // First start or disabled: switch immediately without a fade-out pause.
            if (!isActiveAndEnabled || !musicSource.isPlaying || musicSource.clip == null)
            {
                musicFadeScale = 1f;
                musicSource.clip = clip;
                Apply();
                if (clip != null) musicSource.Play();
                else musicSource.Stop();
                return;
            }

            musicFade = StartCoroutine(FadeMusic(clip));
        }

        IEnumerator FadeMusic(AudioClip next)
        {
            var half = MusicFadeSeconds * 0.5f;
            var startScale = musicFadeScale;
            for (var t = 0f; t < half; t += Time.unscaledDeltaTime)
            {
                musicFadeScale = Mathf.Lerp(startScale, 0f, t / half);
                Apply();
                yield return null;
            }
            musicFadeScale = 0f;
            Apply();

            musicSource.clip = next;
            if (next != null)
            {
                musicSource.Play();
                for (var t = 0f; t < half; t += Time.unscaledDeltaTime)
                {
                    musicFadeScale = Mathf.Clamp01(t / half);
                    Apply();
                    yield return null;
                }
            }
            else musicSource.Stop();

            musicFadeScale = 1f;
            Apply();
            musicFade = null;
        }

        void Update()
        {
            var muffleTarget = musicMuffled ? 1f : 0f;
            // Hold muffle steady while fading out to silence so leaving from Pause never un-muffles for a split second.
            if ((targetMusic != null || musicFade == null) && !Mathf.Approximately(muffleAmount, muffleTarget))
            {
                muffleAmount = Mathf.MoveTowards(muffleAmount, muffleTarget, MuffleSpeed * Time.unscaledDeltaTime);
                if (musicLowPass != null)
                {
                    // Logarithmic (octave-even) cutoff sweep so the muffle sounds smooth to the ear.
                    var logHz = Mathf.Lerp(Mathf.Log(UnmuffledCutoffHz, 2f), Mathf.Log(MuffledCutoffHz, 2f), muffleAmount);
                    musicLowPass.cutoffFrequency = Mathf.Pow(2f, logHz);
                }
                Apply();
            }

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
            var muffleGain = Mathf.Lerp(1f, MuffledVolumeScale, muffleAmount);
            musicSource.volume = musicBase * musicVolume * musicFadeScale * muffleGain;
            sfxSource.volume = sfxBase * sfxVolume;
            if (pitchedSfxSource != null) pitchedSfxSource.volume = sfxBase * sfxVolume;
        }
    }
}
