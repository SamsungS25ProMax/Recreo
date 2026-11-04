using Recreo.Core;
using Recreo.Data;
using TMPro;
using UnityEngine;

namespace Recreo.Common
{
    /// A soft shadow under a title (D59, Text shadows in UiLookConfig), using TextMeshPro's own "underlay". It turns
    /// the underlay on or off in this text's material copy and sets its colour, offset and softness from the
    /// UiLookConfig service, only when they change. Works with any TextMeshPro font whose shader supports underlay (the
    /// default SDF ones do). A small cosmetic helper (UNITY_ARCHITECTURE.md §14).
    [RequireComponent(typeof(TMP_Text))]
    public class UiTextShadow : MonoBehaviour
    {
        TMP_Text text;
        UiLookConfig look;
        bool shown;
        Vector2 shownOffset;
        float shownSoftness = -1f;
        float shownStrength;
        Color shownColour;
        float shownInk = -1f;

        void Awake() => text = GetComponent<TMP_Text>();

        void OnEnable()
        {
            Services.TryGet(out look);
            shownSoftness = -1f;
        }

        void LateUpdate()
        {
            if (look == null && !Services.TryGet(out look)) return;

            var on = look.TextShadows;
            var ink = look.TitleInk ? look.TitleInkWidth : 0f;
            if (Mathf.Approximately(ink, shownInk) && on == shown && look.TextShadowOffset == shownOffset && Mathf.Approximately(look.TextShadowSoftness, shownSoftness) &&
                Mathf.Approximately(look.TextShadowStrength, shownStrength) && look.ShadowColor == shownColour)
                return;

            shown = on;
            shownOffset = look.TextShadowOffset;
            shownSoftness = look.TextShadowSoftness;
            shownStrength = look.TextShadowStrength;
            shownColour = look.ShadowColor;
            shownInk = ink;

            var material = text.fontMaterial; // this text's own copy
            if (on)
            {
                material.EnableKeyword(ShaderUtilities.Keyword_Underlay);
                var colour = look.ShadowColor;
                colour.a = look.TextShadowStrength;
                material.SetColor(ShaderUtilities.ID_UnderlayColor, colour);
                material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, look.TextShadowOffset.x);
                material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, look.TextShadowOffset.y);
                material.SetFloat(ShaderUtilities.ID_UnderlaySoftness, look.TextShadowSoftness);
                material.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0f);
            }
            else material.DisableKeyword(ShaderUtilities.Keyword_Underlay);

            // D61: the ink outline, matching the UI and the 3D models.
            if (ink > 0f)
            {
                material.EnableKeyword(ShaderUtilities.Keyword_Outline);
                material.SetFloat(ShaderUtilities.ID_OutlineWidth, ink);
                material.SetColor(ShaderUtilities.ID_OutlineColor, look.InkColor);
            }
            else
            {
                material.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
                material.DisableKeyword(ShaderUtilities.Keyword_Outline);
            }
            text.UpdateMeshPadding();
            text.SetVerticesDirty();
        }
    }
}
