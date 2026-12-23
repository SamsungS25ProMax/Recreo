using System.Collections;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.MainMenu
{
    /// One of the main menu's four decorative bins (D59, Menu 3D bins in UiLookConfig). Since D60 its 3D bin is a
    /// permanent ModelRig in the scene, drawing into a saved RenderTexture that the Model RawImage shows, so the 3D bin
    /// is visible in Edit Mode too. In Play the scene's ModelStage adopts the rig (the toon style); with the switch
    /// off the still picture (the Image on this object) shows instead. PopLid opens the lid for a moment (the idle
    /// wiggle calls it). Passive: MainMenuInstaller hands it the stage.
    [RequireComponent(typeof(Image))]
    public class MenuBinView : MonoBehaviour
    {
        [Tooltip("Which bin this is (Recreo → Tools → Rebuild main menu bin rigs uses it to pick the model).")]
        [SerializeField] WasteCategory category;
        [Tooltip("This bin's permanent 3D rig under the scene's ModelStage (D60).")]
        [SerializeField] ModelRig rig;
        [Tooltip("Shows the rig's render texture (child Model, anchored to this bin's bottom centre).")]
        [SerializeField] RawImage model;
        [Tooltip("The 3D bin's soft shadow (child Shadow, before Model).")]
        [SerializeField] ModelShadowView shadow;

        Image picture;
        ModelStage stage;
        ModelSlot slot;
        Transform lidHinge;
        Quaternion lidClosed;
        Coroutine lidMotion;
        UiLookConfig look;

        void Awake() => picture = GetComponent<Image>();

        void OnEnable()
        {
            Services.TryGet(out look);
            DrawRig(true);
        }

        void OnDisable() => DrawRig(false);

        // The rig is on only while its bin is on screen: over the 3D town these bins are switched off, and drawing them
        // anyway cost about 350 draws. The whole rig, not only its camera, which ModelStage switches on again (23 Dec 2026).
        void DrawRig(bool on)
        {
            if (Application.isPlaying && rig != null) rig.gameObject.SetActive(on);
        }

        public WasteCategory Category => category;
        public ModelRig Rig => rig;

        /// Hands this bin's rig to the stage (the toon style, the lid). Without a stage or a rig the still picture shows.
        public void Show(ModelStage modelStage)
        {
            DrawRig(isActiveAndEnabled); // also reached while this object is off (it never got an OnEnable)
            if (modelStage == null || rig == null || model == null || slot != null) return;

            stage = modelStage;
            slot = stage.AdoptRig(rig);
            if (slot == null) return;
            if (slot.Texture != null) model.texture = slot.Texture;
            lidHinge = slot.FindPart("LidHinge");
            if (lidHinge != null) lidClosed = lidHinge.localRotation;
            if (shadow != null) shadow.UseStage(stage);
        }

        void LateUpdate()
        {
            if (look == null) Services.TryGet(out look);
            var in3D = slot != null && (look == null || look.Menu3DBins);
            if (model != null)
            {
                if (model.gameObject.activeSelf != in3D) model.gameObject.SetActive(in3D);
                if (in3D) model.rectTransform.sizeDelta = stage.Config.BinSize * (look != null ? look.MenuBinScale : 1f);
            }
            if (picture.enabled == in3D) picture.enabled = !in3D;
        }

        /// Opens the lid, holds it for a moment and closes it again (real time, so it also works while the menu is the
        /// only thing running). Does nothing for the still picture or a bin without a hinge.
        public void PopLid()
        {
            if (lidHinge == null || !isActiveAndEnabled || (look != null && !look.Menu3DBins)) return;
            if (lidMotion != null) StopCoroutine(lidMotion);
            lidMotion = StartCoroutine(Pop());
        }

        IEnumerator Pop()
        {
            var seconds = stage.Config.LidSeconds;
            yield return UiTween.Run(seconds, true, Ease.OutCubic, ApplyLid);
            for (var t = 0f; t < (look != null ? look.LidPopSeconds : 0.5f); t += Time.unscaledDeltaTime) yield return null;
            yield return UiTween.Run(seconds, true, Ease.OutCubic, k => ApplyLid(1f - k));
            lidMotion = null;
        }

        void ApplyLid(float amount)
        {
            if (lidHinge == null) return;
            var config = stage.Config;
            lidHinge.localRotation = lidClosed * Quaternion.AngleAxis(config.LidOpenDegrees * amount, config.LidAxis);
        }
    }
}
