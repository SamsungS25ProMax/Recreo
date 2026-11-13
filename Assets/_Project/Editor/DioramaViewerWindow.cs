using System.IO;
using System.Linq;
using Recreo.Data;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Recreo.EditorTools
{
    /// Recreo → Diorama Viewer (13 Nov 2026): a window to look round a 3D diorama background with its real light. The
    /// developer asked for it because a diorama looks dark in the Scene view: the Scene view draws with the game's main
    /// renderer, the 2D one, which gives 3D models no sun. This window has its own small preview scene (Unity's
    /// PreviewRenderUtility: nothing is added to the open scene and nothing is saved), a copy of the diorama's FBX in
    /// it, a camera that uses the diorama renderer, and a sun set from DioramaConfig → Each diorama's look. It does not
    /// change the game, a scene or an asset. Not in it: bloom, the tilt-shift blur, the fog and the gentle motion,
    /// which the game adds on its own camera and picture. Editor only: it is not part of a build.
    /// Open and close it with the same menu command (a tick shows while it is open), or close its tab.
    public class DioramaViewerWindow : EditorWindow
    {
        const string MenuPath = "Recreo/Diorama Viewer";
        const string ModelsFolder = "Assets/_Project/Art/Models/Dioramas";
        const string ConfigPath = "Assets/_Project/Data/Config/DioramaConfig.asset";
        const string DioramaRendererPath = "Assets/Settings/RendererDiorama.asset";
        const string Prefix = "Diorama_";

        [SerializeField] int picked;
        [SerializeField] bool sunFromConfig = true;
        [SerializeField] Vector3 pivot;
        [SerializeField] float yaw, pitch = 20f, distance = 30f;

        PreviewRenderUtility preview;
        GameObject instance;
        string[] names = new string[0];
        string shown;
        string problem;
        Bounds bounds;
        // The game's own view of the shown diorama (from the FBX's DioramaCamera).
        Vector3 gamePivot;
        float gameYaw, gamePitch, gameDistance = 30f;
        float halfWidthTan = 18f / 27f; // Blender's 27 mm lens on a 36 mm wide sensor

        [MenuItem(MenuPath, false, 2000)]
        static void Toggle()
        {
            if (HasOpenInstances<DioramaViewerWindow>())
            {
                GetWindow<DioramaViewerWindow>().Close();
                return;
            }
            var window = GetWindow<DioramaViewerWindow>("Diorama Viewer");
            window.minSize = new Vector2(480f, 320f);
            window.Show();
        }

        [MenuItem(MenuPath, true)]
        static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, HasOpenInstances<DioramaViewerWindow>());
            return true;
        }

        void OnEnable()
        {
            names = AssetDatabase.FindAssets("t:Model", new[] { ModelsFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(Path.GetFileNameWithoutExtension)
                .Where(n => n.StartsWith(Prefix))
                .Select(n => n.Substring(Prefix.Length))
                .OrderBy(n => n)
                .ToArray();
            shown = null; // the preview scene does not survive a script reload: build it again
        }

        void OnDisable()
        {
            if (preview != null) preview.Cleanup(); // also destroys the copy of the diorama
            preview = null;
            instance = null;
        }

        void OnGUI()
        {
            if (names.Length == 0)
            {
                EditorGUILayout.HelpBox($"No diorama models found in {ModelsFolder}.", MessageType.Info);
                return;
            }
            picked = Mathf.Clamp(picked, 0, names.Length - 1);

            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                picked = EditorGUILayout.Popup(picked, names, EditorStyles.toolbarPopup, GUILayout.Width(150f));
                if (GUILayout.Button(new GUIContent("Game camera", "The view the game uses for this background."),
                        EditorStyles.toolbarButton)) UseGameView();
                if (GUILayout.Button(new GUIContent("Whole scene", "Step back until the whole model fits."),
                        EditorStyles.toolbarButton)) FrameAll();
                sunFromConfig = GUILayout.Toggle(sunFromConfig,
                    new GUIContent("Sun from settings", "On: the sun of DioramaConfig → Each diorama's look. Off: a plain light from the front, to look into dark corners."),
                    EditorStyles.toolbarButton);
                GUILayout.FlexibleSpace();
                GUILayout.Label("Drag: turn   Right or middle drag: move   Wheel: zoom", EditorStyles.miniLabel);
            }

            if (shown != names[picked]) Load(names[picked]);
            if (!string.IsNullOrEmpty(problem)) EditorGUILayout.HelpBox(problem, MessageType.Warning);
            if (preview == null || instance == null) return;

            var rect = GUILayoutUtility.GetRect(10f, 10f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
            HandleMouse(rect);
            if (Event.current.type == EventType.Repaint && rect.width > 8f && rect.height > 8f) Draw(rect);
        }

        // Builds the preview scene (once) and puts a copy of the chosen diorama in it.
        void Load(string name)
        {
            shown = name;
            problem = null;
            if (preview == null)
            {
                preview = new PreviewRenderUtility();
                var cam = preview.camera;
                // URP reads a camera's own renderer choice only for Game cameras; a Preview camera (what the
                // utility makes) is drawn with the default renderer, the 2D one, and the scene came out dark.
                cam.cameraType = CameraType.Game;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.nearClipPlane = 0.3f;
                cam.farClipPlane = 800f;
                var data = cam.GetComponent<UniversalAdditionalCameraData>();
                if (data == null) data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
                var index = RendererIndex();
                if (index >= 0) data.SetRenderer(index);
                else problem = "RendererDiorama was not found in the render pipeline asset: the picture may look dark (run Recreo → Tools → Rebuild diorama rigs once).";
                data.renderPostProcessing = false;
                data.renderShadows = true;
            }
            if (instance != null) DestroyImmediate(instance);

            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsFolder}/{Prefix}{name}.fbx");
            if (fbx == null)
            {
                problem = $"{Prefix}{name}.fbx not found.";
                return;
            }
            instance = Instantiate(fbx);
            instance.name = Prefix + name;
            preview.AddSingleGO(instance);

            // A picture panel without a picture would draw white: hidden here (the game hides it the same way).
            foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
                if (renderer.name.StartsWith("Photo_")) renderer.enabled = false;

            var first = true;
            foreach (var renderer in instance.GetComponentsInChildren<Renderer>())
            {
                if (renderer.name.Contains("Sky")) continue; // the sky dome is far bigger than the scene
                if (first) { bounds = renderer.bounds; first = false; }
                else bounds.Encapsulate(renderer.bounds);
            }
            if (first) bounds = new Bounds(Vector3.zero, Vector3.one * 20f);

            // The game's view: the camera Blender exported with the scene.
            var fbxCamera = instance.GetComponentsInChildren<Camera>(true).FirstOrDefault();
            if (fbxCamera != null)
            {
                fbxCamera.enabled = false; // only this window's own camera draws
                var t = fbxCamera.transform;
                gameDistance = Mathf.Clamp(Vector3.Dot(bounds.center - t.position, t.forward), 5f, 400f);
                gamePivot = t.position + t.forward * gameDistance;
                var angles = t.rotation.eulerAngles;
                gamePitch = Mathf.DeltaAngle(0f, angles.x);
                gameYaw = angles.y;
                if (fbxCamera.usePhysicalProperties && fbxCamera.focalLength > 0.01f)
                    halfWidthTan = fbxCamera.sensorSize.x * 0.5f / fbxCamera.focalLength;
            }
            else
            {
                gamePivot = bounds.center;
                gameYaw = 0f;
                gamePitch = 20f;
                gameDistance = bounds.extents.magnitude * 1.4f;
            }
            UseGameView(); // every diorama starts from the game's own view
        }

        void UseGameView()
        {
            pivot = gamePivot;
            yaw = gameYaw;
            pitch = gamePitch;
            distance = gameDistance;
            Repaint();
        }

        void FrameAll()
        {
            pivot = bounds.center;
            distance = Mathf.Clamp(bounds.extents.magnitude * 1.3f, 5f, 400f);
            pitch = 28f;
            Repaint();
        }

        void HandleMouse(Rect rect)
        {
            var e = Event.current;
            var id = GUIUtility.GetControlID(FocusType.Passive);
            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (!rect.Contains(e.mousePosition)) break;
                    GUIUtility.hotControl = id;
                    e.Use();
                    break;
                case EventType.MouseUp:
                    if (GUIUtility.hotControl != id) break;
                    GUIUtility.hotControl = 0;
                    e.Use();
                    break;
                case EventType.MouseDrag:
                    if (GUIUtility.hotControl != id) break;
                    if (e.button == 0 && !e.alt)
                    {
                        yaw += e.delta.x * 0.3f;
                        pitch = Mathf.Clamp(pitch + e.delta.y * 0.3f, -10f, 89f);
                    }
                    else
                    {
                        var rotation = Quaternion.Euler(pitch, yaw, 0f);
                        var step = distance * 0.0016f;
                        pivot += rotation * Vector3.left * (e.delta.x * step) + rotation * Vector3.up * (e.delta.y * step);
                    }
                    e.Use();
                    Repaint();
                    break;
                case EventType.ScrollWheel:
                    if (!rect.Contains(e.mousePosition)) break;
                    distance = Mathf.Clamp(distance * (1f + e.delta.y * 0.04f), 1f, 600f);
                    e.Use();
                    Repaint();
                    break;
            }
        }

        void Draw(Rect rect)
        {
            var config = AssetDatabase.LoadAssetAtPath<DioramaConfig>(ConfigPath);
            var look = config != null ? config.LookFor(shown) : null;

            var cam = preview.camera;
            var rotation = Quaternion.Euler(pitch, yaw, 0f);
            cam.transform.rotation = rotation;
            cam.transform.position = pivot - rotation * Vector3.forward * distance;
            // The game's picture is 16:9; the same width of view here, whatever the window's shape.
            cam.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(halfWidthTan / Mathf.Max(0.2f, rect.width / rect.height)) * Mathf.Rad2Deg, 5f, 120f);
            cam.backgroundColor = look != null ? look.FogColor : new Color(0.62f, 0.78f, 0.92f);

            var sun = preview.lights[0];
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Hard; // as the game's diorama Sun
            if (sunFromConfig && look != null)
            {
                sun.intensity = look.SunIntensity;
                sun.color = look.SunColor;
                sun.transform.rotation = look.SunRotation;
            }
            else
            {
                sun.intensity = 1.2f;
                sun.color = Color.white;
                sun.transform.rotation = rotation * Quaternion.Euler(25f, -20f, 0f); // from behind the viewer, a little above
            }
            if (preview.lights.Length > 1) preview.lights[1].intensity = 0f;
            preview.ambientColor = new Color(0.55f, 0.6f, 0.68f);

            preview.BeginPreview(rect, GUIStyle.none);
            preview.Render(true, false);
            var picture = preview.EndPreview();
            GUI.DrawTexture(rect, picture, ScaleMode.StretchToFill, false);
        }

        // Where the diorama renderer sits in the render pipeline asset's list (read only; -1 = not there).
        static int RendererIndex()
        {
            var pipeline = GraphicsSettings.currentRenderPipeline;
            var wanted = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DioramaRendererPath);
            if (pipeline == null || wanted == null) return -1;
            var list = new SerializedObject(pipeline).FindProperty("m_RendererDataList");
            if (list == null) return -1;
            for (var i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == wanted) return i;
            return -1;
        }
    }
}
