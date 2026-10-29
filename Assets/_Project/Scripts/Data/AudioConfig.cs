using UnityEngine;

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
        [Tooltip("The three levels.")]
        [SerializeField] AudioClip gameplayMusic;
        [Tooltip("Challenge mode. Leave empty to use the gameplay music.")]
        [SerializeField] AudioClip challengeMusic;

        [Header("Buttons")]
        [Tooltip("Any button is clicked.")]
        [SerializeField] AudioClip click;
        [Tooltip("The pointer moves onto a button. Leave empty for silence.")]
        [SerializeField] AudioClip hover;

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
        [Tooltip("An item starts blinking because it is about to disappear. Leave empty for silence.")]
        [SerializeField] AudioClip itemWarning;
        [Tooltip("An item disappears before it was sorted.")]
        [SerializeField] AudioClip missed;
        [Tooltip("The streak message appears (2 or more first-try sorts in a row).")]
        [SerializeField] AudioClip streak;
        [Tooltip("Challenge: the combo starts (D40). Leave empty for silence.")]
        [SerializeField] AudioClip comboStart;
        [Tooltip("Challenge: a golden item appears (D40). Leave empty for silence.")]
        [SerializeField] AudioClip goldenAppear;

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

        public AudioClip Click => click;
        public AudioClip Hover => hover;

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
