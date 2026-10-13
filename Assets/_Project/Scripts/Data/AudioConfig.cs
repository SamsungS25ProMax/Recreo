using UnityEngine;

namespace Recreo.Data
{
    /// Every music track and sound cue. Empty slots are skipped silently.
    [CreateAssetMenu(menuName = "Recreo/Config/Audio", fileName = "AudioConfig")]
    public class AudioConfig : ScriptableObject
    {
        [Header("Music")]
        [SerializeField] AudioClip menuMusic;
        [SerializeField] AudioClip gameplayMusic;

        [Header("Sound effects")]
        [SerializeField] AudioClip correct;
        [SerializeField] AudioClip error;
        [SerializeField] AudioClip click;
        [SerializeField] AudioClip levelComplete;

        public AudioClip MenuMusic => menuMusic;
        public AudioClip GameplayMusic => gameplayMusic;
        public AudioClip Correct => correct;
        public AudioClip Error => error;
        public AudioClip Click => click;
        public AudioClip LevelComplete => levelComplete;
    }
}
