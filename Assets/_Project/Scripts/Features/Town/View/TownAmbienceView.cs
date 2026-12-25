using Recreo.Core;
using UnityEngine;

namespace Recreo.Town
{
    /// Plays soft daytime town ambience (D99, AMB_TownDay.mp3) behind the Main Menu and Walkable Town, fading out
    /// smoothly whenever the Sky Island is shown (so the island's wind plays cleanly on its own) and scaling with the
    /// player's SFX volume setting.
    public class TownAmbienceView : MonoBehaviour
    {
        [SerializeField] AudioSource source;
        [SerializeField, Range(0f, 1f)] float baseVolume = 0.28f;
        [SerializeField, Min(0.05f)] float fadeSeconds = 0.5f;

        IAudioService audioService;
        ISceneLoader sceneLoader;
        Recreo.Tutorial.SkyIslandView skyIsland;

        void Awake()
        {
            if (source == null) source = GetComponent<AudioSource>();
            if (source != null)
            {
                source.loop = true;
                source.spatialBlend = 0f;
                source.volume = 0f;
                if (source.clip != null && !source.isPlaying) source.Play();
            }
        }

        void Update()
        {
            if (source == null || source.clip == null) return;
            if (audioService == null) Services.TryGet(out audioService);
            if (sceneLoader == null) Services.TryGet(out sceneLoader);
            if (skyIsland == null) skyIsland = FindFirstObjectByType<Recreo.Tutorial.SkyIslandView>(FindObjectsInactive.Include);

            var suppressed = (skyIsland != null && skyIsland.Shown)
                || (sceneLoader != null && sceneLoader.IsTransitioning);
            var sfxVol = audioService != null ? audioService.SfxVolume : 1f;
            var target = suppressed ? 0f : baseVolume * sfxVol;
            var step = Time.unscaledDeltaTime / Mathf.Max(0.05f, fadeSeconds);
            source.volume = Mathf.MoveTowards(source.volume, target, step);
        }
    }
}
