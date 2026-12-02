using System;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.HowToPlay
{
    /// Storyboard Scene 2.
    public class HowToPlayView : MonoBehaviour
    {
        [SerializeField] Button backButton;
        [Tooltip("D81: plays the tutorial again (the practice room).")]
        [SerializeField] Button tutorialButton;

        public event Action BackClicked;
        public event Action TutorialClicked;

        void Awake()
        {
            backButton.onClick.AddListener(() => BackClicked?.Invoke());
            if (tutorialButton != null) tutorialButton.onClick.AddListener(() => TutorialClicked?.Invoke());
        }
    }
}
