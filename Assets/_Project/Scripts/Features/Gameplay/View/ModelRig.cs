using UnityEngine;

namespace Recreo.Gameplay
{
    /// A permanent 3D model set-up made in the scene (D60): a model, the pivot it sits on, and an orthographic camera
    /// that draws it into a saved RenderTexture asset. Because all of it is saved, the picture shows in Edit Mode too.
    /// The main menu's four bins use one each (Recreo → Tools → Rebuild main menu bin rigs makes them), and since
    /// 8 Nov 2026 so do the four bins of Gameplay and Challenge (Recreo → Tools → Rebuild play field bin rigs). In Play
    /// the scene's ModelStage adopts it (ModelStage.AdoptRig), which gives it the toon style; nothing is created at run
    /// time. The play field's items still rent slots from the stage, because they are spawned at random.
    [ExecuteAlways]
    public class ModelRig : MonoBehaviour
    {
        // A render texture's picture isn't saved with it, so after the Editor starts it would be empty until the Game
        // view next draws. In Edit Mode the rig draws itself once, a moment after the scene opens, and only if the render
        // pipeline is already running: drawing during a script reload, before URP is ready, breaks URP for the whole
        // session (a black Game view and "Blitter is already initialized" errors, seen on 4 Nov 2026). Not used in Play.
        void OnEnable()
        {
#if UNITY_EDITOR
            if (Application.isPlaying) return;
            UnityEditor.EditorApplication.delayCall += RenderOnce;
            UnityEditor.EditorApplication.update += RedrawIfReleased;
#endif
        }

#if UNITY_EDITOR
        void OnDisable() => UnityEditor.EditorApplication.update -= RedrawIfReleased;

        // Saving assets releases the saved render texture (its picture is lost); draw it again in Edit Mode (8 Nov 2026).
        void RedrawIfReleased()
        {
            if (this == null || Application.isPlaying || texture == null || texture.IsCreated()) return;
            RenderOnce();
        }
#endif

#if UNITY_EDITOR
        void RenderOnce()
        {
            if (this == null || Application.isPlaying || rigCamera == null || texture == null || !rigCamera.isActiveAndEnabled) return;
            if (UnityEngine.Rendering.RenderPipelineManager.currentPipeline == null) return; // the Game view draws it later
            rigCamera.Render();
        }
#endif

        [Tooltip("The camera that draws the model (orthographic, the Models3D layer, the 3D renderer).")]
        [SerializeField] Camera rigCamera;
        [Tooltip("The model sits on this (turned so its front faces the camera).")]
        [SerializeField] Transform pivot;
        [Tooltip("The model (an instance of its FBX, so a new export updates it).")]
        [SerializeField] GameObject model;
        [Tooltip("The saved RenderTexture asset the camera draws into (Art/RenderTextures/).")]
        [SerializeField] RenderTexture texture;

        public Camera Camera => rigCamera;
        public Transform Pivot => pivot;
        public GameObject Model => model;
        public RenderTexture Texture => texture;
    }
}
