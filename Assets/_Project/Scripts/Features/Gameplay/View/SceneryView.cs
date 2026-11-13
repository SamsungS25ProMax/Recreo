using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The level's real-life setting behind the play area (M4). Since D66 (8 Nov 2026) each level has a 3D diorama
    /// (a DioramaRig with its own picture under Scenery); only the current level's is switched on. A level without one,
    /// or dioramas switched off (Sandbox → Visual Effects), shows the level's photo instead: the picture fills the
    /// screen without stretching (an AspectRatioFitter in Envelope Parent mode), with a tint above it that keeps bins
    /// and text readable (the diorama is softened by its own view material, so it needs no tint).
    public class SceneryView : MonoBehaviour
    {
        [SerializeField] Image picture;
        [SerializeField] AspectRatioFitter fitter;
        [SerializeField] GameObject tint;
        [Tooltip("Each level's 3D diorama, element 0 = Level 1 (made by Recreo → Tools → Rebuild diorama rigs). Empty or missing: the photo.")]
        [SerializeField] DioramaRig[] levelDioramas;

        public void Show(int levelNumber, Sprite sprite)
        {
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
