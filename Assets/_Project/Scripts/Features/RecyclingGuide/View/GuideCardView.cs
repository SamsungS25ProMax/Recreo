using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.RecyclingGuide
{
    /// One tile in the Recycling Guide grid. A locked tile shows the item's name and a lock, never its bin.
    [RequireComponent(typeof(Button))]
    public class GuideCardView : MonoBehaviour
    {
        [SerializeField] Image background;
        [SerializeField] Image binStrip;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] GameObject selectedFrame;
        [SerializeField] Sprite lockedIcon;
        [SerializeField] Color unlockedBackground = Color.white;
        [SerializeField] Color lockedBackground = new(0.86f, 0.88f, 0.9f);
        [SerializeField] Color lockedStrip = new(0.7f, 0.72f, 0.75f);
        [SerializeField] Color unlockedIconColor = new(0.7f, 0.74f, 0.78f);
        [SerializeField] Color lockedIconColor = new(0.45f, 0.48f, 0.52f);

        Sprite placeholderIcon;

        public event Action Clicked;

        void Awake()
        {
            placeholderIcon = icon.sprite;
            GetComponent<Button>().onClick.AddListener(() => Clicked?.Invoke());
            SetSelected(false);
        }

        public void Show(string itemName, Sprite sprite, bool unlocked, Color binColor)
        {
            nameLabel.text = itemName;
            background.color = unlocked ? unlockedBackground : lockedBackground;
            binStrip.color = unlocked ? binColor : lockedStrip;
            if (unlocked)
            {
                icon.sprite = sprite != null ? sprite : placeholderIcon;
                icon.color = sprite != null ? Color.white : unlockedIconColor;
            }
            else
            {
                icon.sprite = lockedIcon;
                icon.color = lockedIconColor;
            }
        }

        public void SetSelected(bool selected) => selectedFrame.SetActive(selected);
    }
}
