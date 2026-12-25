using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// The tutorial (D81): its lessons in order and how it feels. Edited in the Inspector (Data/Tutorial/
    /// TutorialConfig.asset) or Recreo → Configuration. A new mechanic is a new TutorialLesson asset added to Lessons.
    [CreateAssetMenu(menuName = "Recreo/Config/Tutorial Config", fileName = "TutorialConfig")]
    public class TutorialConfig : ScriptableObject
    {
        [Tooltip("The lessons, played in this order in one run.")]
        [SerializeField] List<TutorialLesson> lessons = new();
        [Tooltip("D86: the lessons on the sky island, played before the practice room's (walking, then the tower door's card).")]
        [SerializeField] List<TutorialLesson> skyIslandLessons = new();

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
        [Tooltip("D89: wrong sorts that contaminate a bin in the dirty-bin lessons (a lesson's Soil Steps count out of it). Only the soiled bin can get dirty here.")]
        [SerializeField, Range(1, 10)] int contaminateAfter = 3;
        [Tooltip("Seconds the practice room's door takes to swing open.")]
        [SerializeField, Range(0.2f, 3f)] float doorOpenSeconds = 1.1f;
        [Tooltip("How far the door swings open, in degrees.")]
        [SerializeField, Range(30f, 120f)] float doorOpenDegrees = 95f;

        [Header("Skip (D90)")]
        [Tooltip("Seconds the player must hold Skip before the tutorial is skipped (on the sky island and in the practice room).")]
        [SerializeField, Range(0.3f, 3f)] float skipHoldSeconds = 1f;

        [Header("Sky island (D86)")]
        [Tooltip("Where the camera sits from the player, in metres (it follows at this offset and never turns).")]
        [SerializeField] Vector3 islandCameraOffset = new(0f, 7.5f, -9.5f);
        [Tooltip("The point the camera looks at, from the player (a little ahead, so more of the way is seen).")]
        [SerializeField] Vector3 islandAimOffset = new(0f, 0.6f, 2.2f);
        [Tooltip("The camera's vertical field of view, in degrees.")]
        [SerializeField, Range(20f, 80f)] float islandFieldOfView = 40f;
        [Tooltip("How softly the camera catches up with the player (0 = locked on).")]
        [SerializeField, Range(0f, 3f)] float islandFollowDamping = 0.6f;
        [Tooltip("Walking speed on the island, in metres a second.")]
        [SerializeField, Range(1f, 8f)] float islandWalkSpeed = 3.2f;
        [Tooltip("How close to the tower door's stand point counts as there (the card opens).")]
        [SerializeField, Range(0.2f, 3f)] float islandArriveDistance = 0.9f;
        [Tooltip("Seconds the tower door takes to open after Enter, before the practice room loads.")]
        [SerializeField, Range(0f, 3f)] float islandDoorSeconds = 0.9f;
        [Tooltip("The wind's loudness on the island (× the sound effects volume).")]
        [SerializeField, Range(0f, 1f)] float windVolume = 0.55f;
        [Tooltip("Seconds the wind takes to fade in when the island opens, and out when it closes.")]
        [SerializeField, Range(0f, 5f)] float windFadeSeconds = 1.5f;

        public IReadOnlyList<TutorialLesson> Lessons => lessons;
        public IReadOnlyList<TutorialLesson> SkyIslandLessons => skyIslandLessons;
        public string HudLabelKey => hudLabelKey;
        public string SettingKey => settingKey;
        public float SpawnDelaySeconds => spawnDelaySeconds;
        public float NextLessonDelaySeconds => nextLessonDelaySeconds;
        public float BinArriveSeconds => binArriveSeconds;
        public float SlowMotionScale => slowMotionScale;
        public float TokenSeconds => tokenSeconds;
        public int FullBinCapacity => fullBinCapacity;
        public int ContaminateAfter => contaminateAfter;
        public float DoorOpenSeconds => doorOpenSeconds;
        public float DoorOpenDegrees => doorOpenDegrees;
        public float SkipHoldSeconds => skipHoldSeconds;
        public Vector3 IslandCameraOffset => islandCameraOffset;
        public Vector3 IslandAimOffset => islandAimOffset;
        public float IslandFieldOfView => islandFieldOfView;
        public float IslandFollowDamping => islandFollowDamping;
        public float IslandWalkSpeed => islandWalkSpeed;
        public float IslandArriveDistance => islandArriveDistance;
        public float IslandDoorSeconds => islandDoorSeconds;
        public float WindVolume => windVolume;
        public float WindFadeSeconds => windFadeSeconds;

#if UNITY_EDITOR
        /// Editor only (Recreo → Tools → Tutorial): sets the lesson list.
        public void EditorSetLessons(List<TutorialLesson> list) => lessons = list;

        /// Editor only (Recreo → Tools → Tutorial): sets the sky island's lesson list (D86).
        public void EditorSetSkyIslandLessons(List<TutorialLesson> list) => skyIslandLessons = list;
#endif
    }
}
