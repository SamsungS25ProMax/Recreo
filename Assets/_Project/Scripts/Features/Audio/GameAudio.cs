using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.RecyclingGuide;
using Recreo.Town;
using Recreo.Tutorial;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Recreo.Audio
{
    /// Turns game events into sound: one AudioConfig slot per event. Lives on the persistent Systems prefab;
    /// no gameplay code references audio.
    public class GameAudio : MonoBehaviour
    {
        // Ascending Do-Re-Mi-Fa-Sol pitch steps for consecutive Skill Check hits (Valorant-style escalation).
        static readonly float[] SkillHitPitches = { 1.00f, 1.122f, 1.260f, 1.335f, 1.498f };

        [SerializeField] AudioService audioService;
        [SerializeField] AudioConfig config;

        bool inLoadingScreen;
        bool skyIslandShown;
        int activeLevelNumber;

        void OnEnable()
        {
            EventBus<GameplayPaused>.Subscribe(OnGameplayPaused);
            EventBus<LevelStarted>.Subscribe(OnLevelStarted);
            EventBus<LoadingScreenShown>.Subscribe(OnLoadingScreenShown);
            EventBus<LoadingScreenRevealed>.Subscribe(OnLoadingScreenRevealed);
            EventBus<SkyIslandShownChanged>.Subscribe(OnSkyIslandShownChanged);
            EventBus<TutorialLessonStarted>.Subscribe(OnTutorialLessonStarted);
            EventBus<UiClicked>.Subscribe(OnUiClicked);
            EventBus<UiHovered>.Subscribe(OnUiHovered);
            EventBus<TownWalkStarted>.Subscribe(OnTownWalkStarted);
            EventBus<TalkMoment>.Subscribe(OnTalkMoment);
            EventBus<TutorialDoorOpened>.Subscribe(OnTutorialDoorOpened);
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
            EventBus<CatAppeared>.Subscribe(OnCatAppeared);
            EventBus<CatStopped>.Subscribe(OnCatStopped);
            EventBus<BagLanded>.Subscribe(OnBagLanded);
            EventBus<BagTapped>.Subscribe(OnBagTapped);
            EventBus<BagOpened>.Subscribe(OnBagOpened);
            EventBus<FinalRushStarted>.Subscribe(OnFinalRushStarted);
            EventBus<PasserByAppeared>.Subscribe(OnPasserByAppeared);
            EventBus<ItemThrown>.Subscribe(OnItemThrown);
            EventBus<ItemHitScreen>.Subscribe(OnItemHitScreen);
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
            EventBus<GameplayPaused>.Unsubscribe(OnGameplayPaused);
            EventBus<LevelStarted>.Unsubscribe(OnLevelStarted);
            EventBus<LoadingScreenShown>.Unsubscribe(OnLoadingScreenShown);
            EventBus<LoadingScreenRevealed>.Unsubscribe(OnLoadingScreenRevealed);
            EventBus<SkyIslandShownChanged>.Unsubscribe(OnSkyIslandShownChanged);
            EventBus<TutorialLessonStarted>.Unsubscribe(OnTutorialLessonStarted);
            EventBus<UiClicked>.Unsubscribe(OnUiClicked);
            EventBus<UiHovered>.Unsubscribe(OnUiHovered);
            EventBus<TownWalkStarted>.Unsubscribe(OnTownWalkStarted);
            EventBus<TalkMoment>.Unsubscribe(OnTalkMoment);
            EventBus<TutorialDoorOpened>.Unsubscribe(OnTutorialDoorOpened);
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
            EventBus<CatAppeared>.Unsubscribe(OnCatAppeared);
            EventBus<CatStopped>.Unsubscribe(OnCatStopped);
            EventBus<BagLanded>.Unsubscribe(OnBagLanded);
            EventBus<BagTapped>.Unsubscribe(OnBagTapped);
            EventBus<BagOpened>.Unsubscribe(OnBagOpened);
            EventBus<FinalRushStarted>.Unsubscribe(OnFinalRushStarted);
            EventBus<PasserByAppeared>.Unsubscribe(OnPasserByAppeared);
            EventBus<ItemThrown>.Unsubscribe(OnItemThrown);
            EventBus<ItemHitScreen>.Unsubscribe(OnItemHitScreen);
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
        void OnTutorialDoorOpened(TutorialDoorOpened evt) => audioService.PlaySfx(config.DoorOpened);

        void OnTownWalkStarted(TownWalkStarted evt) => audioService.PlaySfx(config.TownTap, config.TownTapVolume);
        void OnTalkMoment(TalkMoment evt) => audioService.PlaySfx(evt.Kind switch
        {
            TalkMomentKind.CanTaken => config.PickUp,
            TalkMomentKind.CanBinned => config.Correct,
            _ => config.Clap,
        });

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
        void OnSkillCheckRoundEnded(SkillCheckRoundEnded evt)
        {
            if (!evt.Hit) { audioService.PlaySfx(config.SkillMiss); return; }
            var idx = Mathf.Clamp(evt.HitCount - 1, 0, SkillHitPitches.Length - 1);
            audioService.PlaySfxPitched(config.SkillHit, SkillHitPitches[idx]);
        }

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
        void OnCatAppeared(CatAppeared evt) => audioService.PlaySfx(config.CatAppear);
        void OnCatStopped(CatStopped evt) => audioService.PlaySfx(config.CatStopped);
        void OnBagLanded(BagLanded evt) => audioService.PlaySfx(config.BagLanded);
        void OnBagTapped(BagTapped evt) => audioService.PlaySfx(config.BagTapped);
        void OnBagOpened(BagOpened evt) => audioService.PlaySfx(config.BagOpened);
        void OnFinalRushStarted(FinalRushStarted evt) => audioService.PlaySfx(config.FinalRush);
        void OnPasserByAppeared(PasserByAppeared evt) => audioService.PlaySfx(config.PasserBy);
        void OnItemThrown(ItemThrown evt) => audioService.PlaySfx(config.ItemThrown);
        void OnItemHitScreen(ItemHitScreen evt) => audioService.PlaySfx(config.HitScreen);
        void OnBinFilled(BinFilled evt) => audioService.PlaySfx(config.BinFull);
        void OnBinEmptied(BinEmptied evt) => audioService.PlaySfx(config.BinEmptied);
        void OnBinContaminated(BinContaminated evt) => audioService.PlaySfx(config.BinContaminated); // D89
        void OnBinCleaned(BinCleaned evt) => audioService.PlaySfx(config.BinCleaned);
        void OnGameplayPaused(GameplayPaused evt) => audioService.SetMusicMuffled(evt.Paused);
        void OnLevelStarted(LevelStarted evt) => activeLevelNumber = evt.LevelNumber;

        void OnLoadingScreenShown(LoadingScreenShown evt)
        {
            inLoadingScreen = true;
            audioService.PlayMusic(null);
        }

        void OnLoadingScreenRevealed(LoadingScreenRevealed evt)
        {
            inLoadingScreen = false;
            audioService.SetMusicMuffled(false);
            var scene = SceneManager.GetActiveScene().name;
            if (scene != SceneNames.Gameplay && scene != SceneNames.Challenge && !skyIslandShown)
                audioService.PlayMusic(config.MenuMusic);
        }

        void OnSkyIslandShownChanged(SkyIslandShownChanged evt)
        {
            skyIslandShown = evt.Shown;
            if (evt.Shown)
                audioService.PlayMusic(null);
            else if (!inLoadingScreen)
                audioService.PlayMusic(config.MenuMusic);
        }

        void OnTutorialLessonStarted(TutorialLessonStarted evt)
        {
            if (!inLoadingScreen && SceneManager.GetActiveScene().name == SceneNames.Gameplay)
                audioService.PlayMusic(config.GameplayMusic);
        }

        void OnCountdownTicked(CountdownTicked evt)
        {
            audioService.PlaySfx(evt.IsGo ? config.CountdownGo : config.Countdown);
            if (!evt.IsGo)
            {
                // Keep countdown quiet (including after Pause → Restart) so music drops right on GO!
                audioService.PlayMusic(null);
                return;
            }
            var scene = SceneManager.GetActiveScene().name;
            if (scene == SceneNames.Gameplay) audioService.PlayMusic(config.MusicForLevel(activeLevelNumber));
            else if (scene == SceneNames.Challenge) audioService.PlayMusic(config.ChallengeMusic);
        }
        void OnClockLow(ClockLow evt) => audioService.PlaySfx(config.ClockLow);
        void OnTimeUp(TimeUp evt) => audioService.PlaySfx(config.TimeUp);
        void OnLevelCompleted(LevelCompleted evt) => audioService.PlaySfx(config.LevelComplete);
        void OnChallengeFinished(ChallengeFinished evt) => audioService.PlaySfx(evt.IsNewBest ? config.NewRecord : config.ChallengeOver);
        void OnAchievementShown(AchievementShown evt) => audioService.PlaySfx(config.AchievementUnlocked);
        void OnGuideCardUnlocked(GuideCardUnlocked evt) => audioService.PlaySfx(config.GuideCardUnlocked);
        void OnResultStarShown(ResultStarShown evt) => audioService.PlaySfx(config.StarPop);
        void OnPersonalBestShown(PersonalBestShown evt) => audioService.PlaySfx(config.PersonalBest);
        void OnRankUpShown(RankUpShown evt) => audioService.PlaySfx(config.RankUp);

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            audioService.SetMusicMuffled(false);
            activeLevelNumber = 0;
            if (scene.name == SceneNames.Gameplay || scene.name == SceneNames.Challenge)
            {
                skyIslandShown = false;
                // Wait until the 3-2-1 countdown finishes (GO!) or tutorial begins.
                audioService.PlayMusic(null);
                return;
            }
            if (!inLoadingScreen && !skyIslandShown)
                audioService.PlayMusic(config.MenuMusic);
        }
    }
}
