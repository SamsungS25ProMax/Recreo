using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The part of the screen where items appear (D27). Creates item views inside it and tells the presenter
    /// where items may go: the layer's own rectangle (above the bins, below the HUD), minus the areas listed
    /// in keepClear (the hint banner). Both are shrunk by half an item so a whole card always fits.
    public class ItemLayerView : MonoBehaviour
    {
        [SerializeField] RectTransform area;
        [SerializeField] DraggableItemView itemPrefab;
        [Tooltip("Areas items must not appear on, such as the hint banner.")]
        [SerializeField] RectTransform[] keepClear;
        [Tooltip("Width and height of one item card.")]
        [SerializeField] float itemSize = 190f;

        readonly Vector3[] corners = new Vector3[4];

        public float ItemSize => itemSize;

        public DraggableItemView Create() => Instantiate(itemPrefab, area);

        /// Where an item's centre may be, in the layer's own coordinates.
        public Rect SpawnArea
        {
            get
            {
                var r = area.rect;
                var half = itemSize * 0.5f;
                return Rect.MinMaxRect(r.xMin + half, r.yMin + half, r.xMax - half, r.yMax - half);
            }
        }

        /// The keep-clear areas in the layer's coordinates, grown by half an item.
        public IReadOnlyList<Rect> Blocked
        {
            get
            {
                var list = new List<Rect>();
                if (keepClear == null) return list;

                var half = itemSize * 0.5f;
                foreach (var t in keepClear)
                {
                    if (t == null) continue;
                    t.GetWorldCorners(corners);
                    Vector2 min = area.InverseTransformPoint(corners[0]);
                    Vector2 max = area.InverseTransformPoint(corners[2]);
                    list.Add(Rect.MinMaxRect(min.x - half, min.y - half, max.x + half, max.y + half));
                }
                return list;
            }
        }
    }
}
