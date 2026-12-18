using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.RecyclingGuide;
using Recreo.Town;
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
            EventBus<TownWalkStarted>.Subscribe(OnTownWalkStarted);
            EventBus<ItemAppeared>.Subscribe(OnItemAppeared);
            EventBus<ItemPickedUp>.Subscribe(OnItemPickedUp);
            EventBus<ItemSorted>.Subscribe(OnItemSorted);
            EventBus<ItemWarned>.Subscribe(OnItemWarned);
            EventBus<ItemMissed>.Subscribe(OnItemMissed);
            EventBus<StreakReached>.Subscribe(OnStreakReached);
            EventBus<ComboStarted>.Subscribe(OnComboStarted);
            EventBus<GoldenItemAppeared>.Subscribe(OnGoldenItemAppeared);
            EventBus<SkillTokenAppeared>.Subscribe(OnSkillTokenAppeared);
            EventBus<SkillCheckRoundWarned>.Subscribe(OnSkillCheckRoundWarned);
            EventBus<SkillCheckRoundEnded>.Subscribe(OnSkillCheckRoundEnded);
            EventBus<SkillCheckFinished>.Subscribe(OnSkillCheckFinished);
            EventBus<MysteryItemAppeared>.Subscribe(OnMysteryItemAppeared);
            EventBus<FreezeCharged>.Subscribe(OnFreezeCharged);
            EventBus<FreezeUsed>.Subscribe(OnFreezeUsed);
            EventBus<ItemRescued>.Subscribe(OnItemRescued);
            EventBus<BinFilled>.Subscribe(OnBinFilled);
            EventBus<BinEmptied>.Subscribe(OnBinEmptied);
            EventBus<BinContaminated>.Subscribe(OnBinContaminated);
            EventBus<BinCleaned>.Subscribe(OnBinCleaned);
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
            EventBus<TownWalkStarted>.Unsubscribe(OnTownWalkStarted);
            EventBus<ItemAppeared>.Unsubscribe(OnItemAppeared);
            EventBus<ItemPickedUp>.Unsubscribe(OnItemPickedUp);
            EventBus<ItemSorted>.Unsubscribe(OnItemSorted);
            EventBus<ItemWarned>.Unsubscribe(OnItemWarned);
            EventBus<ItemMissed>.Unsubscribe(OnItemMissed);
            EventBus<StreakReached>.Unsubscribe(OnStreakReached);
            EventBus<ComboStarted>.Unsubscribe(OnComboStarted);
            EventBus<GoldenItemAppeared>.Unsubscribe(OnGoldenItemAppeared);
            EventBus<SkillTokenAppeared>.Unsubscribe(OnSkillTokenAppeared);
            EventBus<SkillCheckRoundWarned>.Unsubscribe(OnSkillCheckRoundWarned);
            EventBus<SkillCheckRoundEnded>.Unsubscribe(OnSkillCheckRoundEnded);
            EventBus<SkillCheckFinished>.Unsubscribe(OnSkillCheckFinished);
            EventBus<MysteryItemAppeared>.Unsubscribe(OnMysteryItemAppeared);
            EventBus<FreezeCharged>.Unsubscribe(OnFreezeCharged);
            EventBus<FreezeUsed>.Unsubscribe(OnFreezeUsed);
            EventBus<ItemRescued>.Unsubscribe(OnItemRescued);
            EventBus<BinFilled>.Unsubscribe(OnBinFilled);
            EventBus<BinEmptied>.Unsubscribe(OnBinEmptied);
            EventBus<BinContaminated>.Unsubscribe(OnBinContaminated);
            EventBus<BinCleaned>.Unsubscribe(OnBinCleaned);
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
        void OnTownWalkStarted(TownWalkStarted evt) => audioService.PlaySfx(config.TownTap, config.TownTapVolume);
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
        void OnSkillTokenAppeared(SkillTokenAppeared evt) => audioService.PlaySfx(config.SkillToken);
        void OnSkillCheckRoundWarned(SkillCheckRoundWarned evt) => audioService.PlaySfx(config.SkillWarning);
        void OnSkillCheckRoundEnded(SkillCheckRoundEnded evt) =>
            audioService.PlaySfx(evt.Hit ? config.SkillHit : config.SkillMiss);

        // No hits: the last miss already sounded, so nothing more.
        void OnSkillCheckFinished(SkillCheckFinished evt)
        {
            if (evt.Hits <= 0) return;
            audioService.PlaySfx(evt.AllHit ? config.SkillPerfect : config.SkillDone);
        }
        void OnMysteryItemAppeared(MysteryItemAppeared evt) => audioService.PlaySfx(config.MysteryAppear);
        void OnFreezeCharged(FreezeCharged evt) => audioService.PlaySfx(config.FreezeCharged);
        void OnFreezeUsed(FreezeUsed evt) => audioService.PlaySfx(config.FreezeUsed);
        void OnItemRescued(ItemRescued evt) => audioService.PlaySfx(config.ItemRescued);
        void OnBinFilled(BinFilled evt) => audioService.PlaySfx(config.BinFull);
        void OnBinEmptied(BinEmptied evt) => audioService.PlaySfx(config.BinEmptied);
        void OnBinContaminated(BinContaminated evt) => audioService.PlaySfx(config.BinContaminated); // D89
        void OnBinCleaned(BinCleaned evt) => audioService.PlaySfx(config.BinCleaned);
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
