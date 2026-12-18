using UnityEngine;

namespace Recreo.Common
{
    /// Keeps a piece of interface over a point of the 3D scene (D91, 9 Dec 2026). Each frame, just before the canvases
    /// are drawn (after Cinemachine has moved the camera, so the interface never lags a frame behind), it reads where
    /// Target is in World Camera's picture and moves this RectTransform there, plus Offset. While the point is behind
    /// the camera or further than Margin outside the picture, the interface hides through its CanvasGroup (alpha 0, no
    /// taps), so it leaves the screen with its point, as a sign in the scene would. Where it would overlap one of Keep
    /// Clear Of (other interface on the same screen), it slides up or down just clear of it.
    ///
    /// Made for the walkable town's name chips (one per spot, over its ChipAnchor). F5's bin name strips (D92) did not
    /// need it: they are children of each bin's own picture, so they move with the bin. What it needs: the parent is a RectTransform that covers the whole screen (a full-stretch child of the
    /// canvas, unscaled and unrotated), and the camera draws the whole screen (its viewport rect 0–1, no render
    /// texture), as the menu town's camera does. It works with Screen Space Camera and Overlay canvases.
    [RequireComponent(typeof(RectTransform))]
    public class WorldPointFollower : MonoBehaviour
    {
        [Tooltip("The point in the 3D scene to stay over (for a town spot: its ChipAnchor, which can be moved in the Scene view).")]
        [SerializeField] Transform target;
        [Tooltip("The camera that draws the 3D scene (for the town: Dioramas/Diorama_Menu/Camera).")]
        [SerializeField] Camera worldCamera;
        [Tooltip("Moves the interface from the point's place on screen, in canvas units (the canvas's 1920 × 1080 reference).")]
        [SerializeField] Vector2 offset;
        [Tooltip("How far outside the picture the point may be, as a share of the screen, before the interface hides.")]
        [Range(0f, 0.5f)] [SerializeField] float margin = 0.02f;
        [Tooltip("Hidden through this while the point is off screen (alpha 0, not interactable, no taps).")]
        [SerializeField] CanvasGroup group;
        [Tooltip("Other interface this must not hide under (for the town's chips: the star plate, the hint, Back): when it would overlap one, it moves up or down just clear of it, away from its middle.")]
        [SerializeField] RectTransform[] keepClearOf = new RectTransform[0];

        RectTransform rect;
        bool shown = true;

        /// True while the point is on screen (the interface shows).
        public bool OnScreen => shown;
        public Transform Target => target;
        public Camera WorldCamera => worldCamera;

        void OnEnable()
        {
            Canvas.preWillRenderCanvases += Place;
            Place();
        }

        void OnDisable() => Canvas.preWillRenderCanvases -= Place;

        /// Moves the interface over its point now (also called by itself every frame while enabled).
        public void Place()
        {
            if (target == null || worldCamera == null) return;
            if (rect == null) rect = (RectTransform)transform;
            var parent = rect.parent as RectTransform;
            if (parent == null) return;
            var at = worldCamera.WorldToViewportPoint(target.position);   // 0..1 across the picture, z = distance ahead
            var visible = at.z > 0f && at.x >= -margin && at.x <= 1f + margin && at.y >= -margin && at.y <= 1f + margin;
            SetShown(visible);
            if (!visible) return;
            var area = parent.rect;   // in the parent's own space, round its pivot, like localPosition
            var p = new Vector2(area.xMin + at.x * area.width + offset.x, area.yMin + at.y * area.height + offset.y);
            p.y += ClearOfOthers(parent, p);
            rect.localPosition = new Vector3(p.x, p.y, 0f);
        }

        // How far to move up (+) or down (-) so this doesn't overlap any of Keep Clear Of (its small tilt is ignored).
        float ClearOfOthers(RectTransform parent, Vector2 at)
        {
            if (keepClearOf == null) return 0f;
            var own = rect.rect;
            var mine = new Rect(at.x + own.xMin, at.y + own.yMin, own.width, own.height);
            var shift = 0f;
            foreach (var other in keepClearOf)
            {
                if (other == null || !other.gameObject.activeInHierarchy) continue;
                other.GetWorldCorners(Corners);
                var lo = (Vector2)parent.InverseTransformPoint(Corners[0]);
                var hi = (Vector2)parent.InverseTransformPoint(Corners[2]);
                var box = Rect.MinMaxRect(lo.x, lo.y, hi.x, hi.y);
                if (!mine.Overlaps(box)) continue;
                var move = box.center.y > mine.center.y ? box.yMin - mine.yMax : box.yMax - mine.yMin;
                mine.y += move;
                shift += move;
            }
            return shift;
        }

        static readonly Vector3[] Corners = new Vector3[4];

        void SetShown(bool visible)
        {
            shown = visible;
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
