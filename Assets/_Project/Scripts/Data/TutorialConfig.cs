using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// The tutorial (D81): its lessons in order and how it feels. Edited in the Inspector (Data/Tutorial/
    /// TutorialConfig.asset) or Recreo → Sandbox. A new mechanic is a new TutorialLesson asset added to Lessons.
    [CreateAssetMenu(menuName = "Recreo/Config/Tutorial Config", fileName = "TutorialConfig")]
    public class TutorialConfig : ScriptableObject
    {
        [Tooltip("The lessons, played in this order in one run.")]
        [SerializeField] List<TutorialLesson> lessons = new();

        [Header("Text (string table keys)")]
        [Tooltip("The HUD's level label during the tutorial.")]
        [SerializeField] string hudLabelKey = "tutorial.hud";
        [Tooltip("The HUD's setting label (the room's name).")]
        [SerializeField] string settingKey = "tutorial.setting";

        [Header("Feel")]
        [Tooltip("Seconds between a lesson's items appearing.")]
        [SerializeField, Range(0f, 2f)] float spawnDelaySeconds = 0.4f;
        [Tooltip("Seconds the bubble waits after a lesson's goal before the next lesson starts (so the last sort can land).")]
        [SerializeField, Range(0f, 3f)] float nextLessonDelaySeconds = 0.9f;
        [Tooltip("Seconds a bin takes to pop up while the others slide aside.")]
        [SerializeField, Range(0.05f, 1.5f)] float binArriveSeconds = 0.45f;
        [Tooltip("Game speed while a missed item flies to its bin in the rescue lesson (1 = normal), so there is time to tap it.")]
        [SerializeField, Range(0.1f, 1f)] float slowMotionScale = 0.35f;
        [Tooltip("Seconds the skill check token stays before it disappears (it comes back until it is tapped).")]
        [SerializeField, Range(3f, 120f)] float tokenSeconds = 30f;
        [Tooltip("How many items fill a bin made full by a lesson (its capacity after it is emptied).")]
        [SerializeField, Range(1, 12)] int fullBinCapacity = 4;
        [Tooltip("Seconds the practice room's door takes to swing open.")]
        [SerializeField, Range(0.2f, 3f)] float doorOpenSeconds = 1.1f;
        [Tooltip("How far the door swings open, in degrees.")]
        [SerializeField, Range(30f, 120f)] float doorOpenDegrees = 95f;

        public IReadOnlyList<TutorialLesson> Lessons => lessons;
        public string HudLabelKey => hudLabelKey;
        public string SettingKey => settingKey;
        public float SpawnDelaySeconds => spawnDelaySeconds;
        public float NextLessonDelaySeconds => nextLessonDelaySeconds;
        public float BinArriveSeconds => binArriveSeconds;
        public float SlowMotionScale => slowMotionScale;
        public float TokenSeconds => tokenSeconds;
        public int FullBinCapacity => fullBinCapacity;
        public float DoorOpenSeconds => doorOpenSeconds;
        public float DoorOpenDegrees => doorOpenDegrees;

#if UNITY_EDITOR
        /// Editor only (Recreo → Tools → Tutorial): sets the lesson list.
        public void EditorSetLessons(List<TutorialLesson> list) => lessons = list;
#endif
    }
}
