using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Leaderboard
{
    /// The Leaderboard screen (D41): up to 10 rows, the empty-state message, Change nickname and Back. The top three
    /// ranks get gold, silver and bronze circles.
    public class LeaderboardView : MonoBehaviour
    {
        [SerializeField] RectTransform rowContainer;
        [SerializeField] LeaderboardRowView rowPrefab;
        [SerializeField] TMP_Text emptyLabel;
        [SerializeField] Button backButton;

        [Header("Rank circles")]
        [SerializeField] Color goldColor = new(1f, 0.78f, 0.24f);
        [SerializeField] Color silverColor = new(0.79f, 0.82f, 0.85f);
        [SerializeField] Color bronzeColor = new(0.85f, 0.64f, 0.42f);
        [SerializeField] Color otherColor = new(0.89f, 0.91f, 0.93f);

        public event Action BackClicked;

        void Awake()
        {
            backButton.onClick.AddListener(() => BackClicked?.Invoke());
        }

        public void ClearRows()
        {
            for (var i = rowContainer.childCount - 1; i >= 0; i--)
            {
                // switched off at once (D70: the screen is rebuilt on each visit), so the layout ignores it before it goes
                var row = rowContainer.GetChild(i).gameObject;
                row.SetActive(false);
                Destroy(row);
            }
        }

        public LeaderboardRowView AddRow(int rank, string nickname, string score, string date, bool highlight)
        {
            var row = Instantiate(rowPrefab, rowContainer);
            var variant = row.GetComponent<CardboardFaceVariant>();
            if (variant != null) variant.ApplyIndex(rank - 1);
            var color = rank == 1 ? goldColor : rank == 2 ? silverColor : rank == 3 ? bronzeColor : otherColor;
            row.Show(rank.ToString(), color, nickname, score, date, highlight);
            return row;
        }

        public void ShowEmpty(bool empty) => emptyLabel.gameObject.SetActive(empty);

    }
}
