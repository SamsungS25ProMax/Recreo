using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.RecyclingGuide
{
    /// One tile in the Recycling Guide grid. Since D72 (23 Nov 2026) a locked tile shows a blank circle (lockedIcon,
    /// Px_Circle) and "?" (the controller passes the text), never the item's name or picture; the bin is the open tab,
    /// so the bin strip is saved off in the prefab. Every picture rests on the same baseline just above the name, so a
    /// flat item (rice, a tray, an envelope) sits as low as a bottle instead of floating in the middle of the box.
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
        [Tooltip("D109: dark ink-brown tint for locked item silhouettes (replaces the blank circle when the item has a sprite).")]
        [SerializeField] Color lockedSilhouetteColor = new(0.23f, 0.17f, 0.11f, 0.82f);
        [Tooltip("Where the visible bottom of an item's picture rests, in units above the bottom of the picture's box. " +
                 "The item pictures are centred in square images, so without this a flat item floats higher than a tall one.")]
        [SerializeField, Min(0f)] float pictureBaseline = 4f;

        Sprite placeholderIcon;
        Vector2 iconHome;

        public event Action Clicked;

        void Awake()
        {
            placeholderIcon = icon.sprite;
            iconHome = icon.rectTransform.anchoredPosition;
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
            else if (sprite != null)
            {
                icon.sprite = sprite;
                icon.color = lockedSilhouetteColor;
            }
            else
            {
                icon.sprite = lockedIcon;
                icon.color = lockedIconColor;
            }
            icon.preserveAspect = true;
            // Item pictures (unlocked or locked silhouette) stand on the baseline; fallback circles stay centred.
            icon.rectTransform.anchoredPosition = iconHome - new Vector2(0f, sprite != null ? Drop(sprite) : 0f);
        }

        public void SetSelected(bool selected) => selectedFrame.SetActive(selected);

        /// How far to lower the picture so its visible bottom rests on the baseline. The sprite's tight mesh (its
        /// outline, Sprite.vertices) gives where the opaque part ends without reading the texture's pixels.
        float Drop(Sprite sprite)
        {
            var vertices = sprite.vertices;
            if (vertices == null || vertices.Length == 0) return 0f;
            var lowest = float.MaxValue;
            foreach (var v in vertices) lowest = Mathf.Min(lowest, v.y);
            var bounds = sprite.bounds;
            if (bounds.size.y <= 0f) return 0f;
            var visibleBottom = Mathf.Clamp01((lowest - bounds.min.y) / bounds.size.y); // 0 = the sprite's bottom edge

            // The picture as drawn with "preserve aspect": fitted into the box, centred.
            var box = icon.rectTransform.rect.size;
            var aspect = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
            var drawnHeight = aspect > box.x / Mathf.Max(1f, box.y) ? box.x / aspect : box.y;
            var drawnBottom = (box.y - drawnHeight) * 0.5f;
            return Mathf.Max(0f, drawnBottom + visibleBottom * drawnHeight - pictureBaseline);
        }
    }
}
