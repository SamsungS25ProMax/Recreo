using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Achievements
{
    /// One line on the Achievements screen.
    [RequireComponent(typeof(CanvasGroup))]
    public class AchievementRowView : MonoBehaviour
    {
        [SerializeField] Image icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] Sprite unlockedIcon;
        [SerializeField] Sprite lockedIcon;
        [SerializeField] Color unlockedColor = new(0.26f, 0.63f, 0.28f);
        [SerializeField] Color lockedColor = new(0.55f, 0.58f, 0.62f);
        [SerializeField, Range(0f, 1f)] float lockedAlpha = 0.6f;

        public void Show(string achievementName, string description, bool unlocked)
        {
            nameLabel.text = achievementName;
            descriptionLabel.text = description;
            icon.sprite = unlocked ? unlockedIcon : lockedIcon;
            icon.color = unlocked ? unlockedColor : lockedColor;
            GetComponent<CanvasGroup>().alpha = unlocked ? 1f : lockedAlpha;
        }
    }
}
