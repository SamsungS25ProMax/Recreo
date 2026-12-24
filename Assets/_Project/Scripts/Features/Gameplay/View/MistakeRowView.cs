using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// One mistake in the results' collection report (D128): the item's picture and name, an arrow and its right bin.
    /// The rows are copies of UI_MistakeRow made while playing, one for each mistake.
    public class MistakeRowView : MonoBehaviour
    {
        [SerializeField] Image itemPicture;
        [SerializeField] TMP_Text itemLabel;
        [SerializeField] TMP_Text binLabel;
        [SerializeField] Image binPicture;

        public void Show(ResultsMistake mistake)
        {
            itemPicture.sprite = mistake.ItemPicture;
            itemLabel.text = mistake.Item;
            binLabel.text = mistake.Bin;
            binLabel.color = mistake.BinColour;
            binPicture.sprite = mistake.BinPicture;
        }
    }
}
