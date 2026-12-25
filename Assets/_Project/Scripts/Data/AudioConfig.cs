using UnityEngine;
using UnityEngine.Serialization;

namespace Recreo.Data
{
    /// Every music track and sound cue, one slot each, so any sound can be swapped in the Inspector.
    /// Empty slots are skipped silently.
    [CreateAssetMenu(menuName = "Recreo/Config/Audio", fileName = "AudioConfig")]
    public class AudioConfig : ScriptableObject
    {
        [Header("Music")]
        [Tooltip("Main menu and the other menu screens.")]
        [SerializeField] AudioClip menuMusic;
        [Tooltip("Practice Room and fallback if a per-level track is empty.")]
        [SerializeField] AudioClip gameplayMusic;
        [Tooltip("Per-level tracks (index 0 = Level 1, 1 = Level 2, 2 = Level 3). Empty slots fall back to Gameplay Music.")]
        [SerializeField] AudioClip[] levelMusic;
        [Tooltip("Challenge mode. Leave empty to use the gameplay music.")]
        [SerializeField] AudioClip challengeMusic;

        [Header("Buttons")]
        [Tooltip("Any button is clicked.")]
        [SerializeField] AudioClip click;
        [Tooltip("The pointer moves onto a button. Leave empty for silence.")]
        [SerializeField] AudioClip hover;

        [Header("Walkable town")]
        [Tooltip("D84: a tap in the walkable town sends the player walking (with the click ripple). Leave empty for silence.")]
        [SerializeField] AudioClip townTap;
        [Tooltip("D84: the town tap's loudness, as a share of the sound-effects volume (it plays on every tap, so it is quieter than a button click).")]
        [Range(0f, 1f)] [SerializeField] float townTapVolume = 0.45f;
        [Tooltip("One slow clap of the player at the end of the talk with Amy (D129).")]
        [SerializeField] AudioClip clap;

        [Header("Tutorial")]
        [Tooltip("The sky island's tower door or the practice room's door opens. Leave empty for silence.")]
        [SerializeField] AudioClip doorOpened;

        [Header("Items")]
        [Tooltip("A new item appears on screen. Leave empty for silence.")]
        [SerializeField] AudioClip itemAppear;
        [Tooltip("The player picks up (starts dragging) an item.")]
        [SerializeField] AudioClip pickUp;
        [Tooltip("An item is dropped in the right bin.")]
        [SerializeField] AudioClip correct;
        [Tooltip("An item is dropped in a wrong bin.")]
        [SerializeField] AudioClip error;
        [Tooltip("The guide appears (played with the wrong-bin sound).")]
        [SerializeField] AudioClip guide;
        [Tooltip("An item has its last 2 seconds before it disappears (once per item). Leave empty for silence.")]
        [SerializeField] AudioClip itemWarning;
        [Tooltip("An item disappears before it was sorted.")]
        [SerializeField] AudioClip missed;
        [Tooltip("The streak message appears (2 or more first-try sorts in a row).")]
        [SerializeField] AudioClip streak;
        [Tooltip("Challenge: the combo starts (D40). Leave empty for silence.")]
        [SerializeField] AudioClip comboStart;
        [Tooltip("Challenge: a golden item appears (D40). Leave empty for silence.")]
        [SerializeField] AudioClip goldenAppear;
        [Tooltip("A skill check token appears on the field (D56).")]
        [SerializeField] AudioClip skillToken;
        [Tooltip("D94: the heads-up before each skill check round's needle moves (also a bin's emptying or cleaning check). Leave empty for silence.")]
        [SerializeField] AudioClip skillWarning;
        [Tooltip("A skill check round is hit (D56). (Was the Perfect drop's slot.)")]
        [FormerlySerializedAs("perfectDrop")]
        [SerializeField] AudioClip skillHit;
        [Tooltip("A skill check round is missed (D56).")]
        [SerializeField] AudioClip skillMiss;
        [Tooltip("A skill check ends with at least one hit, but not all (D56).")]
        [SerializeField] AudioClip skillDone;
        [Tooltip("A skill check ends with every round hit (D56).")]
        [SerializeField] AudioClip skillPerfect;
        [Tooltip("A mystery item appears (D52). Leave empty for silence.")]
        [SerializeField] AudioClip mysteryAppear;
        [Tooltip("A streak charges the Freeze power-up (D53).")]
        [SerializeField] AudioClip freezeCharged;
        [Tooltip("The player uses Freeze (D53).")]
        [SerializeField] AudioClip freezeUsed;
        [Tooltip("The player catches a missed item for a second chance (D54).")]
        [SerializeField] AudioClip itemRescued;
        [Tooltip("D116: the stray cat runs in for an item.")]
        [SerializeField] AudioClip catAppear;
        [Tooltip("D116: the player taps the cat in time.")]
        [SerializeField] AudioClip catStopped;
        [Tooltip("D117: the tied bag lands on the field.")]
        [SerializeField] AudioClip bagLanded;
        [Tooltip("D117: a tap on the bag that doesn't open it yet.")]
        [SerializeField] AudioClip bagTapped;
        [Tooltip("D117: the bag opens and its items spill out.")]
        [SerializeField] AudioClip bagOpened;
        [Tooltip("D119: the final rush begins.")]
        [SerializeField] AudioClip finalRush;
        [Tooltip("D120: the careless passer-by walks in.")]
        [SerializeField] AudioClip passerBy;
        [Tooltip("D120: they throw an item.")]
        [SerializeField] AudioClip itemThrown;
        [Tooltip("D120: an item they threw hits the screen.")]
        [SerializeField] AudioClip hitScreen;
        [Tooltip("D64: a bin becomes full.")]
        [SerializeField] AudioClip binFull;
        [Tooltip("D64: a full bin is emptied.")]
        [SerializeField] AudioClip binEmptied;
        [Tooltip("D89: a wrong sort makes a bin contaminated.")]
        [SerializeField] AudioClip binContaminated;
        [Tooltip("D89: a contaminated bin is cleaned (its batch is lost).")]
        [SerializeField] AudioClip binCleaned;

