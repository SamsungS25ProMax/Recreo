using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Recreo.Audio
{
    /// Turns game events into sound. Lives on the persistent Systems prefab;
    /// no gameplay code references audio.
    public class GameAudio : MonoBehaviour
    {
        [SerializeField] AudioService audioService;
        [SerializeField] AudioConfig config;

        void OnEnable()
        {
            EventBus<ItemSorted>.Subscribe(OnItemSorted);
            EventBus<LevelCompleted>.Subscribe(OnLevelCompleted);
            EventBus<UiClicked>.Subscribe(OnUiClicked);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            EventBus<ItemSorted>.Unsubscribe(OnItemSorted);
            EventBus<LevelCompleted>.Unsubscribe(OnLevelCompleted);
            EventBus<UiClicked>.Unsubscribe(OnUiClicked);
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnItemSorted(ItemSorted evt) => audioService.PlaySfx(evt.Correct ? config.Correct : config.Error);
        void OnLevelCompleted(LevelCompleted evt) => audioService.PlaySfx(config.LevelComplete);
        void OnUiClicked(UiClicked evt) => audioService.PlaySfx(config.Click);

        void OnSceneLoaded(Scene scene, LoadSceneMode mode) =>
            audioService.PlayMusic(scene.name == SceneNames.Gameplay ? config.GameplayMusic : config.MenuMusic);
    }
}
