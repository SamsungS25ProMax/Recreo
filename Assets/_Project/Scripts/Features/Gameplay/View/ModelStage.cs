using System.Collections.Generic;
using Recreo.Common;
using Recreo.Data;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Recreo.Gameplay
{
    /// One 3D model in the model stage, drawn by its own small camera into a render texture that the UI shows (D48).
    public class ModelSlot
    {
        internal ModelSlot(Transform root, Transform pivot, Camera camera, RenderTexture texture, bool isBin)
        {
            Root = root;
            Pivot = pivot;
            Camera = camera;
            Texture = texture;
            IsBin = isBin;
        }

        internal Transform Root { get; }
        internal Transform Pivot { get; }
        internal Camera Camera { get; }
        internal bool IsBin { get; }
        internal GameObject Model { get; set; }

        /// What the UI shows (a RawImage's texture).
        public RenderTexture Texture { get; }
        /// Items turn slowly while this is on (game time; never with Reduce animations).
        public bool Spinning { get; set; }

        /// A named part of the model, such as a bin's "LidHinge" (in the FBX it is "PAPER_LidHinge" and so on, so a
        /// name ending in "_LidHinge" also matches). Null if it has none.
        public Transform FindPart(string partName)
        {
            if (Model == null) return null;
            foreach (var t in Model.GetComponentsInChildren<Transform>(true))
                if (t.name == partName || t.name.EndsWith("_" + partName)) return t;
            return null;
        }
    }

    /// A small 3D studio far away from the UI (D48). The game's UI is 2D (uGUI with the URP 2D renderer, which
    /// can't light 3D models), so each 3D item and bin gets its own slot here: the model, and an orthographic camera
    /// that uses the 3D (Forward) renderer and draws only the Models3D layer into a render texture with a
    /// transparent background. Item slots are pooled and returned when the card goes; spinning items turn on game
    /// time, so they stop when the game is paused. One stage per scene (Gameplay, Challenge). Every number it uses
    /// (sizes, angles, spin, framing, rendering) comes from PlayFieldConfig, shared by both scenes and read live.
    public class ModelStage : MonoBehaviour
    {
        const float SlotSpacing = 10f;

        [Tooltip("The play field's look and feel: the 3D sizes, angles, spin and rendering settings (Recreo → Sandbox).")]
        [SerializeField] PlayFieldConfig config;
        [SerializeField] Light keyLight;
        [SerializeField] Light fillLight;

        readonly Stack<ModelSlot> freeItemSlots = new();
        readonly List<ModelSlot> spinning = new();
        int nextIndex;
        int layer = -1;

        /// The shared settings (bins read their lid values here).
        public PlayFieldConfig Config => config;

        void Awake()
        {
            if (config == null)
            {
                Debug.LogError("ModelStage: no PlayFieldConfig is assigned; using the default values.");
                config = ScriptableObject.CreateInstance<PlayFieldConfig>();
            }
            layer = LayerMask.NameToLayer(config.LayerName);
            if (layer < 0) Debug.LogWarning($"ModelStage: there is no '{config.LayerName}' layer; the 3D models use layer 0.");
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = config.Ambient;
        }

        void Update()
        {
            var still = UiTween.Reduced;
            foreach (var slot in spinning)
            {
                if (slot.Model == null) continue;
                if (still) slot.Pivot.localRotation = Quaternion.Euler(0f, config.ItemRestYaw, 0f);
                else if (slot.Spinning) slot.Pivot.Rotate(0f, config.SpinDegreesPerSecond * Time.deltaTime, 0f, Space.World);
            }
        }

        /// A slot showing this item model, framed so it never leaves the picture while it spins.
        public ModelSlot RentItem(GameObject prefab)
        {
            var size = config.ItemTextureSize;
            // A pooled slot keeps its texture; one made before the size was changed in the sandbox is replaced.
            var slot = freeItemSlots.Count > 0 ? freeItemSlots.Pop() : null;
            if (slot != null && slot.Texture.width != size)
            {
                DestroySlot(slot);
                slot = null;
            }
            if (slot == null) slot = CreateSlot(new Vector2Int(size, size), false);
            Place(slot, prefab, 0f);
            slot.Pivot.localRotation = Quaternion.Euler(0f, config.ItemRestYaw, 0f);
            FrameItem(slot);
            slot.Spinning = true;
            spinning.Add(slot);
            return slot;
        }

        /// A slot showing this bin, framed with room for its lid to open. The model's English title is hidden: the
        /// game shows its own name tag in the current language (the developer's choice).
        public ModelSlot RentBin(GameObject prefab)
        {
            var slot = CreateSlot(config.BinTextureSize, true);
            Place(slot, prefab, config.BinYaw);
            foreach (var t in slot.Model.GetComponentsInChildren<Transform>(true))
                if (t.name.EndsWith("_Title_Mesh") || t.name.EndsWith("_Title")) t.gameObject.SetActive(false);
            FrameBin(slot);
            return slot;
        }

        /// Gives an item slot back (its card has gone).
        public void Return(ModelSlot slot)
        {
            if (slot == null || slot.IsBin) return;

            spinning.Remove(slot);
            if (slot.Model != null) Destroy(slot.Model);
            slot.Model = null;
            slot.Spinning = false;
            slot.Camera.enabled = false;
            freeItemSlots.Push(slot);
        }

        ModelSlot CreateSlot(Vector2Int size, bool isBin)
        {
            var root = new GameObject(isBin ? "BinSlot" : "ItemSlot").transform;
            root.SetParent(transform, false);
            root.localPosition = new Vector3(SlotSpacing * nextIndex++, 0f, 0f);
            var pivot = new GameObject("Pivot").transform;
            pivot.SetParent(root, false);

            var texture = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32)
            {
                // Render textures accept 1, 2, 4 or 8 samples.
                antiAliasing = Mathf.Clamp(Mathf.ClosestPowerOfTwo(config.AntiAliasing), 1, 8),
                name = root.name + "_Texture"
            };
            texture.Create();

            var cameraObject = new GameObject("Camera");
            cameraObject.transform.SetParent(root, false);
            var cam = cameraObject.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            cam.cullingMask = layer >= 0 ? 1 << layer : 1;
            cam.targetTexture = texture;
            cam.allowHDR = false;
            cam.allowMSAA = true;
            cam.useOcclusionCulling = false;
            var data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            data.SetRenderer(config.RendererIndex);
            data.renderPostProcessing = false;
            data.renderShadows = false;
            data.antialiasing = AntialiasingMode.None;

            return new ModelSlot(root, pivot, cam, texture, isBin);
        }

        void DestroySlot(ModelSlot slot)
        {
            slot.Camera.targetTexture = null;
            slot.Texture.Release();
            Destroy(slot.Texture);
            Destroy(slot.Root.gameObject);
        }

        void Place(ModelSlot slot, GameObject prefab, float yaw)
        {
            slot.Pivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var model = Instantiate(prefab, slot.Pivot);
            model.name = prefab.name;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
                if (layer >= 0) t.gameObject.layer = layer;
            slot.Model = model;

            // Centre the model on the pivot, so it turns around its own middle.
            var bounds = Bounds(model);
            model.transform.position += slot.Pivot.position - bounds.center;
            slot.Camera.enabled = true;
        }

        void FrameItem(ModelSlot slot)
        {
            var b = Bounds(slot.Model);
            // Spinning around the vertical axis: the widest it can get is the radius of its footprint.
            var footprint = new Vector2(b.extents.x, b.extents.z).magnitude;
            var dir = config.ItemViewDirection.normalized;
            var pitch = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f));
            var halfHeight = b.extents.y * Mathf.Cos(pitch) + footprint * Mathf.Abs(Mathf.Sin(pitch));
            var aspect = (float)slot.Texture.width / slot.Texture.height;
            var size = Mathf.Max(halfHeight, footprint / aspect) * config.ItemPadding;
            Aim(slot, b.center, dir, size, footprint + b.extents.y);
        }

        void FrameBin(ModelSlot slot)
        {
            // Frame the bin with its lid closed and open, so the open lid stays in the picture.
            var hinge = slot.FindPart("LidHinge");
            var b = Bounds(slot.Model);
            if (hinge != null)
            {
                var closed = hinge.localRotation;
                hinge.localRotation = closed * Quaternion.AngleAxis(config.LidOpenDegrees, config.LidAxis);
                b.Encapsulate(Bounds(slot.Model));
                hinge.localRotation = closed;
            }
            var dir = config.BinViewDirection.normalized;
            var aspect = (float)slot.Texture.width / slot.Texture.height;
            var size = Mathf.Max(b.extents.y, b.extents.x / aspect) * config.BinPadding;
            Aim(slot, b.center, dir, size, b.extents.magnitude);
        }

        static void Aim(ModelSlot slot, Vector3 centre, Vector3 direction, float orthoSize, float radius)
        {
            var distance = radius * 4f + 1f;
            slot.Camera.orthographicSize = Mathf.Max(0.01f, orthoSize);
            slot.Camera.transform.position = centre + direction * distance;
            slot.Camera.transform.LookAt(centre);
            slot.Camera.nearClipPlane = 0.01f;
            slot.Camera.farClipPlane = distance + radius * 4f;
        }

        static Bounds Bounds(GameObject model)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(model.transform.position, Vector3.one * 0.1f);
            var b = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        void OnDestroy()
        {
            foreach (var cam in GetComponentsInChildren<Camera>(true))
            {
                if (cam.targetTexture == null) continue;
                var texture = cam.targetTexture;
                cam.targetTexture = null;
                texture.Release();
                Destroy(texture);
            }
        }
    }
}