        [Header("Clock and rounds")]
        [Tooltip("\"3\", \"2\" and \"1\" of the countdown.")]
        [SerializeField] AudioClip countdown;
        [Tooltip("\"Mula!\" at the end of the countdown.")]
        [SerializeField] AudioClip countdownGo;
        [Tooltip("The clock turns red (10 seconds left).")]
        [SerializeField] AudioClip clockLow;
        [Tooltip("The clock reaches 0:00.")]
        [SerializeField] AudioClip timeUp;
        [Tooltip("A level's results appear.")]
        [SerializeField] AudioClip levelComplete;
        [Tooltip("A Challenge run ends without a new best score.")]
        [SerializeField] AudioClip challengeOver;
        [Tooltip("A Challenge run ends with a new best score.")]
        [SerializeField] AudioClip newRecord;

        [Header("Progress")]
        [Tooltip("An achievement's pop-up appears.")]
        [SerializeField] AudioClip achievementUnlocked;
        [Tooltip("A Recycling Guide card unlocks (played with the correct sound).")]
        [SerializeField] AudioClip guideCardUnlocked;
        [Tooltip("The results card shows a lit star, one at a time (D37). Leave empty for silence.")]
        [SerializeField] AudioClip starPop;
        [Tooltip("The results card shows the \"New best!\" badge (D38). Leave empty for silence.")]
        [SerializeField] AudioClip personalBest;
        [Tooltip("The results card shows the \"Rank up!\" badge (D38). Leave empty for silence.")]
        [SerializeField] AudioClip rankUp;

        public AudioClip MenuMusic => menuMusic;
        public AudioClip GameplayMusic => gameplayMusic;
        public AudioClip ChallengeMusic => challengeMusic != null ? challengeMusic : gameplayMusic;

        public AudioClip MusicForLevel(int levelNumber)
        {
            var i = levelNumber - 1;
            if (levelMusic != null && i >= 0 && i < levelMusic.Length && levelMusic[i] != null)
                return levelMusic[i];
            return gameplayMusic;
        }

        public AudioClip Click => click;
        public AudioClip Hover => hover;

        public AudioClip TownTap => townTap;
        public AudioClip DoorOpened => doorOpened;
        public float TownTapVolume => townTapVolume;
        public AudioClip Clap => clap;

        public AudioClip ItemAppear => itemAppear;
        public AudioClip PickUp => pickUp;
        public AudioClip Correct => correct;
        public AudioClip Error => error;
        public AudioClip Guide => guide;
        public AudioClip ItemWarning => itemWarning;
        public AudioClip Missed => missed;
        public AudioClip Streak => streak;
        public AudioClip ComboStart => comboStart;
        public AudioClip GoldenAppear => goldenAppear;
        public AudioClip SkillToken => skillToken;
        public AudioClip SkillWarning => skillWarning;
        public AudioClip SkillHit => skillHit;
        public AudioClip SkillMiss => skillMiss;
        public AudioClip SkillDone => skillDone;
        public AudioClip SkillPerfect => skillPerfect;
        public AudioClip MysteryAppear => mysteryAppear;
        public AudioClip FreezeCharged => freezeCharged;
        public AudioClip FreezeUsed => freezeUsed;
        public AudioClip ItemRescued => itemRescued;
        public AudioClip CatAppear => catAppear;
        public AudioClip CatStopped => catStopped;
        public AudioClip BagLanded => bagLanded;
        public AudioClip BagTapped => bagTapped;
        public AudioClip BagOpened => bagOpened;
        public AudioClip FinalRush => finalRush;
        public AudioClip PasserBy => passerBy;
        public AudioClip ItemThrown => itemThrown;
        public AudioClip HitScreen => hitScreen;
        public AudioClip BinFull => binFull;
        public AudioClip BinEmptied => binEmptied;
        public AudioClip BinContaminated => binContaminated;
        public AudioClip BinCleaned => binCleaned;

        public AudioClip Countdown => countdown;
        public AudioClip CountdownGo => countdownGo;
        public AudioClip ClockLow => clockLow;
        public AudioClip TimeUp => timeUp;
        public AudioClip LevelComplete => levelComplete;
        public AudioClip ChallengeOver => challengeOver;
        public AudioClip NewRecord => newRecord;

        public AudioClip AchievementUnlocked => achievementUnlocked;
        public AudioClip GuideCardUnlocked => guideCardUnlocked;
        public AudioClip StarPop => starPop;
        public AudioClip PersonalBest => personalBest;
        public AudioClip RankUp => rankUp;
    }
}
