using System;
using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The game's ending card (D124), after Level 3's results: all three levels are done, now try Challenge. Its texts
    /// are LocalizedText on the panel (GameplayCanvas/JourneyEndPanel, saved switched off).
    public class JourneyEndView : MonoBehaviour
    {
        [SerializeField] Button challengeButton;
        [SerializeField] Button townButton;

        public event Action ChallengeClicked;
        public event Action TownClicked;

        void Awake()
        {
            challengeButton.onClick.AddListener(() => ChallengeClicked?.Invoke());
            townButton.onClick.AddListener(() => TownClicked?.Invoke());
        }

        public void Show() => PopupPanel.SetOpen(gameObject, true);
    }
}
