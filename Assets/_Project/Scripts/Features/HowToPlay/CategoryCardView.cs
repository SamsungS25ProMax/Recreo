using Recreo.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.HowToPlay
{
    /// One example bin with its name and teaching sentence. Since v1.5 the bin is a still picture of the 3D bin (D48).
    public class CategoryCardView : MonoBehaviour
    {
        [SerializeField] WasteCategory category;
        [SerializeField] Image binImage;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text reasonLabel;

        public WasteCategory Category => category;

        /// picture: the 3D bin's still, shown untinted; without one the placeholder bin is tinted in the bin colour.
        public void Setup(string displayName, string reason, Color color, Sprite picture = null)
        {
            nameLabel.text = displayName;
            reasonLabel.text = reason;
            if (picture != null)
            {
                binImage.sprite = picture;
                binImage.preserveAspect = true;
                binImage.color = Color.white;
            }
            else binImage.color = color;
        }
    }
}
