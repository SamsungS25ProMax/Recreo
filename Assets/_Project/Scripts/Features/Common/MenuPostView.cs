using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Recreo.Common
{
    /// Post-processing on a menu screen (D59, Post-processing in UiLookConfig). Sits on the scene's main camera. The
    /// menu canvas is drawn by this camera (Screen Space – Camera), so URP's post-processing (colour adjustments, bloom,
    /// vignette: each with its own checkbox in the Volume profile) reaches the whole screen. Every frame it switches the
    /// camera's post-processing and the Volume on or off from the UiLookConfig service and gives the Volume the
    /// config's profile. The scene fade and the toasts (the Systems overlay canvas) stay unprocessed, on top. A small
    /// cosmetic helper (UNITY_ARCHITECTURE.md §14).
    [RequireComponent(typeof(Camera))]
    public class MenuPostView : MonoBehaviour
    {
        [Tooltip("The scene's global Volume (PostVolume).")]
        [SerializeField] Volume volume;

        UniversalAdditionalCameraData cameraData;
        UiLookConfig look;

        void Awake() => cameraData = GetComponent<Camera>().GetUniversalAdditionalCameraData();

        void OnEnable() => Services.TryGet(out look);

        void LateUpdate()
        {
            if (look == null && !Services.TryGet(out look)) return;

            var on = look.PostProcessing;
            if (cameraData != null && cameraData.renderPostProcessing != on) cameraData.renderPostProcessing = on;
            if (volume == null) return;
            if (look.PostProfile != null && volume.sharedProfile != look.PostProfile) volume.sharedProfile = look.PostProfile;
            volume.weight = on ? 1f : 0f;
        }
    }
}
