using Recreo.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The soft shadow behind a 3D item or bin (D58, Soft shadows in VisualEffectsConfig). It sits on a RawImage just
    /// before the model's RawImage (so it is drawn behind it), shows the same render texture through the
    /// Recreo/UI/SoftShadow shader (a blurred dark copy of the shape), and follows the model's size and place, offset
    /// away from the key light. It reads the switch, offset, blur and strength from the stage's VisualEffectsConfig
    /// every frame, so the Configuration window changes it live. A small cosmetic helper (UNITY_ARCHITECTURE.md §14): it holds no
    /// game rules, and its owner (DraggableItemView or BinView) only hands it the scene's stage.
    [RequireComponent(typeof(RawImage))]
    public class ModelShadowView : MonoBehaviour
    {
        [Tooltip("The model's RawImage this shadow copies (Body/Model).")]
        [SerializeField] RawImage source;
        [Tooltip("The soft shadow material (Recreo/UI/SoftShadow). Each shadow makes its own copy.")]
        [SerializeField] Material shadowMaterial;
        [Tooltip("On for a bin (uses Bin Shadow Offset), off for an item (Item Shadow Offset).")]
        [SerializeField] bool isBin;

        static readonly int ShadowColorId = Shader.PropertyToID("_ShadowColor");
        static readonly int StrengthId = Shader.PropertyToID("_Strength");
        static readonly int RadiusId = Shader.PropertyToID("_Radius");

        RawImage image;
        Material material;
        ModelStage stage;

        void Awake()
        {
            image = GetComponent<RawImage>();
            image.raycastTarget = false;
            image.enabled = false;
        }

        /// The scene's model stage, whose VisualEffectsConfig says whether and how the shadow shows.
        public void UseStage(ModelStage modelStage) => stage = modelStage;

        void LateUpdate()
        {
            var effects = stage != null ? stage.Effects : null;
            var show = effects != null && effects.SoftShadows && shadowMaterial != null && source != null &&
                       source.isActiveAndEnabled && source.texture != null;
            if (image.enabled != show) image.enabled = show;
            if (!show) return;

            if (material == null)
            {
                material = new Material(shadowMaterial) { name = shadowMaterial.name + " (copy)" };
                image.material = material;
            }
            if (image.texture != source.texture) image.texture = source.texture;

            // Same size and place as the model, moved by the offset.
            var from = source.rectTransform;
            var to = image.rectTransform;
            to.anchorMin = from.anchorMin;
            to.anchorMax = from.anchorMax;
            to.pivot = from.pivot;
            to.sizeDelta = from.sizeDelta;
            to.anchoredPosition = from.anchoredPosition + (isBin ? effects.BinShadowOffset : effects.ItemShadowOffset);
            to.localScale = from.localScale;

            var width = Mathf.Max(1f, from.rect.width);
            material.SetFloat(RadiusId, effects.ShadowSoftness / width);
            material.SetFloat(StrengthId, effects.ShadowStrength);
            material.SetColor(ShadowColorId, effects.ShadowColor);
        }

        void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
