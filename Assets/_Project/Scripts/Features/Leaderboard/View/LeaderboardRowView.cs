using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Leaderboard
{
    /// One row on the Leaderboard screen (UI_LeaderboardRow.prefab): the rank in a coloured circle, the nickname, the
    /// score and the date. The current player's row is highlighted.
    public class LeaderboardRowView : MonoBehaviour
    {
        [SerializeField] Image background;
        [SerializeField] Image rankBadge;
        [SerializeField] TMP_Text rankLabel;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text scoreLabel;
        [SerializeField] TMP_Text dateLabel;
        [SerializeField] Color normalColor = Color.white;
        [SerializeField] Color highlightColor = new(1f, 0.95f, 0.76f);

        public void Show(string rank, Color rankColor, string nickname, string score, string date, bool highlight)
        {
            rankLabel.text = rank;
            rankBadge.color = rankColor;
            nameLabel.text = nickname;
            scoreLabel.text = score;
            dateLabel.text = date;
            background.color = highlight ? highlightColor : normalColor;
        }
    }
}
