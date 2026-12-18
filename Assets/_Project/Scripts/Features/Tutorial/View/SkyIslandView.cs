using System.Collections;
using Recreo.Common;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Tutorial
{
    /// Published when the tutorial's 3D sky island opens or closes (lets GameAudio mute menu music for the wind ambience).
    public readonly struct SkyIslandShownChanged
    {
        public readonly bool Shown;
        public SkyIslandShownChanged(bool shown) => Shown = shown;
    }

    /// The tutorial's sky island in the MainMenu scene (D86, 3 Dec 2026): two floating islands joined by a stone bridge
    /// at golden hour, with a small stone tower whose door leads into the practice room. Saved under
    /// `Dioramas/SkyIsland` (the Blender model Diorama_SkyIsland.fbx on the Diorama3D layer, far from the town so the
    /// menu camera never sees both), built by Recreo → Tools → Tutorial → Build sky island. Passive: SkyIslandController
    /// (through SkyIslandInstaller) opens and closes it and opens its door.
    ///
    /// While the island is shown its own warm sun lights the scene instead of the town's, and its wind plays (a looping
    /// ambience, fading in and out). Every frame the floating rocks bob (Bob_*; still with Reduce animations). The water
    /// flows in its own shader (Recreo/3D/Water, since 3 Dec 2026; it scrolled a picture from here before), the plants
    /// sway in the Diorama shader's wind, and the clouds drift through the DioramaMotion on the same object.
    public class SkyIslandView : MonoBehaviour
    {
        [Header("Places (empties the tool puts at the Blender marks)")]
        [Tooltip("Where the player stands when the island opens.")]
        [SerializeField] Transform startPoint;
        [Tooltip("The spot on the grass the first lesson points at (tap the ground here).")]
        [SerializeField] Transform tapHere;
        [Tooltip("Where the player stands to open the tower door (in front of it).")]
        [SerializeField] Transform doorStand;
        [Tooltip("The middle of the doorway: the pointer and the tap area are here.")]
        [SerializeField] Transform doorTarget;
        [Tooltip("The tower door's tap area (a trigger on the Diorama3D layer): a tap here walks to the door and opens its card.")]
        [SerializeField] Collider doorTap;

        [Header("The door")]
        [Tooltip("Hinge_Door: turns round its origin (the hinge).")]
        [SerializeField] Transform door;
        [Tooltip("+1 or -1: the way round the hinge that swings the door into the tower (set by the tool).")]
        [SerializeField] float doorSign = 1f;
        [Tooltip("How far the door swings open, in degrees.")]
        [SerializeField, Range(30f, 120f)] float doorDegrees = 95f;

        [Header("Light and sound")]
        [Tooltip("The island's own warm sun: on only while the island is shown (a directional light lights every Diorama3D object, the town too).")]
        [SerializeField] Light sun;
        [Tooltip("The town's sun (Diorama_Menu/Sun): switched off while the island is shown, on again after.")]
        [SerializeField] Light townSun;
        [Tooltip("The strong wind (a looping ambience, Audio/Ambience/amb_wind_sky_island.wav).")]
        [SerializeField] AudioSource wind;

        [Header("Life")]
        [Tooltip("The floating rocks (Bob_*): they bob up and down.")]
        [SerializeField] Transform[] bobbing;
        [Tooltip("How far a rock bobs, in metres.")]
        [SerializeField, Range(0f, 1.5f)] float bobMetres = 0.35f;
        [Tooltip("Seconds for one bob up and down.")]
        [SerializeField, Range(1f, 20f)] float bobSeconds = 6f;

        Vector3[] bobRest;
        Quaternion doorClosed;
        bool doorCaptured;
        float windTarget;
        float windFade = 1f;
        Coroutine doorMotion;

        public Transform StartPoint => startPoint;
        public Transform TapHere => tapHere;
        public Transform DoorStand => doorStand;
        public Transform DoorTarget => doorTarget;
        public Collider DoorTap => doorTap;
        public bool Shown { get; private set; }

        void Awake() => Capture();

        void Capture()
        {
            if (bobRest != null) return;
            bobRest = new Vector3[bobbing?.Length ?? 0];
            for (var i = 0; i < bobRest.Length; i++) bobRest[i] = bobbing[i] != null ? bobbing[i].localPosition : Vector3.zero;
            if (door != null && !doorCaptured)
            {
                doorClosed = door.localRotation;
                doorCaptured = true;
            }
        }

        /// The island is shown: its sun on (the town's off), the door shut, the wind fading in to `windVolume`.
        public void Enter(float windVolume, float fadeSeconds)
        {
            Capture();
            Shown = true;
            EventBus<SkyIslandShownChanged>.Publish(new SkyIslandShownChanged(true));
            if (townSun != null) townSun.enabled = false;
            if (sun != null) sun.enabled = true;
            CloseDoor();
            windTarget = Mathf.Clamp01(windVolume);
            windFade = Mathf.Max(0f, fadeSeconds);
            if (wind != null && wind.clip != null)
            {
                if (!wind.isPlaying)
                {
                    wind.volume = 0f;
                    wind.Play();
                }
            }
        }

        /// The island is hidden: the town's sun back, the wind fading out (then stopped).
        public void Exit(float fadeSeconds)
        {
            Shown = false;
            EventBus<SkyIslandShownChanged>.Publish(new SkyIslandShownChanged(false));
            if (sun != null) sun.enabled = false;
            if (townSun != null) townSun.enabled = true;
            windTarget = 0f;
            windFade = Mathf.Max(0f, fadeSeconds);
        }

        /// The wind's loudness now (the sound effects volume changed in the pause of a screen).
        public void SetWindVolume(float volume) => windTarget = Shown ? Mathf.Clamp01(volume) : 0f;

        /// The door swings into the tower over `seconds` (at once with Reduce animations).
        public void OpenDoor(float seconds)
        {
            if (door == null) return;
            Capture();
            if (doorMotion != null) StopCoroutine(doorMotion);
            var open = doorClosed * Quaternion.AngleAxis(doorSign * doorDegrees, DoorAxis());
            if (seconds <= 0f || UiTween.Reduced || !isActiveAndEnabled)
            {
                door.localRotation = open;
                return;
            }
            doorMotion = StartCoroutine(Swing(open, seconds));
        }

        public void CloseDoor()
        {
            if (door == null) return;
            if (doorMotion != null) StopCoroutine(doorMotion);
            doorMotion = null;
            if (doorCaptured) door.localRotation = doorClosed;
        }

        // The hinge turns round the world's up, expressed in the door's own (closed) space: the FBX's axis conversion
        // leaves the door with a turned local frame, so local Y is not always up.
        Vector3 DoorAxis() => Quaternion.Inverse(doorClosed) * (door.parent != null
            ? door.parent.InverseTransformDirection(Vector3.up)
            : Vector3.up);

        IEnumerator Swing(Quaternion open, float seconds)
        {
            var from = door.localRotation;
            for (var t = 0f; t < seconds; t += Time.deltaTime)
            {
                door.localRotation = Quaternion.Slerp(from, open, Ease.OutCubic(t / seconds));
                yield return null;
            }
            door.localRotation = open;
            doorMotion = null;
        }

        /// Where `world` is on the screen (pixels), or false when it is behind the camera.
        public static bool TryScreenPoint(Camera camera, Vector3 world, out Vector2 screen)
        {
            screen = default;
            if (camera == null) return false;
            var p = camera.WorldToScreenPoint(world);
            if (p.z <= 0f) return false;
            screen = p;
            return true;
        }

        void Update()
        {
            Capture();
            var t = Time.time;
            var still = UiTween.Reduced;
            // nothing to move while the island is hidden (it stays in the scene, out of the town camera's reach)
            for (var i = 0; Shown && i < bobRest.Length; i++)
            {
                var rock = bobbing[i];
                if (rock == null) continue;
                if (still) { rock.localPosition = bobRest[i]; continue; }
                var phase = i * 1.37f;
                var up = Mathf.Sin((t / bobSeconds + phase) * Mathf.PI * 2f) * bobMetres;
                rock.localPosition = bobRest[i] + Vector3.up * up;
            }
            if (wind != null)
            {
                var step = windFade > 0f ? Time.unscaledDeltaTime / windFade : 1f;
                wind.volume = Mathf.MoveTowards(wind.volume, windTarget, step * Mathf.Max(windTarget, 0.25f));
                if (!Shown && wind.isPlaying && wind.volume <= 0.001f) wind.Stop();
            }
        }

#if UNITY_EDITOR
        /// Editor only (Recreo → Tools → Tutorial → Build sky island): wires the view.
        public void EditorWire(Transform newStart, Transform newTapHere, Transform newDoorStand, Transform newDoorTarget,
            Collider newDoorTap, Transform newDoor, float newDoorSign, Light newSun, Light newTownSun, AudioSource newWind,
            Transform[] newBobbing)
        {
            startPoint = newStart;
            tapHere = newTapHere;
            doorStand = newDoorStand;
            doorTarget = newDoorTarget;
            doorTap = newDoorTap;
            door = newDoor;
            doorSign = newDoorSign;
            sun = newSun;
            townSun = newTownSun;
            wind = newWind;
            bobbing = newBobbing;
        }
#endif
    }
}
