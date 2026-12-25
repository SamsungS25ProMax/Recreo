using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The level's real-life setting behind the play area (M4). Since D66 (8 Nov 2026) each level has a 3D diorama
    /// (a DioramaRig with its own picture under Scenery); only the current level's is switched on. A level without one,
    /// or dioramas switched off (Configuration → Visual Effects), shows the level's photo instead: the picture fills the
    /// screen without stretching (an AspectRatioFitter in Envelope Parent mode), with a tint above it that keeps bins
    /// and text readable (the diorama is softened by its own view material, so it needs no tint).
    public class SceneryView : MonoBehaviour
    {
        [SerializeField] Image picture;
        [SerializeField] AspectRatioFitter fitter;
        [SerializeField] GameObject tint;
        [Tooltip("Each level's 3D diorama, element 0 = Level 1 (made by Recreo → Tools → Rebuild diorama rigs). Empty or missing: the photo.")]
        [SerializeField] DioramaRig[] levelDioramas;
        [Tooltip("The tutorial's practice room (D81; Dioramas/Diorama_Practice), switched off in the levels.")]
        [SerializeField] DioramaRig practiceDiorama;

        /// The tutorial (D81): the practice room behind the play field instead of a level's setting. With dioramas
        /// switched off, the plain background.
        public void ShowPractice()
        {
            HideLevelRigs(-1);
            picture.gameObject.SetActive(false);
            if (tint != null) tint.SetActive(false);
            if (practiceDiorama == null) return;
            practiceDiorama.gameObject.SetActive(true);
            practiceDiorama.ShowNow();
        }

        void HideLevelRigs(int keep)
        {
            if (levelDioramas == null) return;
            for (var i = 0; i < levelDioramas.Length; i++)
            {
                var rig = levelDioramas[i];
                if (rig == null || i == keep) continue;
                rig.gameObject.SetActive(false);
                if (rig.View != null) rig.View.gameObject.SetActive(false);
            }
        }

        public void Show(int levelNumber, Sprite sprite)
        {
            if (practiceDiorama != null)
            {
                practiceDiorama.gameObject.SetActive(false);
                if (practiceDiorama.View != null) practiceDiorama.View.gameObject.SetActive(false);
            }
            var hasPicture = sprite != null;
            if (hasPicture)
            {
                picture.sprite = sprite;
                fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
            }

            DioramaRig current = null;
            if (levelDioramas != null)
                for (var i = 0; i < levelDioramas.Length; i++)
                {
                    var rig = levelDioramas[i];
                    if (rig == null) continue;
                    var isCurrent = i == levelNumber - 1;
                    rig.gameObject.SetActive(isCurrent);
                    if (isCurrent) current = rig;
                    else if (rig.View != null) rig.View.gameObject.SetActive(false);
                }

            // The diorama hides the photo and its tint itself (its fallback objects) and shows them again if dioramas
            // are switched off while the level runs.
            if (current != null && current.ShowNow()) return;
            picture.gameObject.SetActive(hasPicture);
            if (tint != null) tint.SetActive(hasPicture);
        }
    }
}
