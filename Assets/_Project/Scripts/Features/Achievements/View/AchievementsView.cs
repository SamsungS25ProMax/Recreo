using System;
using Recreo.Common;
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

        int spawnedRows;

        public event Action BackClicked;

        void Awake() => backButton.onClick.AddListener(() => BackClicked?.Invoke());

        public void ShowCount(string text) => countLabel.text = text;

        public void ShowRank(string text) => rankLabel.text = text;

        public AchievementRowView AddRow()
        {
            var row = Instantiate(rowPrefab, rowContainer);
            var variant = row.GetComponent<CardboardFaceVariant>();
            if (variant != null) variant.ApplyIndex(spawnedRows);
            spawnedRows++;
            return row;
        }

        /// Removes the rows of an earlier visit (D70: the screen is a panel of the menu scene, built each time it is
        /// shown). They are switched off at once, so the layout and the list's entrance ignore them before they go.
        public void ClearRows()
        {
            spawnedRows = 0;
            for (var i = rowContainer.childCount - 1; i >= 0; i--)
            {
                var row = rowContainer.GetChild(i).gameObject;
                row.SetActive(false);
                Destroy(row);
            }
        }
    }
}
