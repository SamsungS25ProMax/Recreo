using Recreo.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.HowToPlay
{
    /// One example bin with its name and teaching sentence.
    public class CategoryCardView : MonoBehaviour
    {
        [SerializeField] WasteCategory category;
        [SerializeField] Image binImage;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text reasonLabel;

        public WasteCategory Category => category;

        public void Setup(string displayName, string reason, Color color)
        {
            nameLabel.text = displayName;
            reasonLabel.text = reason;
            binImage.color = color;
        }
    }
}
