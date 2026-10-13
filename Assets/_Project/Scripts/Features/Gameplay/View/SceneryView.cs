using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The level's real-life setting behind the play area (M4). The picture fills the screen without
    /// stretching (an AspectRatioFitter in Envelope Parent mode); a tint above it keeps bins and text readable.
    public class SceneryView : MonoBehaviour
    {
        [SerializeField] Image picture;
        [SerializeField] AspectRatioFitter fitter;
        [SerializeField] GameObject tint;

        public void Show(Sprite sprite)
        {
            var hasPicture = sprite != null;
            picture.gameObject.SetActive(hasPicture);
            if (tint != null) tint.SetActive(hasPicture);
            if (!hasPicture) return;

            picture.sprite = sprite;
            fitter.aspectRatio = sprite.rect.width / sprite.rect.height;
        }
    }
}
