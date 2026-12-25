using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// A soft coloured glow around a 3D bin (D63), replacing the yellow rectangle: a blurred copy of the bin's own shape
    /// (the same render texture as the model, through Recreo/UI/SoftShadow) drawn behind it, a little larger, in a
    /// colour. A wrong drop flashes it red for a moment; the guide's hint pulses it green on the correct bin until the
    /// item is sorted. Sits on Body/Glow in UI_Bin, before Shadow and Model, saved switched off so nothing shows in Edit
    /// Mode. Colours, size and timings come from the stage's PlayFieldConfig (Bin feedback). A small cosmetic view.
    [RequireComponent(typeof(RawImage))]
    public class ModelGlowView : MonoBehaviour
    {
        [Tooltip("The bin's model RawImage this glow copies (Body/Model).")]
        [SerializeField] RawImage source;
        [Tooltip("The soft shadow material (Recreo/UI/SoftShadow); each glow makes its own copy and colours it.")]
        [SerializeField] Material glowMaterial;

        static readonly int ShadowColorId = Shader.PropertyToID("_ShadowColor");
        static readonly int StrengthId = Shader.PropertyToID("_Strength");
        static readonly int RadiusId = Shader.PropertyToID("_Radius");

        RawImage image;
        Material material;
        ModelStage stage;
        float flashLeft;
        bool hint;
        float hintTime;
        bool contaminated;

        void Awake()
        {
            image = GetComponent<RawImage>();
            image.raycastTarget = false;
            image.enabled = false;
        }

        public void UseStage(ModelStage modelStage) => stage = modelStage;

        /// A short red flash: an item was dropped here and it was the wrong bin.
        public void FlashWrong()
        {
            if (stage == null) return;
            flashLeft = stage.Config.WrongFlashSeconds;
        }

        /// The guide's hint on the correct bin: a green glow that pulses until switched off.
        public void SetHint(bool on)
        {
            hint = on;
            hintTime = 0f;
        }

        /// D89: a contaminated bin glows a steady murky colour until it is cleaned (under the red flash and the hint).
        public void SetContaminated(bool on) => contaminated = on;

        void LateUpdate()
        {
            var config = stage != null ? stage.Config : null;
            var live = config != null && glowMaterial != null && source != null && source.isActiveAndEnabled && source.texture != null;
            float strength = 0f;
            Color colour = default;
            if (live && flashLeft > 0f)
            {
                flashLeft -= Time.unscaledDeltaTime;
                var k = Mathf.Clamp01(flashLeft / Mathf.Max(0.01f, config.WrongFlashSeconds));
                strength = config.GlowStrength * k;
                colour = config.WrongGlowColor;
            }
            else if (live && hint)
            {
                hintTime += Time.unscaledDeltaTime;
                var pulse = UiTween.Reduced ? 1f : 0.65f + 0.35f * Mathf.Sin(hintTime * Mathf.PI * 2f / Mathf.Max(0.1f, config.HintPulseSeconds));
                strength = config.GlowStrength * pulse;
                colour = config.HintGlowColor;
            }
            else if (live && contaminated)
            {
                strength = config.GlowStrength * config.ContaminatedGlowStrength;
                colour = config.ContaminatedGlowColor;
            }

            var show = strength > 0.001f;
            if (image.enabled != show) image.enabled = show;
            if (!show) return;

            if (material == null)
            {
                material = new Material(glowMaterial) { name = glowMaterial.name + " (glow)" };
                image.material = material;
            }
            if (image.texture != source.texture) image.texture = source.texture;

            var from = source.rectTransform;
            var to = image.rectTransform;
            to.anchorMin = from.anchorMin;
            to.anchorMax = from.anchorMax;
            to.pivot = from.pivot;
            to.sizeDelta = from.sizeDelta + Vector2.one * (config.GlowSpread * 2f);
            // Grown evenly on every side whatever the pivot (a bin's picture is pivoted at its bottom centre).
            to.anchoredPosition = from.anchoredPosition - config.GlowSpread * new Vector2(1f - 2f * from.pivot.x, 1f - 2f * from.pivot.y);
            to.localScale = from.localScale;

            var width = Mathf.Max(1f, to.rect.width);
            material.SetFloat(RadiusId, config.GlowSoftness / width);
            material.SetFloat(StrengthId, Mathf.Clamp01(strength));
            material.SetColor(ShadowColorId, colour);
        }

        void OnDestroy()
        {
            if (material != null) Destroy(material);
        }
    }
}
