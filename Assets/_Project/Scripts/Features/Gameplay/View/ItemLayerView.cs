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
        /// The tutorial (D81) keeps its speech bubble clear of items too, for this run only (the levels don't reserve it).
        public void KeepClearToo(RectTransform extra)
        {
            if (extra != null && !extraKeepClear.Contains(extra)) extraKeepClear.Add(extra);
        }

        readonly List<RectTransform> extraKeepClear = new();

        public IReadOnlyList<Rect> Blocked(float itemSize)
        {
            var list = new List<Rect>();
            var half = itemSize * 0.5f;
            foreach (var t in extraKeepClear) Add(t);
            if (keepClear == null) return list;
            foreach (var t in keepClear) Add(t);
            return list;

            void Add(RectTransform t)
            {
                if (t == null) return;
                t.GetWorldCorners(corners);
                Vector2 min = area.InverseTransformPoint(corners[0]);
                Vector2 max = area.InverseTransformPoint(corners[2]);
                list.Add(Rect.MinMaxRect(min.x - half, min.y - half, max.x + half, max.y + half));
            }
        }
    }
}
