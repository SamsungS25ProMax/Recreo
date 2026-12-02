using System.Collections;
using Recreo.Common;
using Recreo.Gameplay;
using UnityEngine;

namespace Recreo.Tutorial
{
    /// The tutorial's practice room (D81), on its DioramaRig (Dioramas/Diorama_Practice in Gameplay): the room is a
    /// Blender scene drawn into a picture a few times a second, like the levels' backgrounds. This view owns its door:
    /// it swings the door open at the end of the tutorial (drawing the room every frame while it moves, so the swing is
    /// smooth) and works out where the doorway is on screen, so the tutorial can lay its invisible door button over it.
    /// Added and wired by Recreo → Tools → Tutorial → Build tutorial (Gameplay).
    public class PracticeRoomView : MonoBehaviour
    {
        [SerializeField] DioramaRig rig;
        [Tooltip("The door leaf (Hinge_Door from the FBX); its origin is on the hinge.")]
        [SerializeField] Transform door;
        [Tooltip("The doorway's frame (Doorway from the FBX): its renderer's bounds are what the door button covers.")]
        [SerializeField] Renderer doorway;
        [Tooltip("Which way the door swings round the hinge: 1 or -1 (into the room).")]
        [SerializeField] float swingSign = 1f;

        Quaternion closed;
        bool closedKnown;
        Coroutine swing;

        public DioramaRig Rig => rig;

        /// The door shut (a new or restarted tutorial).
        public void CloseDoor()
        {
            if (door == null) return;
            Remember();
            if (swing != null) StopCoroutine(swing);
            swing = null;
            door.rotation = closed;
            if (rig != null) rig.RenderNow();
        }

        /// Swings the door open over seconds (real time), drawing the room every frame while it moves.
        public void OpenDoor(float seconds, float degrees)
        {
            if (door == null || !isActiveAndEnabled) return;
            Remember();
            if (swing != null) StopCoroutine(swing);
            swing = StartCoroutine(Swing(seconds, degrees));
        }

        IEnumerator Swing(float seconds, float degrees)
        {
            yield return UiTween.Run(seconds, true, x => 1f - Mathf.Pow(1f - x, 3f), k =>
            {
                door.rotation = Quaternion.AngleAxis(swingSign * degrees * k, Vector3.up) * closed;
                if (rig != null) rig.RenderNow();
            });
            swing = null;
        }

        void Remember()
        {
            if (closedKnown) return;
            closed = door.rotation;
            closedKnown = true;
        }

        /// The doorway's rectangle in space's own coordinates (the tutorial's full-screen view), seen through the room's
        /// camera and its picture on screen. False when the room isn't shown (dioramas switched off) or can't be seen.
        public bool TryDoorwayRect(RectTransform space, out Rect rect)
        {
            rect = default;
            if (rig == null || doorway == null || rig.Camera == null || rig.View == null) return false;
            if (!rig.isActiveAndEnabled || !rig.View.isActiveAndEnabled) return false;

            var view = rig.View.rectTransform;
            var viewRect = view.rect;
            var b = doorway.bounds;
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (var i = 0; i < 8; i++)
            {
                var corner = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y,
                    (i & 4) == 0 ? b.min.z : b.max.z);
                var vp = rig.Camera.WorldToViewportPoint(corner);
                if (vp.z <= 0f) return false;
                // The picture fills the RawImage (its uvRect is the whole texture), so a viewport point maps straight
                // onto the RawImage's rectangle; from there into space's coordinates.
                var local = new Vector2(viewRect.xMin + vp.x * viewRect.width, viewRect.yMin + vp.y * viewRect.height);
                Vector2 inSpace = space.InverseTransformPoint(view.TransformPoint(local));
                min = Vector2.Min(min, inSpace);
                max = Vector2.Max(max, inSpace);
            }
            rect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            return rect.width > 1f && rect.height > 1f;
        }

#if UNITY_EDITOR
        /// Editor only (Recreo → Tools → Tutorial): wires the view.
        public void EditorWire(DioramaRig newRig, Transform newDoor, Renderer newDoorway, float sign)
        {
            rig = newRig;
            door = newDoor;
            doorway = newDoorway;
            swingSign = sign;
        }
#endif
    }
}
