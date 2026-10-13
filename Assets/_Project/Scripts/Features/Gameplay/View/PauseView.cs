using System;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    public class PauseView : MonoBehaviour
    {
        [SerializeField] Button resumeButton;
        [SerializeField] Button menuButton;

        public event Action ResumeClicked;
        public event Action MenuClicked;

        void Awake()
        {
            resumeButton.onClick.AddListener(() => ResumeClicked?.Invoke());
            menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}
