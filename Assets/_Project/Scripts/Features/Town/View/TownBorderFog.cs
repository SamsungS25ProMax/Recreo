using Recreo.Data;
using UnityEngine;

namespace Recreo.Town
{
    /// The walkable town's border fog (28 Nov 2026, Iteration 51, the developer's request "use fog to close the world
    /// border"): past a line round the town (the street's two ends, and the far side of the hedge behind the walking
    /// area) the diorama fades into its haze colour, so the world ends in fog instead of an edge. The Diorama shader
    /// does the fading (BorderFog); this sets its two global values from the fields below, measured from this object
    /// (the town rig), and fades the fog in when the town screen opens and out when it closes, so the main menu's own
    /// camera shots stay as they were. On Dioramas/Diorama_Menu/Town; TownInstaller turns it on and off.
    [ExecuteAlways]
    public class TownBorderFog : MonoBehaviour
    {
        static readonly int BoxId = Shader.PropertyToID("_TownFogBox");
        static readonly int ParamsId = Shader.PropertyToID("_TownFogParams");

        [Tooltip("Where the fog's numbers come from (Data/Config/TownConfig → Border fog, also in Recreo → Configuration → Town). When set, the numbers below are not used.")]
        [SerializeField] TownConfig config;
        [Tooltip("Half the clear length along the street, in metres from this object: past it each end of the street fades into the fog. The shophouse row ends at 39 m. Used only without a config.")]
        [SerializeField, Min(1f)] float halfLength = 26f;
        [Tooltip("The clear area's edge toward the camera (local z, metres): past it, behind the hedge, everything fades. The pavement ends at 13 m, the verge at 18 m.")]
        [SerializeField] float nearEdge = 16f;
        [Tooltip("Metres over which the fog thickens from clear to its strongest.")]
        [SerializeField, Min(0.5f)] float fade = 10f;
        [Tooltip("How much the fog hides at its strongest (1 = the world past the line disappears into the haze colour).")]
        [SerializeField, Range(0f, 1f)] float strength = 1f;
        [Tooltip("Seconds the fog takes to come in when the town screen opens, and to go when it closes.")]
        [SerializeField, Min(0f)] float blendSeconds = 1f;
        [Tooltip("Show the fog in Edit Mode, to tune it (Edit Mode only; in Play it shows while the town screen is open).")]
        [SerializeField] bool previewInEditMode;

        bool visible;
        float amount;

        /// Fades the fog in (the town screen opened) or out (it closed).
        public void SetVisible(bool on)
        {
            visible = on;
            if (BlendSeconds <= 0f) amount = on ? 1f : 0f;
        }

        // The config's numbers when it is set (28 Nov 2026), this component's own otherwise; read every frame, so a
        // change in the Configuration window shows at once.
        float HalfLength => config != null ? config.FogHalfLength : halfLength;
        float NearEdge => config != null ? config.FogNearEdge : nearEdge;
        float Fade => config != null ? config.FogFade : fade;
        float Strength => config != null ? config.FogStrength : strength;
        float BlendSeconds => config != null ? config.FogBlendSeconds : blendSeconds;

        void OnEnable()
        {
            amount = 0f;
            Apply();
        }

        void Update()
        {
            var target = Application.isPlaying ? (visible ? 1f : 0f) : (previewInEditMode ? 1f : 0f);
            amount = BlendSeconds > 0f && Application.isPlaying
                ? Mathf.MoveTowards(amount, target, Time.unscaledDeltaTime / BlendSeconds)
                : target;
            Apply();
        }

        void Apply()
        {
            var p = transform.position;
            Shader.SetGlobalVector(BoxId, new Vector4(p.x, HalfLength, p.z + NearEdge, 0f));
            Shader.SetGlobalVector(ParamsId, new Vector4(Fade, Strength * amount, 0f, 0f));
        }

        // Off whenever this object is (another scene, the Editor between scenes): the levels' dioramas never get it.
        void OnDisable() => Shader.SetGlobalVector(ParamsId, Vector4.zero);

        void OnValidate()
        {
            if (isActiveAndEnabled) Apply();
        }
    }
}
