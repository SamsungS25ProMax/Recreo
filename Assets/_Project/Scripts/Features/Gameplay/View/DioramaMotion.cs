using Recreo.Common;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The gentle life in a diorama (D66): the objects named Sway_* in Blender (trees, plants, lanterns) lean a little
    /// back and forth around their own origin, the Drift_* clouds drift slowly to each side, the Spin_* fans turn
    /// round the vertical axis (10 Nov 2026), and the camera sways a tiny amount. The lists are filled by Recreo → Tools → Rebuild diorama rigs (no searching while the game runs).
    /// Game time, so it stops while the game is paused; still with Reduce animations. Amounts and speeds are in
    /// DioramaConfig (Configuration → Visual Effects). The leaves' quicker flutter is in the shader (Recreo/3D/Diorama, Wind).
    /// The diorama is only drawn a few times a second (DioramaRig), so the motion is updated to match what is drawn.
    public class DioramaMotion : MonoBehaviour
    {
        [SerializeField] DioramaConfig config;
        [Tooltip("Trees, plants and lanterns that lean (Sway_* in Blender).")]
        [SerializeField] Transform[] swaying;
        [Tooltip("Clouds that drift (Drift_* in Blender).")]
        [SerializeField] Transform[] drifting;
        [Tooltip("Fans that turn round the vertical axis (Spin_* in Blender).")]
        [SerializeField] Transform[] spinning;
        [Tooltip("The diorama's camera (a tiny sway).")]
        [SerializeField] Transform cameraTransform;

        Quaternion[] swayRest;
        Vector3[] driftRest;
        Quaternion[] spinRest;
        Quaternion cameraRest;
        bool captured;

        /// Menu screens (D69): a Cinemachine brain places the camera, so Update leaves it alone and the rig calls
        /// SwayCamera right after the brain, before drawing. Set by DioramaRig.
        public bool CameraFollowsBrain { get; set; }

        /// Adds the tiny camera sway to wherever the brain has just put the camera (the brain sets the rotation again
        /// every frame, so the sway never adds up).
        public void SwayCamera()
        {
            if (cameraTransform == null || config == null || UiTween.Reduced) return;
            cameraTransform.rotation *= CameraSway(Time.time);
        }

        Quaternion CameraSway(float t)
        {
            var yaw = Mathf.Sin(t * 0.07f * Mathf.PI * 2f) * config.CameraSwayDegrees;
            var pitch = Mathf.Sin(t * 0.05f * Mathf.PI * 2f + 1f) * config.CameraSwayDegrees * 0.4f;
            return Quaternion.Euler(pitch, yaw, 0f);
        }

        void Awake() => Capture();

        void Capture()
        {
            if (captured) return;
            captured = true;
            swayRest = new Quaternion[swaying?.Length ?? 0];
            for (var i = 0; i < swayRest.Length; i++) swayRest[i] = swaying[i] != null ? swaying[i].localRotation : Quaternion.identity;
            driftRest = new Vector3[drifting?.Length ?? 0];
            for (var i = 0; i < driftRest.Length; i++) driftRest[i] = drifting[i] != null ? drifting[i].localPosition : Vector3.zero;
            spinRest = new Quaternion[spinning?.Length ?? 0];
            for (var i = 0; i < spinRest.Length; i++) spinRest[i] = spinning[i] != null ? spinning[i].rotation : Quaternion.identity;
            if (cameraTransform != null) cameraRest = cameraTransform.localRotation;
        }

        void Update()
        {
            if (config == null) return;
            var still = UiTween.Reduced;
            var t = Time.time;

            for (var i = 0; i < swayRest.Length; i++)
            {
                var s = swaying[i];
                if (s == null) continue;
                if (still) { s.localRotation = swayRest[i]; continue; }
                var phase = i * 1.7f;
                var lean = Mathf.Sin((t * config.SwaySpeed + phase) * Mathf.PI * 2f) * config.SwayDegrees;
                var side = Mathf.Cos((t * config.SwaySpeed * 0.8f + phase) * Mathf.PI * 2f) * config.SwayDegrees * 0.5f;
                s.localRotation = swayRest[i] * Quaternion.Euler(side, 0f, lean);
            }

            for (var i = 0; i < driftRest.Length; i++)
            {
                var d = drifting[i];
                if (d == null) continue;
                if (still) { d.localPosition = driftRest[i]; continue; }
                var offset = Mathf.Sin((t * config.DriftSpeed + i * 0.37f) * Mathf.PI * 2f) * config.DriftMetres;
                d.localPosition = driftRest[i] + Vector3.right * offset;
            }

            // Fans turn round the world's vertical axis through their own origin (the rod), whatever way the model's
            // own axes point after the import from Blender.
            for (var i = 0; i < spinRest.Length; i++)
            {
                var s = spinning[i];
                if (s == null) continue;
                var angle = still ? 0f : Mathf.Repeat(t * config.FanSpeed, 1f) * 360f;
                s.rotation = Quaternion.AngleAxis(angle, Vector3.up) * spinRest[i];
            }

            if (cameraTransform != null && !CameraFollowsBrain)
                cameraTransform.localRotation = still ? cameraRest : cameraRest * CameraSway(t);
        }
    }
}
