using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Recreo.Gameplay
{
    /// One 3D model in the model stage, drawn by its own small camera into a render texture that the UI shows (D48).
    public class ModelSlot
    {
        internal ModelSlot(Transform root, Transform pivot, Camera camera, RenderTexture texture, bool isBin, float pixelScale)
        {
            Root = root;
            Pivot = pivot;
            Camera = camera;
            Texture = texture;
            IsBin = isBin;
            PixelScale = pixelScale;
        }

        internal Transform Root { get; }
        internal Transform Pivot { get; }
        internal Camera Camera { get; }
        internal bool IsBin { get; }
        internal GameObject Model { get; set; }
        /// The model's renderers and their own (URP Lit) materials, so toon shading can be switched on and off (D58).
        internal Renderer[] Renderers { get; set; }
        internal Material[][] OwnMaterials { get; set; }
        /// Bins only (D105): where the parts were when last drawn (empty = draw again), and when to draw anyway.
        internal Matrix4x4[] DrawnPose { get; set; }
        internal float NextDraw { get; set; }
        /// Draws it again this frame: for a model whose bones moved (the cat, D116), which the pose check can't see.
        public void Redraw() => DrawnPose = null;

        /// What the UI shows (a RawImage's texture).
        public RenderTexture Texture { get; }
        /// How many times bigger than its normal size the picture is drawn (Sharper pictures, D58): 1 = normal. Sizes
        /// given in texels of the picture (the timer outline's width) are multiplied by it, so they look the same.
        public float PixelScale { get; }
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
    /// Since D58 it also applies the look in VisualEffectsConfig, read every frame: toon shading (each model's URP Lit
    /// materials swapped for Recreo/3D/Toon copies), studio lighting (the back light and the studio reflection),
    /// sharper pictures (bigger render textures) and the values the soft shadows read (ModelShadowView).
    public class ModelStage : MonoBehaviour
    {
        const float SlotSpacing = 10f;
        const int MaxTextureSize = 2048;

        [Tooltip("The play field's look and feel: the 3D sizes, angles, spin and rendering settings (Recreo → Configuration).")]
        [SerializeField] PlayFieldConfig config;
        [Tooltip("How the 3D models look: toon shading, studio lighting, sharper pictures, soft shadows (Recreo → Configuration → Visual Effects).")]
        [SerializeField] VisualEffectsConfig effects;
        [SerializeField] Light keyLight;
        [SerializeField] Light fillLight;
        [Tooltip("The studio back light (D58): on with Studio lighting; its brightness, colour and angle come from VisualEffectsConfig.")]
        [SerializeField] Light backLight;

        static readonly int ToonBandsId = Shader.PropertyToID("_RecreoToonBands");
        static readonly int BandSoftnessId = Shader.PropertyToID("_RecreoBandSoftness");
        static readonly int HighlightId = Shader.PropertyToID("_RecreoHighlight");
        static readonly int RimId = Shader.PropertyToID("_RecreoRim");
        static readonly int RimWidthId = Shader.PropertyToID("_RecreoRimWidth");
        static readonly int RimColorId = Shader.PropertyToID("_RecreoRimColor");
        static readonly int ReflectionId = Shader.PropertyToID("_RecreoReflection");
        static readonly int PixelSizeId = Shader.PropertyToID("_RecreoPixelSize");
        static readonly int ItemTexelId = Shader.PropertyToID("_RecreoItemTexel");
        static readonly int BinTexelId = Shader.PropertyToID("_RecreoBinTexel");
        static readonly int PictureScaleId = Shader.PropertyToID(PictureScaleProperty);

        // Raised by RefreshStyles (the Configuration window, after a style's template material changed): every stage then makes its
        // toon copies again, so a template's new values show at once.
        static int styleVersion;
        int styleVersionApplied;

        /// A toon style's template material was changed (Recreo → Configuration → Visual Effects → Selected style settings):
        /// every model gets fresh copies of its template, so the change shows at once in Play Mode.
        public static void RefreshStyles() => styleVersion++;

        readonly Stack<ModelSlot> freeItemSlots = new();
        readonly List<ModelSlot> spinning = new();
        readonly List<ModelSlot> live = new();
        readonly Dictionary<(int style, Material own), Material> toonCopies = new();
        // Each camera's picture scale (Sharper pictures), given to the toon shaders just before it draws, so their ink
        // is as thick on screen in a bigger picture (4 Nov 2026).
        readonly Dictionary<Camera, float> cameraScales = new();
        int nextIndex;
        int layer = -1;
        bool toonApplied;
        int styleApplied = -1;
        bool studioApplied;
        Cubemap studio;
        Color[] studioColours;
        UnityEngine.Rendering.DefaultReflectionMode ownReflectionMode;
        Texture ownReflection;
        float ownReflectionIntensity;

        /// The shared settings (bins read their lid values here).
        public PlayFieldConfig Config => config;
        /// How the models look (D58); the soft shadows read it here. Never null.
        public VisualEffectsConfig Effects => effects;

        void Awake()
        {
            if (config == null)
            {
                Debug.LogError("ModelStage: no PlayFieldConfig is assigned; using the default values.");
                config = ScriptableObject.CreateInstance<PlayFieldConfig>();
            }
            if (effects == null)
            {
                Debug.LogError("ModelStage: no VisualEffectsConfig is assigned; using the default values (no toon shader).");
                effects = ScriptableObject.CreateInstance<VisualEffectsConfig>();
            }
            layer = LayerMask.NameToLayer(config.LayerName);
            if (layer < 0) Debug.LogWarning($"ModelStage: there is no '{config.LayerName}' layer; the 3D models use layer 0.");
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = config.Ambient;

            ownReflectionMode = RenderSettings.defaultReflectionMode;
            ownReflection = RenderSettings.customReflectionTexture;
            ownReflectionIntensity = RenderSettings.reflectionIntensity;
            ApplyLook(true);
        }

        void OnEnable() => UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnBeginCamera;
        void OnDisable() => UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnBeginCamera;

        // Only this stage's cameras: another stage (or the UI camera) leaves the value alone.
        void OnBeginCamera(UnityEngine.Rendering.ScriptableRenderContext context, Camera cam)
        {
            if (cameraScales.TryGetValue(cam, out var scale)) Shader.SetGlobalFloat(PictureScaleId, scale);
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
            ApplyLook(false);
        }

        // D105: a bin is one still picture until its lid moves, its model is swapped or its look changes, so its camera
        // draws only then, and once a second for anything missed (a value changed in the Configuration window, a phone
        // that lost its textures in the background). Before, every bin was drawn again every frame: about half the draws
        // of a level. Items the same since 23 Dec 2026: they turn, but not in the pause menu or a skill check, while
        // dragged, or with Reduce animations. One timed picture a frame, so the bins no longer all draw at once.
        void LateUpdate()
        {
            var timedDone = false;
            foreach (var slot in live)
            {
                if (slot.Renderers == null) continue;
                var moved = Moved(slot);
                var due = !moved && !timedDone && Time.unscaledTime >= slot.NextDraw;
                timedDone |= due;
                slot.Camera.enabled = moved || due;
                if (slot.Camera.enabled) slot.NextDraw = Time.unscaledTime + 1f;
            }
        }

        static bool Moved(ModelSlot slot)
        {
            var moved = slot.DrawnPose == null || slot.DrawnPose.Length != slot.Renderers.Length;
            if (moved) slot.DrawnPose = new Matrix4x4[slot.Renderers.Length];
            for (var i = 0; i < slot.Renderers.Length; i++)
            {
                if (slot.Renderers[i] == null) continue;
                var pose = slot.Renderers[i].localToWorldMatrix;
                if (pose == slot.DrawnPose[i]) continue;
                slot.DrawnPose[i] = pose;
                moved = true;
            }
            return moved;
        }

        // The visual effects (D58), read every frame so the Configuration window changes them live.
        void ApplyLook(bool force)
        {
            // Toon shading: the shader's values are global, so one call reaches every model.
            SetToonGlobals(effects);
            // The intentional low resolution (D61): the pictures' UI shaders read them in blocks of this many texels of a
            // normal-size picture. The block's size in the picture (UV) comes from the normal texture sizes, not from
            // each render texture's own size, so a picture drawn bigger (Sharper pictures, even one switched on during
            // play, or a menu rig's saved texture) shows blocks of the same size (fixed 4 Nov 2026: the size used to
            // be multiplied by the current Picture Scale, which doubled the blocks of pictures made before the switch).
            var pickedStyle = effects.SelectedStyle;
            var pixelSize = effects.ToonShading && pickedStyle != null && pickedStyle.Template != null
                ? pickedStyle.PixelSize
                : 1f;
            Shader.SetGlobalFloat(PixelSizeId, pixelSize);
            var itemSize = Mathf.Max(1, config.ItemTextureSize);
            Shader.SetGlobalVector(ItemTexelId, new Vector4(1f / itemSize, 1f / itemSize, 0f, 0f));
            var binSize = config.BinTextureSize;
            Shader.SetGlobalVector(BinTexelId, new Vector4(1f / Mathf.Max(1, binSize.x), 1f / Mathf.Max(1, binSize.y), 0f, 0f));

            // A style's template changed in the Configuration window: the old copies go, and new ones are made below.
            var restyle = styleVersionApplied != styleVersion;
            if (restyle)
            {
                styleVersionApplied = styleVersion;
                foreach (var copy in toonCopies.Values)
                    if (copy != null) Destroy(copy);
                toonCopies.Clear();
            }

            // Toon shading switched, or another style picked in the dropdown (D60): every model gets new materials.
            if (force || restyle || effects.ToonShading != toonApplied || effects.SelectedStyleIndex != styleApplied)
            {
                toonApplied = effects.ToonShading;
                styleApplied = effects.SelectedStyleIndex;
                foreach (var slot in live) ApplyMaterials(slot);
            }

            // Studio lighting: the back light, and the studio reflection for every material (URP Lit and toon).
            var studioOn = effects.StudioLighting;
            if (backLight != null)
            {
                backLight.enabled = studioOn;
                backLight.intensity = effects.BackLightIntensity;
                backLight.color = effects.BackLightColor;
                backLight.transform.rotation = Quaternion.Euler(effects.BackLightAngles);
            }
            Shader.SetGlobalFloat(ReflectionId, studioOn ? effects.ReflectionStrength : 0f);
            if (studioOn)
            {
                if (StudioColoursChanged())
                {
                    if (studio != null) Destroy(studio);
                    studio = StudioReflection.Create(effects);
                    studioApplied = false;
                }
                if (!studioApplied || force)
                {
                    RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
                    RenderSettings.customReflectionTexture = studio;
                    studioApplied = true;
                }
                RenderSettings.reflectionIntensity = effects.ReflectionStrength;
            }
            else if (studioApplied || force)
            {
                RestoreReflection();
                studioApplied = false;
            }
        }

        bool StudioColoursChanged()
        {
            var now = new[] { effects.StudioCeiling, effects.StudioWalls, effects.StudioFloor,
                              new Color(effects.SoftBoxBrightness, 0f, 0f) };
            if (studio != null && studioColours != null)
            {
                var same = true;
                for (var i = 0; i < now.Length; i++) same &= now[i] == studioColours[i];
                if (same) return false;
            }
            studioColours = now;
            return true;
        }

        void RestoreReflection()
        {
            RenderSettings.defaultReflectionMode = ownReflectionMode;
            RenderSettings.customReflectionTexture = ownReflection;
            RenderSettings.reflectionIntensity = ownReflectionIntensity;
        }

        // Each renderer gets its own materials back, or a toon copy of each (made once per material and kept).
        void ApplyMaterials(ModelSlot slot)
        {
            if (slot.Renderers == null) return;
            slot.DrawnPose = null; // drawn again
            for (var r = 0; r < slot.Renderers.Length; r++)
            {
                var renderer = slot.Renderers[r];
                if (renderer == null) continue;
                var own = slot.OwnMaterials[r];
                // Toon shading off, or the "None" style (no template): the models' own URP Lit materials.
                var style = effects.SelectedStyle;
                if (!toonApplied || (style != null && style.Template == null))
                {
                    renderer.sharedMaterials = own;
                    continue;
                }
                var swapped = new Material[own.Length];
                for (var m = 0; m < own.Length; m++) swapped[m] = ToonCopy(own[m]);
                renderer.sharedMaterials = swapped;
            }
        }

        // A copy of the model's material in the selected toon style (D60), made once per style and material and kept.
        // A style made for this project (Copy All Properties) takes every same-named value, so see-through materials
        // keep their blend settings. Another shader starts from its template material (its own look) and gets only the
        // model's picture and colour. A see-through material on a style that can't draw one uses Recreo Toon instead.
        Material ToonCopy(Material own)
        {
            if (own == null) return null;
            var styleIndex = effects.SelectedStyleIndex;
            if (toonCopies.TryGetValue((styleIndex, own), out var copy)) return copy;
            copy = StyledCopy(effects, own);
            toonCopies[(styleIndex, own)] = copy;
            return copy;
        }

        /// A new copy of a model's material in the selected toon style (the rules are in the comment above ToonCopy).
        /// Static, and without the stage's cache, so the Editor's still-picture tool (Recreo → Tools → Render bin still
        /// pictures, 13 Nov 2026) styles a bin exactly as the game does. The caller owns the copy and destroys it.
        public static Material StyledCopy(VisualEffectsConfig effects, Material own)
        {
            if (effects == null || own == null) return null;
            Material copy;
            var style = effects.SelectedStyle;
            var seeThrough = own.renderQueue >= 2500 || (own.HasProperty("_Surface") && own.GetFloat("_Surface") > 0.5f);
            if (style == null || style.Template == null || (seeThrough && !style.SupportsTransparency))
            {
                copy = new Material(effects.ToonShader) { name = own.name + " (Recreo Toon)" };
                copy.CopyPropertiesFromMaterial(own);
                copy.shader = effects.ToonShader;
                copy.renderQueue = own.renderQueue;
            }
            else if (style.CopyAllProperties)
            {
                copy = new Material(style.Template) { name = $"{own.name} ({style.Name})" };
                copy.CopyPropertiesFromMaterial(own);
                copy.shader = style.Template.shader;
                copy.renderQueue = own.renderQueue;
                KeepStyleValues(style.Template, copy, own);
                // An outline pass (Cel + Ink's ink) would show through glass and clear plastic as a dark fill.
                if (seeThrough) copy.SetShaderPassEnabled("SRPDefaultUnlit", false);
            }
            else
            {
                copy = new Material(style.Template) { name = $"{own.name} ({style.Name})" };
                var texture = own.HasProperty("_BaseMap") ? own.GetTexture("_BaseMap") : own.mainTexture;
                var colour = own.HasProperty("_BaseColor") ? own.GetColor("_BaseColor") : Color.white;
                foreach (var name in style.TextureProperties)
                    if (copy.HasProperty(name)) copy.SetTexture(name, texture);
                foreach (var name in style.ColorProperties)
                    if (copy.HasProperty(name)) copy.SetColor(name, colour);
            }
            return copy;
        }

        /// The toon shaders' shared values (global shader values, so one call reaches every model). Static so the
        /// Editor's still-picture tool can set them outside Play.
        public static void SetToonGlobals(VisualEffectsConfig effects)
        {
            Shader.SetGlobalFloat(ToonBandsId, effects.ToonBands);
            Shader.SetGlobalFloat(BandSoftnessId, effects.BandSoftness);
            Shader.SetGlobalFloat(HighlightId, effects.HighlightStrength);
            Shader.SetGlobalFloat(RimId, effects.RimStrength);
            Shader.SetGlobalFloat(RimWidthId, effects.RimWidth);
            Shader.SetGlobalColor(RimColorId, effects.RimColor);
        }

        /// The name of the global value that keeps ink outlines the same width in a picture drawn bigger or smaller
        /// than the play field's (each camera's own scale; see OnBeginCamera).
        public const string PictureScaleProperty = "_RecreoPictureScale";

        // CopyPropertiesFromMaterial also resets every value the model's own material doesn't have (the style's tones,
        // palette, rim, ink) to the shader's defaults, so those are put back from the template: the template's values
        // are the style's look (Configuration → Visual Effects → Selected style settings). Fixed 4 Nov 2026.
        static void KeepStyleValues(Material template, Material copy, Material own)
        {
            var shader = template.shader;
            for (var i = 0; i < shader.GetPropertyCount(); i++)
            {
                var id = shader.GetPropertyNameId(i);
                if (own.HasProperty(id)) continue;
                switch (shader.GetPropertyType(i))
                {
                    case UnityEngine.Rendering.ShaderPropertyType.Color:
                        copy.SetColor(id, template.GetColor(id));
                        break;
                    case UnityEngine.Rendering.ShaderPropertyType.Vector:
                        copy.SetVector(id, template.GetVector(id));
                        break;
                    case UnityEngine.Rendering.ShaderPropertyType.Float:
                    case UnityEngine.Rendering.ShaderPropertyType.Range:
                        copy.SetFloat(id, template.GetFloat(id));
                        break;
                    case UnityEngine.Rendering.ShaderPropertyType.Int:
                        copy.SetInteger(id, template.GetInteger(id));
                        break;
                    case UnityEngine.Rendering.ShaderPropertyType.Texture:
                        copy.SetTexture(id, template.GetTexture(id));
                        break;
                }
            }
        }

        /// Takes in a permanent model rig made in the scene (D60: the main menu's bins; since 8 Nov 2026 also the play
        /// field's bins), so it gets the toon style and its lid can be found like a rented bin's (and SwapModel can give
        /// it the dirty or full model). Null if the rig is incomplete (no camera, pivot, model or texture). Nothing is created: the rig's camera, model and render texture
        /// are scene objects and assets.
        public ModelSlot AdoptRig(ModelRig rig)
        {
            if (rig == null || rig.Camera == null || rig.Pivot == null || rig.Model == null || rig.Texture == null) return null;

            var pixelScale = rig.Texture != null && config.BinTextureSize.x > 0
                ? (float)rig.Texture.width / config.BinTextureSize.x
                : 1f;
            cameraScales[rig.Camera] = pixelScale;
#if !UNITY_EDITOR // the saved texture is an asset: never changed in the Editor
            if (GraphicsSetting.Level == GraphicsLevel.Low && rig.Texture.antiAliasing > 2)
            {
                rig.Texture.Release();
                rig.Texture.antiAliasing = 2;
            }
#endif
            var slot = new ModelSlot(rig.transform, rig.Pivot, rig.Camera, rig.Texture, true, pixelScale)
            {
                Model = rig.Model
            };
            slot.Renderers = rig.Model.GetComponentsInChildren<Renderer>(true);
            slot.OwnMaterials = new Material[slot.Renderers.Length][];
            for (var i = 0; i < slot.Renderers.Length; i++) slot.OwnMaterials[i] = slot.Renderers[i].sharedMaterials;
            ApplyMaterials(slot);
            live.Add(slot);
            return slot;
        }

        int Scaled(int size) => Mathf.Clamp(Mathf.RoundToInt(size * effects.PictureScale), 1, MaxTextureSize);

        /// A slot showing this item model, framed so it never leaves the picture while it spins.
        public ModelSlot RentItem(GameObject prefab)
        {
            var size = Scaled(config.ItemTextureSize);
            // A pooled slot keeps its texture; one made before the size was changed in the Configuration window is replaced.
            var slot = freeItemSlots.Count > 0 ? freeItemSlots.Pop() : null;
            if (slot != null && slot.Texture.width != size)
            {
                DestroySlot(slot);
                slot = null;
            }
            if (slot == null) slot = CreateSlot(new Vector2Int(size, size), false, (float)size / config.ItemTextureSize);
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
            var normal = config.BinTextureSize;
            var size = new Vector2Int(Scaled(normal.x), Scaled(normal.y));
            var slot = CreateSlot(size, true, (float)size.x / normal.x);
            Place(slot, prefab, config.BinYaw);
            foreach (var t in slot.Model.GetComponentsInChildren<Transform>(true))
                if (t.name.EndsWith("_Title_Mesh") || t.name.EndsWith("_Title")) t.gameObject.SetActive(false);
            FrameBin(slot);
            return slot;
        }

        /// Shows another model in a bin's slot (D64: its dirty or full version), keeping the camera's framing, so the bin
        /// stays the same size on screen. The new model's English title is hidden like the first one's.
        public void SwapModel(ModelSlot slot, GameObject prefab)
        {
            if (slot == null || prefab == null) return;

            live.Remove(slot);
            if (slot.Model != null) Destroy(slot.Model);
            slot.Model = null;
            Place(slot, prefab, config.BinYaw);
            foreach (var t in slot.Model.GetComponentsInChildren<Transform>(true))
                if (t.name.EndsWith("_Title_Mesh") || t.name.EndsWith("_Title")) t.gameObject.SetActive(false);
        }

        /// Gives an item slot back (its card has gone).
        public void Return(ModelSlot slot)
        {
            if (slot == null || slot.IsBin) return;

            spinning.Remove(slot);
            live.Remove(slot);
            if (slot.Model != null) Destroy(slot.Model);
            slot.Model = null;
            slot.Renderers = null;
            slot.OwnMaterials = null;
            slot.Spinning = false;
            slot.Camera.enabled = false;
            freeItemSlots.Push(slot);
        }

        ModelSlot CreateSlot(Vector2Int size, bool isBin, float pixelScale)
        {
            var root = new GameObject(isBin ? "BinSlot" : "ItemSlot").transform;
            root.SetParent(transform, false);
            root.localPosition = new Vector3(SlotSpacing * nextIndex++, 0f, 0f);
            var pivot = new GameObject("Pivot").transform;
            pivot.SetParent(root, false);

            // A picture drawn bigger than it is shown (Sharper pictures) gets mipmaps (smaller copies made after each
            // frame), so the UI scales it down smoothly instead of skipping pixels.
            var supersampled = pixelScale > 1.01f;
            var texture = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32)
            {
                // Render textures accept 1, 2, 4 or 8 samples.
                antiAliasing = Mathf.Clamp(Mathf.ClosestPowerOfTwo(config.AntiAliasing), 1, GraphicsSetting.Level == GraphicsLevel.Low ? 2 : 8),
                useMipMap = supersampled,
                autoGenerateMips = supersampled,
                filterMode = supersampled ? FilterMode.Trilinear : FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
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
            cameraScales[cam] = pixelScale;
            cam.allowHDR = false;
            cam.allowMSAA = true;
            cam.useOcclusionCulling = false;
            var data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            data.SetRenderer(config.RendererIndex);
            data.renderPostProcessing = false;
            data.renderShadows = false;
            data.antialiasing = AntialiasingMode.None;

            return new ModelSlot(root, pivot, cam, texture, isBin, pixelScale);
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
            slot.Renderers = model.GetComponentsInChildren<Renderer>(true);
            slot.OwnMaterials = new Material[slot.Renderers.Length][];
            for (var i = 0; i < slot.Renderers.Length; i++) slot.OwnMaterials[i] = slot.Renderers[i].sharedMaterials;
            ApplyMaterials(slot);
            live.Add(slot);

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

        void FrameBin(ModelSlot slot) =>
            FrameBin(slot.Camera, slot.Model, slot.FindPart("LidHinge"), config, (float)slot.Texture.width / slot.Texture.height);

        /// Points a bin's camera at it, framed with its lid closed and open, so the open lid stays in the picture. Also
        /// used by the editor tool that builds the main menu's permanent bin rigs (D60), so both frame bins the same way.
        public static void FrameBin(Camera camera, GameObject model, Transform hinge, PlayFieldConfig config, float aspect)
        {
            var b = Bounds(model);
            if (hinge != null)
            {
                var closed = hinge.localRotation;
                hinge.localRotation = closed * Quaternion.AngleAxis(config.LidOpenDegrees, config.LidAxis);
                b.Encapsulate(Bounds(model));
                hinge.localRotation = closed;
            }
            var dir = config.BinViewDirection.normalized;
            var size = Mathf.Max(b.extents.y, b.extents.x / Mathf.Max(0.01f, aspect)) * config.BinPadding;
            Aim(camera, b.center, dir, size, b.extents.magnitude);
        }

        static void Aim(ModelSlot slot, Vector3 centre, Vector3 direction, float orthoSize, float radius) =>
            Aim(slot.Camera, centre, direction, orthoSize, radius);

        static void Aim(Camera camera, Vector3 centre, Vector3 direction, float orthoSize, float radius)
        {
            var distance = radius * 4f + 1f;
            camera.orthographicSize = Mathf.Max(0.01f, orthoSize);
            camera.transform.position = centre + direction * distance;
            camera.transform.LookAt(centre);
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = distance + radius * 4f;
        }

        /// The world-space box around every renderer of a model.
        public static Bounds Bounds(GameObject model)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(model.transform.position, Vector3.one * 0.1f);
            var b = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        void OnDestroy()
        {
            if (studioApplied) RestoreReflection();
            Shader.SetGlobalFloat(PixelSizeId, 1f);
            if (studio != null) Destroy(studio);
            foreach (var copy in toonCopies.Values)
                if (copy != null) Destroy(copy);
            toonCopies.Clear();

            foreach (var cam in GetComponentsInChildren<Camera>(true))
            {
                // A permanent rig's render texture is a saved asset (D60): keep it.
                // (true): a rig switched off (a bin the level hides) is still a rig.
                if (cam.targetTexture == null || cam.GetComponentInParent<ModelRig>(true) != null) continue;
                var texture = cam.targetTexture;
                cam.targetTexture = null;
                texture.Release();
                Destroy(texture);
            }
        }
    }
}
