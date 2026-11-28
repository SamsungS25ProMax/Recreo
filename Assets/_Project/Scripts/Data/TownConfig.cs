using UnityEngine;

namespace Recreo.Data
{
    /// The walkable town's settings (28 Nov 2026): walking, the camera's angle and distance, and when a spot counts as
    /// clean. Edit the asset (Data/Config/TownConfig) in the Inspector; changes apply the next time the town opens.
    [CreateAssetMenu(menuName = "Recreo/Config/Town", fileName = "TownConfig")]
    public class TownConfig : ScriptableObject
    {
        [Header("Spots")]
        [Tooltip("Best stars a level needs before its town spot turns clean (its litter disappears). 1 = any star.")]
        [Range(0, 3)] [SerializeField] int cleanStars = 1;
        [Tooltip("How close (metres) the player must be to a spot's stand point for its card to open.")]
        [Min(0.1f)] [SerializeField] float arriveDistance = 0.6f;

        [Header("Walking")]
        [Tooltip("Walking speed in metres per second.")]
        [Min(0.5f)] [SerializeField] float walkSpeed = 3.2f;
        [Tooltip("How far a leg or arm swings while walking, in degrees.")]
        [Range(0f, 60f)] [SerializeField] float swingDegrees = 30f;
        [Tooltip("Steps per metre walked (a full stride is two steps).")]
        [Min(0.1f)] [SerializeField] float stepsPerMetre = 1.5f;
        [Tooltip("How far the body bobs up on each step, in metres.")]
        [Range(0f, 0.1f)] [SerializeField] float bob = 0.035f;

        [Header("Camera")]
        [Tooltip("Where the camera sits relative to the player, in metres (the town is built to be seen from +z, so z stays positive). The camera looks down at the town from this offset at a fixed angle; it never turns.")]
        [SerializeField] Vector3 cameraOffset = new(-4f, 12f, 15f);
        [Tooltip("The point the camera looks at, relative to the player, in metres: a few metres ahead of them (toward the shophouses, -z), so the street in front fills the screen and little of the ground behind them shows. Its angle is fixed from this and Camera Offset.")]
        [SerializeField] Vector3 aimOffset = new(0f, 0.5f, -4.5f);
        [Tooltip("The camera's field of view in degrees. Lower looks flatter, more like an isometric game.")]
        [Range(10f, 60f)] [SerializeField] float fieldOfView = 30f;
        [Tooltip("How softly the camera follows (seconds to catch up). 0 = rigidly.")]
        [Range(0f, 2f)] [SerializeField] float followDamping = 0.35f;

        [Header("Testing")]
        [Tooltip("Shows every spot open and dirty whatever this device's save says, so the litter can be checked on a device that has already finished the levels. Leave off in builds.")]
        [SerializeField] bool previewAllDirty;

        public int CleanStars => cleanStars;
        public bool PreviewAllDirty => previewAllDirty;
        public float ArriveDistance => arriveDistance;
        public float WalkSpeed => walkSpeed;
        public float SwingDegrees => swingDegrees;
        public float StepsPerMetre => stepsPerMetre;
        public float Bob => bob;
        public Vector3 CameraOffset => cameraOffset;
        public Vector3 AimOffset => aimOffset;
        public float FieldOfView => fieldOfView;
        public float FollowDamping => followDamping;
    }
}
