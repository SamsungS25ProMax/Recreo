using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.RecyclingGuide;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Recreo.Audio
{
    /// Turns game events into sound: one AudioConfig slot per event. Lives on the persistent Systems prefab;
    /// no gameplay code references audio.
    public class GameAudio : MonoBehaviour
    {
        [SerializeField] AudioService audioService;
        [SerializeField] AudioConfig config;

        void OnEnable()
        {
            EventBus<UiClicked>.Subscribe(OnUiClicked);
            EventBus<UiHovered>.Subscribe(OnUiHovered);
            EventBus<ItemAppeared>.Subscribe(OnItemAppeared);
            EventBus<ItemPickedUp>.Subscribe(OnItemPickedUp);
            EventBus<ItemSorted>.Subscribe(OnItemSorted);
            EventBus<ItemWarned>.Subscribe(OnItemWarned);
            EventBus<ItemMissed>.Subscribe(OnItemMissed);
            EventBus<StreakReached>.Subscribe(OnStreakReached);
            EventBus<ComboStarted>.Subscribe(OnComboStarted);
            EventBus<GoldenItemAppeared>.Subscribe(OnGoldenItemAppeared);
            EventBus<CountdownTicked>.Subscribe(OnCountdownTicked);
            EventBus<ClockLow>.Subscribe(OnClockLow);
            EventBus<TimeUp>.Subscribe(OnTimeUp);
            EventBus<LevelCompleted>.Subscribe(OnLevelCompleted);
            EventBus<ChallengeFinished>.Subscribe(OnChallengeFinished);
            EventBus<AchievementShown>.Subscribe(OnAchievementShown);
            EventBus<GuideCardUnlocked>.Subscribe(OnGuideCardUnlocked);
            EventBus<ResultStarShown>.Subscribe(OnResultStarShown);
            EventBus<PersonalBestShown>.Subscribe(OnPersonalBestShown);
            EventBus<RankUpShown>.Subscribe(OnRankUpShown);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnDisable()
        {
            EventBus<UiClicked>.Unsubscribe(OnUiClicked);
            EventBus<UiHovered>.Unsubscribe(OnUiHovered);
            EventBus<ItemAppeared>.Unsubscribe(OnItemAppeared);
            EventBus<ItemPickedUp>.Unsubscribe(OnItemPickedUp);
            EventBus<ItemSorted>.Unsubscribe(OnItemSorted);
            EventBus<ItemWarned>.Unsubscribe(OnItemWarned);
            EventBus<ItemMissed>.Unsubscribe(OnItemMissed);
            EventBus<StreakReached>.Unsubscribe(OnStreakReached);
            EventBus<ComboStarted>.Unsubscribe(OnComboStarted);
            EventBus<GoldenItemAppeared>.Unsubscribe(OnGoldenItemAppeared);
            EventBus<CountdownTicked>.Unsubscribe(OnCountdownTicked);
            EventBus<ClockLow>.Unsubscribe(OnClockLow);
            EventBus<TimeUp>.Unsubscribe(OnTimeUp);
            EventBus<LevelCompleted>.Unsubscribe(OnLevelCompleted);
            EventBus<ChallengeFinished>.Unsubscribe(OnChallengeFinished);
            EventBus<AchievementShown>.Unsubscribe(OnAchievementShown);
            EventBus<GuideCardUnlocked>.Unsubscribe(OnGuideCardUnlocked);
            EventBus<ResultStarShown>.Unsubscribe(OnResultStarShown);
            EventBus<PersonalBestShown>.Unsubscribe(OnPersonalBestShown);
            EventBus<RankUpShown>.Unsubscribe(OnRankUpShown);
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        void OnUiClicked(UiClicked evt) => audioService.PlaySfx(config.Click);
        void OnUiHovered(UiHovered evt) => audioService.PlaySfx(config.Hover);
        void OnItemAppeared(ItemAppeared evt) => audioService.PlaySfx(config.ItemAppear);
        void OnItemPickedUp(ItemPickedUp evt) => audioService.PlaySfx(config.PickUp);

        void OnItemSorted(ItemSorted evt)
        {
            audioService.PlaySfx(evt.Correct ? config.Correct : config.Error);
            if (!evt.Correct && evt.ShowGuide) audioService.PlaySfx(config.Guide);
        }

        void OnItemWarned(ItemWarned evt) => audioService.PlaySfx(config.ItemWarning);
        void OnItemMissed(ItemMissed evt) => audioService.PlaySfx(config.Missed);
        void OnStreakReached(StreakReached evt) => audioService.PlaySfx(config.Streak);
        void OnComboStarted(ComboStarted evt) => audioService.PlaySfx(config.ComboStart);
        void OnGoldenItemAppeared(GoldenItemAppeared evt) => audioService.PlaySfx(config.GoldenAppear);
        void OnCountdownTicked(CountdownTicked evt) => audioService.PlaySfx(evt.IsGo ? config.CountdownGo : config.Countdown);
        void OnClockLow(ClockLow evt) => audioService.PlaySfx(config.ClockLow);
        void OnTimeUp(TimeUp evt) => audioService.PlaySfx(config.TimeUp);
        void OnLevelCompleted(LevelCompleted evt) => audioService.PlaySfx(config.LevelComplete);
        void OnChallengeFinished(ChallengeFinished evt) => audioService.PlaySfx(evt.IsNewBest ? config.NewRecord : config.ChallengeOver);
        void OnAchievementShown(AchievementShown evt) => audioService.PlaySfx(config.AchievementUnlocked);
        void OnGuideCardUnlocked(GuideCardUnlocked evt) => audioService.PlaySfx(config.GuideCardUnlocked);
        void OnResultStarShown(ResultStarShown evt) => audioService.PlaySfx(config.StarPop);
        void OnPersonalBestShown(PersonalBestShown evt) => audioService.PlaySfx(config.PersonalBest);
        void OnRankUpShown(RankUpShown evt) => audioService.PlaySfx(config.RankUp);

        void OnSceneLoaded(Scene scene, LoadSceneMode mode) =>
            audioService.PlayMusic(scene.name == SceneNames.Gameplay ? config.GameplayMusic
                : scene.name == SceneNames.Challenge ? config.ChallengeMusic
                : config.MenuMusic);
    }
}
