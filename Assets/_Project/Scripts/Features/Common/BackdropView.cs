using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// The menus' backdrop (D59, Backdrop in UiLookConfig): a gentle gradient and a vignette over the screen's
    /// background, under the buttons and cards. It sits on a full-screen RawImage placed just after the scene's
    /// Background (Recreo → Tools → Apply menu look to open scene puts it there), draws through the Recreo/UI/Backdrop
    /// shader, and reads its values from the UiLookConfig service every frame, so the Configuration window changes it live. It needs
    /// no picture of its own, so replacing the background keeps it working. A small cosmetic helper
    /// (UNITY_ARCHITECTURE.md §14).
    [RequireComponent(typeof(RawImage))]
    public class BackdropView : MonoBehaviour
    {
        [Tooltip("The backdrop material (M_Backdrop, shader Recreo/UI/Backdrop). The view makes its own copy.")]
        [SerializeField] Material backdropMaterial;

        static readonly int GradientTopId = Shader.PropertyToID("_GradientTop");
        static readonly int GradientBottomId = Shader.PropertyToID("_GradientBottom");
        static readonly int VignetteColorId = Shader.PropertyToID("_VignetteColor");
        static readonly int VignetteStrengthId = Shader.PropertyToID("_VignetteStrength");
        static readonly int VignetteStartId = Shader.PropertyToID("_VignetteStart");
        static readonly int VignetteSoftnessId = Shader.PropertyToID("_VignetteSoftness");
        static readonly int AspectId = Shader.PropertyToID("_Aspect");

        RawImage image;
        Material material;
        UiLookConfig look;

        void Awake()
        {
            image = GetComponent<RawImage>();
            image.raycastTarget = false;
            image.texture = null;
        }

        void OnEnable() => Services.TryGet(out look);

        void LateUpdate()
        {
            if (look == null && !Services.TryGet(out look)) return;

            var show = backdropMaterial != null && (look.Gradient || look.Vignette);
            if (image.enabled != show) image.enabled = show;
            if (!show) return;

            if (material == null)
            {
                material = new Material(backdropMaterial) { name = backdropMaterial.name + " (copy)" };
                image.material = material;
            }

            var noColour = new Color(0f, 0f, 0f, 0f);
            material.SetColor(GradientTopId, look.Gradient ? look.GradientTop : noColour);
            material.SetColor(GradientBottomId, look.Gradient ? look.GradientBottom : noColour);
            material.SetColor(VignetteColorId, look.VignetteColor);
            material.SetFloat(VignetteStrengthId, look.Vignette ? look.VignetteStrength : 0f);
            material.SetFloat(VignetteStartId, look.VignetteStart);
            material.SetFloat(VignetteSoftnessId, look.VignetteSoftness);
            var rect = image.rectTransform.rect;
            material.SetFloat(AspectId, rect.height > 0f ? rect.width / rect.height : 1.7778f);
        }

        void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
