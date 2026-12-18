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

        // 28 Nov 2026 (the developer: "The fog isn't close enough too, make it so I can adjust the fog in sandbox
        // mode"): the border fog's numbers moved here from TownBorderFog, so Recreo → Configuration → Town edits them (live in
        // Play Mode and, with TownBorderFog → Preview In Edit Mode, in the Scene view), and the fog starts closer.
        [Header("Border fog")]
        [Tooltip("Half the clear length along the street, in metres from the town's middle: past it each end of the street fades into the fog. The walking area ends at 20 m; the shophouse row at 39 m.")]
        [Min(1f)] [SerializeField] float fogHalfLength = 19f;
        [Tooltip("The clear area's edge toward the camera (metres, local z): past it, behind the hedge, everything fades. The pavement ends at 13 m, the hedge at 14.5 m, the verge at 18 m.")]
        [SerializeField] float fogNearEdge = 13.5f;
        [Tooltip("Metres over which the fog thickens from clear to its strongest. Smaller = a sharper edge.")]
        [Min(0.5f)] [SerializeField] float fogFade = 7f;
        [Tooltip("How much the fog hides at its strongest (1 = the world past the line disappears into the haze colour).")]
        [Range(0f, 1f)] [SerializeField] float fogStrength = 1f;
        [Tooltip("Seconds the fog takes to come in when the town screen opens, and to go when it closes.")]
        [Min(0f)] [SerializeField] float fogBlendSeconds = 1f;

        // 28 Nov 2026 (the developer: "Add an option in sandbox tuning for adding an image to this poster placeholder at
        // bus stop"): the picture on the bus shelter's poster (Town_Walk → Poster_BusStop, shown by TownPosterView).
        [Header("Bus stop poster")]
        [Tooltip("The picture on the bus shelter's poster at Campus Bus Stop. Empty = the placeholder (PH_BusStopPoster). Any image works: it is cropped to fill the poster (1.14 x 1.44 m, portrait) without stretching. Drop one on the box in Recreo → Configuration → Town.")]
        [SerializeField] Texture2D busStopPoster;
        [Tooltip("Zooms into the picture (1 = the whole picture fills the poster, cropped only to fit its shape).")]
        [Range(1f, 4f)] [SerializeField] float posterZoom = 1f;
        [Tooltip("Moves the crop across the picture (-1 to 1 each way; 0 = centred).")]
        [SerializeField] Vector2 posterOffset;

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
        public float FogHalfLength => fogHalfLength;
        public float FogNearEdge => fogNearEdge;
        public float FogFade => fogFade;
        public float FogStrength => fogStrength;
        public float FogBlendSeconds => fogBlendSeconds;
        public Texture2D BusStopPoster => busStopPoster;
        public float PosterZoom => posterZoom;
        public Vector2 PosterOffset => posterOffset;
    }
}
