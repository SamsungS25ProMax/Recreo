using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Achievements
{
    /// The Achievements screen: a count, the rank title from the Journey's best stars (D38), and one row per
    /// achievement.
    public class AchievementsView : MonoBehaviour
    {
        [SerializeField] TMP_Text countLabel;
        [SerializeField] TMP_Text rankLabel;
        [SerializeField] RectTransform rowContainer;
        [SerializeField] AchievementRowView rowPrefab;
        [SerializeField] Button backButton;

        public event Action BackClicked;

        void Awake() => backButton.onClick.AddListener(() => BackClicked?.Invoke());

        public void ShowCount(string text) => countLabel.text = text;

        public void ShowRank(string text) => rankLabel.text = text;

        public AchievementRowView AddRow() => Instantiate(rowPrefab, rowContainer);
    }
}
