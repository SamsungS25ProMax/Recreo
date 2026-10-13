using UnityEngine;

namespace Recreo.Core
{
    public interface IAudioService
    {
        void PlaySfx(AudioClip clip);
        void PlayMusic(AudioClip clip);
    }

    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class AudioService : MonoBehaviour, IAudioService
    {
        [SerializeField] AudioSource musicSource;
        [SerializeField] AudioSource sfxSource;

        void Awake() => Services.Register<IAudioService>(this);

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null) sfxSource.PlayOneShot(clip);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip) return;

            musicSource.clip = clip;
            if (clip != null) musicSource.Play();
            else musicSource.Stop();
        }
    }
}
