using TMPro;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The guide banner. Stays up while the child retries, so they can read at their own pace.
    public class HintView : MonoBehaviour
    {
        [SerializeField] TMP_Text messageLabel;

        public void Show(string message)
        {
            messageLabel.text = message;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
