using System;
using UnityEngine;

namespace Recreo.Data
{
    /// The five mouse cursors of the kraft cursor set (D85, 2 Dec 2026).
    public enum CursorKind
    {
        /// The ink arrow: everywhere nothing else applies.
        Default,
        /// The green arrow: over a button (any interactable Selectable), a town spot, or a missed item that can be rescued.
        Hover,
        /// The smaller, lighter green arrow: while the mouse button is held (not while an item is carried).
        Press,
        /// The open hand: over an item that can be picked up.
        Grab,
        /// The closed hand: while an item is held or carried.
        Drag,
    }

    /// The kraft cursor set (D85): one picture and hotspot per CursorKind, drawn in Figma (frame "Main menu extras · V",
    /// components Cursor/Default … Cursor/Drag, exported 48 px from Export/Cursor_*). CursorService (in the Systems
    /// prefab) shows them on Windows and in the Editor; Android has no mouse pointer. Built by Recreo → Tools → UI kit →
    /// Cursor set (Systems prefab), which also imports the pictures as Texture Type Cursor.
    [CreateAssetMenu(menuName = "Recreo/Config/Cursors", fileName = "CursorConfig")]
    public class CursorConfig : ScriptableObject
    {
        [Serializable]
        public struct CursorLook
        {
            [Tooltip("The picture (Art/UI/Cursors/Cursor_*.png, imported as Texture Type Cursor, 48 px). Empty: the system arrow.")]
            [SerializeField] Texture2D texture;
            [Tooltip("The pixel that points, from the picture's top-left corner (the arrow's tip, the hand's palm).")]
            [SerializeField] Vector2 hotspot;

            public CursorLook(Texture2D texture, Vector2 hotspot)
            {
                this.texture = texture;
                this.hotspot = hotspot;
            }

            public Texture2D Texture => texture;
            public Vector2 Hotspot => hotspot;
        }

        [Tooltip("Show the kraft cursors in the Editor's Play Mode too. The Windows build always shows them; untick to keep the system arrow while working in the Editor.")]
        [SerializeField] bool useInEditor = true;

        [Header("Cursors (hotspots in pixels from the top-left)")]
        [SerializeField] CursorLook defaultCursor = new(null, new Vector2(4, 3));
        [SerializeField] CursorLook hover = new(null, new Vector2(4, 3));
        [SerializeField] CursorLook press = new(null, new Vector2(4, 3));
        [SerializeField] CursorLook grab = new(null, new Vector2(24, 22));
        [SerializeField] CursorLook drag = new(null, new Vector2(24, 24));

        public bool UseInEditor => useInEditor;

        public CursorLook Get(CursorKind kind) => kind switch
        {
            CursorKind.Hover => hover,
            CursorKind.Press => press,
            CursorKind.Grab => grab,
            CursorKind.Drag => drag,
            _ => defaultCursor,
        };

#if UNITY_EDITOR
        /// For the Editor tool that builds the set.
        public void Set(CursorKind kind, Texture2D texture, Vector2 hotspot)
        {
            var look = new CursorLook(texture, hotspot);
            switch (kind)
            {
                case CursorKind.Hover: hover = look; break;
                case CursorKind.Press: press = look; break;
                case CursorKind.Grab: grab = look; break;
                case CursorKind.Drag: drag = look; break;
                default: defaultCursor = look; break;
            }
        }
#endif
    }
}
