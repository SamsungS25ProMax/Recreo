using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The part of the screen where items appear (D27). Creates item views inside it and tells the presenter
    /// where items may go: the layer's own rectangle (above the bins, below the HUD), minus the areas listed
    /// in keepClear (the hint banner). Both are shrunk by half an item so a whole card always fits. The item size comes
    /// from PlayFieldConfig, through the presenter.
    public class ItemLayerView : MonoBehaviour
    {
        [SerializeField] RectTransform area;
        [SerializeField] DraggableItemView itemPrefab;
        [Tooltip("Areas items must not appear on, such as the hint banner.")]
        [SerializeField] RectTransform[] keepClear;
        [Tooltip("The scene's 3D model stage (D48). Empty = items show their flat pictures.")]
        [SerializeField] ModelStage stage;

        readonly Vector3[] corners = new Vector3[4];

        public DraggableItemView Create()
        {
            var view = Instantiate(itemPrefab, area);
            view.UseStage(stage);
            return view;
        }

        /// Where the centre of an item this big may be, in the layer's own coordinates.
        public Rect SpawnArea(float itemSize)
        {
            var r = area.rect;
            var half = itemSize * 0.5f;
            return Rect.MinMaxRect(r.xMin + half, r.yMin + half, r.xMax - half, r.yMax - half);
        }

        /// The keep-clear areas in the layer's coordinates, grown by half an item this big.
        public IReadOnlyList<Rect> Blocked(float itemSize)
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
