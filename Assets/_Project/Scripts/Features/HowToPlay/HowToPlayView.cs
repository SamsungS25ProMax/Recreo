using System;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.HowToPlay
{
    /// Storyboard Scene 2.
    public class HowToPlayView : MonoBehaviour
    {
        [SerializeField] Button backButton;

        public event Action BackClicked;

        void Awake() => backButton.onClick.AddListener(() => BackClicked?.Invoke());
    }
}
