using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Recreo.Cursors
{
    /// The mouse cursor (D85). Registered in Services by CursorService.
    public interface ICursorService
    {
        /// True where the kraft cursors are shown (the Windows build, and the Editor unless CursorConfig → Use In
        /// Editor is off). Callers can skip their hover checks when it is false (Android).
        bool Active { get; }

        /// What the pointer is over in a 3D scene (the walkable town's spots), or null for nothing special. The
        /// interface under the pointer always wins over this. Set it back to null when the scene's screen closes.
        void SetWorldHover(CursorKind? kind);
    }

    /// Put on an interface object (with a raycast target) that wants its own cursor. DraggableItemView is one.
    public interface ICursorHint
    {
        /// The cursor while the pointer is over this object, or null for the usual choice (Hover over a button,
        /// otherwise Default).
        CursorKind? HoverCursor { get; }

        /// The cursor while the mouse button pressed on this object is held, or null for Press.
        CursorKind? HeldCursor { get; }
    }

    /// The kraft cursor set (D85, 2 Dec 2026), on the Systems prefab next to AudioService, so it lives for the whole
    /// game. Once a frame (LateUpdate, after the EventSystem has handled the pointer) it picks a cursor:
    ///  1. the mouse button is held: the pressed object's HeldCursor (Drag for an item), otherwise Press;
    ///  2. the pointer is over the interface: the top object's ICursorHint, Hover over an interactable button (any
    ///     Selectable), otherwise Default;
    ///  3. otherwise the world hover a 3D screen reported (Hover over a town spot), otherwise Default.
    /// Cursor.SetCursor runs only when the choice changes. Windows and the Editor only: Android has no mouse pointer,
    /// so the service stays registered but does nothing there. The pictures and hotspots are in CursorConfig.
    [DefaultExecutionOrder(-1000)] // registered before any other Awake/Start needs it
    public class CursorService : MonoBehaviour, ICursorService
    {
        [Tooltip("The five cursors (Data/Config/CursorConfig).")]
        [SerializeField] CursorConfig config;

        readonly List<RaycastResult> hits = new();
        bool active;
        bool shownAny;
        CursorKind shown;
        CursorKind? worldHover;
        ICursorHint pressedOn;
        bool heldBefore;

        public bool Active => active;

        void Awake()
        {
            Services.Register<ICursorService>(this);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
            active = config != null && (!Application.isEditor || config.UseInEditor);
#endif
            if (config == null) Debug.LogWarning("CursorService: no CursorConfig, so the system arrow stays.", this);
            if (active) Show(CursorKind.Default);
        }

        void OnDisable()
        {
            // back to the system arrow (leaving Play Mode in the Editor, quitting)
            if (!shownAny) return;
            UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            shownAny = false;
        }

        public void SetWorldHover(CursorKind? kind) => worldHover = kind;

        void LateUpdate()
        {
            if (active) Show(Choose());
        }

        CursorKind Choose()
        {
            var mouse = Mouse.current;
            if (mouse == null) return CursorKind.Default;
            if (mouse.leftButton.isPressed)
            {
                // the object under the pointer when the button went down (an item still catches the pointer then:
                // it only stops once its drag begins). Read on the first frame the service sees the button held, not
                // from wasPressedThisFrame, which a frame can miss (seen with queued input in the Editor).
                if (!heldBefore) pressedOn = HintOn(TopHit(mouse.position.ReadValue()));
                heldBefore = true;
                var held = Alive(pressedOn)?.HeldCursor;
                return held ?? CursorKind.Press;
            }
            heldBefore = false;
            pressedOn = null;
            var top = TopHit(mouse.position.ReadValue());
            if (top != null) return HoverOn(top);
            return worldHover ?? CursorKind.Default;
        }

        // The top interface object under the point, or null when the pointer is over no interface.
        GameObject TopHit(Vector2 screen)
        {
            var events = EventSystem.current;
            if (events == null) return null;
            hits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = screen }, hits);
            return hits.Count > 0 ? hits[0].gameObject : null;
        }

        static ICursorHint HintOn(GameObject top) => top != null ? top.GetComponentInParent<ICursorHint>() : null;

        static CursorKind HoverOn(GameObject top)
        {
            var hint = HintOn(top);
            if (hint?.HoverCursor is CursorKind own) return own;
            var selectable = top.GetComponentInParent<Selectable>();
            return selectable != null && selectable.IsInteractable() ? CursorKind.Hover : CursorKind.Default;
        }

        // A hint whose object has been destroyed counts as none (Unity's destroyed objects only compare equal to null
        // as UnityEngine.Object).
        static ICursorHint Alive(ICursorHint hint) => hint is Object unityObject && unityObject == null ? null : hint;

        void Show(CursorKind kind)
        {
            if (shownAny && shown == kind) return;
            shown = kind;
            shownAny = true;
            var look = config.Get(kind);
            // an empty slot shows the system arrow
            UnityEngine.Cursor.SetCursor(look.Texture, look.Texture != null ? look.Hotspot : Vector2.zero, CursorMode.Auto);
        }
    }
}
