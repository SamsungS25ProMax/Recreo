using System.Collections.Generic;
using System.IO;
using System.Linq;
using Recreo.Common;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Town;
using Recreo.Tutorial;
using TMPro;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Recreo.EditorTools
{
    /// Builds the tutorial's sky island screen in the MainMenu scene (D86, 3 Dec 2026). Safe to run again after a new
    /// export from Blender (BlenderSource/Dioramas/run_sky_island.py writes Art/Models/Dioramas/Diorama_SkyIsland.fbx):
    /// - materials Art/Materials/Dioramas/SkyIsland/ (Recreo/3D/Diorama; SKY_* carry the Poly Haven pictures, CC0),
    ///   remapped onto the FBX by name; the pictures imported as repeating textures; the wind clip's import settings;
    /// - `Dioramas/SkyIsland` (1000 m from the town, Diorama3D layer): the model with its marks hidden, places taken from
    ///   the marks (start, tap-here spot, door stand, doorway), the ground and door tap areas, the walking area (a
    ///   NavMeshSurface over the walk mark, baked and saved to Scenes/MainMenu/NavMesh_SkyIsland.asset), the player (as
    ///   the town's), the green path and click ripples, the island's warm sun (saved off), the wind (an AudioSource), the
    ///   sign's label, the follow shot with the handheld wobble, and the SkyIslandView and DioramaMotion that bring it
    ///   to life;
    /// - `Screen_SkyIsland` (a screen of MenuScreens, saved off): a canvas copied from the town's (its spot card becomes
    ///   the tower door's card; the star plate, hint and Back are removed), the tutorial's bubble, Skip and pointer
    ///   copied from the Gameplay scene's practice room overlay, a pointer anchor, and SkyIslandInstaller wired;
    /// - the handheld wobble on the town's shot too (TownShot), and TownInstaller → Dioramas;
    /// - TutorialConfig's island camera offset and aim turned to match the Blender camera's view direction.
    /// Then it saves the scene. Run Recreo → Tools → Tutorial → Rebuild lessons and text only first (the lessons).
    public static class SkyIslandTool
    {
        const string FbxPath = "Assets/_Project/Art/Models/Dioramas/Diorama_SkyIsland.fbx";
        const string MatFolder = "Assets/_Project/Art/Materials/Dioramas/SkyIsland";
        const string TexFolder = "Assets/ThirdParty/PolyHaven/Textures/";
        const string StreakTexture = "Assets/_Project/Art/Models/Dioramas/SkyIsland/T_SKY_WaterStreaks.png";
        const string WindClip = "Assets/_Project/Audio/Ambience/amb_wind_sky_island.wav";
        const string NoiseProfile = "Packages/com.unity.cinemachine/Presets/Noise/Handheld_normal_mild.asset";
        const string NavMeshPath = "Assets/_Project/Scenes/MainMenu/NavMesh_SkyIsland.asset";
        const string GameplayScene = "Assets/_Project/Scenes/Gameplay.unity";
        const string TutorialConfigPath = "Assets/_Project/Data/Tutorial/TutorialConfig.asset";
        const string DioramaConfigPath = "Assets/_Project/Data/Config/DioramaConfig.asset";
        const string TownConfigPath = "Assets/_Project/Data/Config/TownConfig.asset";
        const string FontPath = UiKitTool.ButtonFont;   // Permanent Marker since D97 (was Archivo ExtraBold)
        const string RootName = "SkyIsland";
        const string ScreenName = "Screen_SkyIsland";
        static readonly Vector3 IslandOffset = new(1000f, 0f, 0f); // from Dioramas: far beyond the town camera's 400 m

        // The textured materials and their Poly Haven pictures (CC0, Assets/ThirdParty/PolyHaven/SOURCE.md).
        static readonly Dictionary<string, string> Pictures = new()
        {
            { "SKY_Stone", "castle_wall_slates_diff_1k.jpg" },
            { "SKY_Rock", "aerial_rocks_02_diff_1k.jpg" },
            { "SKY_Grass", "leafy_grass_diff_1k.jpg" },
            { "SKY_Roof", "red_slate_roof_tiles_01_diff_1k.jpg" },
            { "SKY_Wood", "old_planks_02_diff_1k.jpg" },
            { "SKY_Path", "stone_pathway_diff_1k.jpg" },
            { "SKY_Trail", "rocky_trail_diff_1k.jpg" },
        };

        // Their bumps (3 Dec 2026 polish: the developer asked for a semi-realistic, detailed island): the normal maps
        // of the same Poly Haven assets, on the Diorama shader's _BumpMap (_NORMALMAP).
        static readonly Dictionary<string, string> NormalMaps = new()
        {
            { "SKY_Stone", "castle_wall_slates_nor_gl_1k.jpg" },
            { "SKY_Rock", "aerial_rocks_02_nor_gl_1k.jpg" },
            { "SKY_Grass", "leafy_grass_nor_gl_1k.jpg" },
            { "SKY_Roof", "red_slate_roof_tiles_01_nor_gl_1k.jpg" },
            { "SKY_Wood", "old_planks_02_nor_gl_1k.jpg" },
            { "SKY_Trail", "rocky_trail_nor_gl_1k.jpg" },
        };

        // The imported Poly Haven models (3 Dec 2026 polish; placed by BlenderSource/Dioramas/sky_island_assets.py):
        // material, picture, normal map, wind sway (m), drawn on both sides (thin leaves and petals), ink width (pixels).
        static readonly (string name, string picture, string normals, float wind, bool twoSided, float ink)[] Models =
        {
            ("PH_TreeBark", "island_tree_02_diff_1k.jpg", "island_tree_02_nor_gl_1k.jpg", 0.035f, false, 0f),
            ("PH_TreeLeaves", "island_tree_02_leaves_diff_1k.jpg", "island_tree_02_leaves_nor_gl_1k.jpg", 0.035f, true, 0f),
            ("PH_TreeBranches", "island_tree_02_branches_diff_1k.jpg", "island_tree_02_branches_nor_gl_1k.jpg", 0.035f, true, 0f),
            ("PH_Gazania", "flower_gazania_diff_1k.jpg", "flower_gazania_nor_gl_1k.jpg", 0.03f, true, 0f),
            ("PH_Periwinkle", "periwinkle_plant_diff_1k.jpg", "periwinkle_plant_nor_gl_1k.jpg", 0.03f, true, 0f),
            ("PH_Celandine", "celandine_01_diff_1k.jpg", "celandine_01_nor_gl_1k.jpg", 0.03f, true, 0f),
            ("PH_Dandelion", "dandelion_01_diff_1k.jpg", "dandelion_01_nor_gl_1k.jpg", 0.03f, true, 0f),
            ("PH_Fern", "fern_02_diff_1k.jpg", "fern_02_nor_gl_1k.jpg", 0.03f, true, 0f),
            ("PH_Lantern", "wooden_lantern_01_diff_1k.jpg", "wooden_lantern_01_nor_gl_1k.jpg", 0f, true, 0.8f),
            ("PH_MossRock", "rock_moss_set_01_diff_1k.jpg", "rock_moss_set_01_nor_gl_1k.jpg", 0f, false, 1.0f),
        };

        // golden hour: a warm haze that melts the cloud sea into the sky
        static readonly Color Haze = new(0.98f, 0.82f, 0.74f, 1f);

        [MenuItem("Recreo/Tools/Tutorial/Build sky island (MainMenu, open scene)")]
        static void Menu() => Debug.Log("Sky island: " + Build());

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.name != "MainMenu") return "open the MainMenu scene first";
            var dioramasRoot = scene.GetRootGameObjects().FirstOrDefault(r => r.name == "Dioramas");
            var rig = GameObject.Find("Dioramas/Diorama_Menu");
            var screens = Object.FindFirstObjectByType<MenuScreens>(FindObjectsInactive.Include);
            var townInstaller = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (dioramasRoot == null || rig == null || screens == null || townInstaller == null)
                return "Dioramas/Diorama_Menu, MenuScreens or TownInstaller not found (build the town first)";
            var layer = LayerMask.NameToLayer("Diorama3D");
            if (layer < 0) return "the Diorama3D layer is missing";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath) == null) return FbxPath + " not exported yet (run_sky_island.py)";

            var report = new List<string>();
            var tutorial = AssetDatabase.LoadAssetAtPath<TutorialConfig>(TutorialConfigPath);
            var dioramaConfig = AssetDatabase.LoadAssetAtPath<DioramaConfig>(DioramaConfigPath);
            var townConfig = AssetDatabase.LoadAssetAtPath<TownConfig>(TownConfigPath);
            var noise = AssetDatabase.LoadAssetAtPath<NoiseSettings>(NoiseProfile);
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (tutorial == null || dioramaConfig == null || townConfig == null) return "TutorialConfig, DioramaConfig or TownConfig missing";
            if (tutorial.SkyIslandLessons.Count == 0) report.Add("warning: TutorialConfig has no sky island lessons (Rebuild lessons and text only)");
            if (noise == null) report.Add("warning: Cinemachine's Handheld_normal_mild profile not found (no wobble)");

            // ---- assets
            var materials = Materials();
            Remap(materials);
            ImportWind();
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            var townSun = rig.transform.Find("Sun") != null ? rig.transform.Find("Sun").GetComponent<Light>() : null;
            var rigCamera = TownTool.GetRigCamera(rig);

            // ---- the island
            var old = dioramasRoot.transform.Find(RootName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = TownTool.New(RootName, dioramasRoot.transform, IslandOffset, layer);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform);
            model.name = "Diorama_SkyIsland";
            TownTool.SetLayer(model, layer);
            foreach (var cam in model.GetComponentsInChildren<Camera>(true)) cam.enabled = false; // they only mark the view
            var fbxCamera = model.GetComponentsInChildren<Camera>(true).FirstOrDefault(c => c.name == "DioramaCamera");
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name.StartsWith("Mark_")) r.enabled = false; // measured, never seen
                var m = r.sharedMaterial != null ? r.sharedMaterial.name : "";
                // the sky dome, the clouds, the glow and the pond cast no shadow (the dome would shade the whole island)
                if (m.StartsWith("DIO_Sky") || m.StartsWith("SKY_Pond") || m.StartsWith("DIO_Glow") ||
                    m.StartsWith("SKY_Trail") || m.StartsWith("PH_LanternGlass"))
                    r.shadowCastingMode = ShadowCastingMode.Off;
            }

            // the camera's view direction from Blender (the island is framed from there)
            var forward = fbxCamera != null ? fbxCamera.transform.forward : Vector3.back;
            forward.y = 0f;
            forward = forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.back;
            var right = Vector3.Cross(Vector3.up, forward);

            // places from the marks
            var places = TownTool.New("Places", root.transform, Vector3.zero, layer);
            Transform Place(string name, string mark, float lift = 0f)
            {
                var t = TownTool.New(name, places.transform, Vector3.zero, layer).transform;
                t.position = MarkCentre(model, mark) + Vector3.up * lift;
                return t;
            }
            var start = Place("StartPoint", "Mark_StartPoint");
            var tapHere = Place("TapHere", "Mark_TapHere");
            var doorStand = Place("DoorStand", "Mark_DoorStand");
            var doorTarget = Place("DoorTarget", "Mark_Doorway");
            var outward = doorStand.position - doorTarget.position;
            outward.y = 0f;
            outward = outward.sqrMagnitude > 0.001f ? outward.normalized : -forward;
            doorStand.rotation = Quaternion.LookRotation(-outward); // facing the door

            // tap areas: the whole ground, and the door
            var taps = TownTool.New("Taps", root.transform, Vector3.zero, layer);
            var ground = ColliderCopy("TapGround", taps.transform, model, "Mark_TapArea", layer);
            var doorTap = TowerTap(taps.transform, doorTarget, outward, layer);

            // the walking area: a NavMeshSurface over a copy of the walk mark's mesh
            var walk = TownTool.New("IslandWalk", root.transform, Vector3.zero, layer);
            ColliderCopy("WalkMesh", walk.transform, model, "Mark_WalkArea", layer);
            var surface = walk.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.layerMask = 1 << layer;
            KeepOutOfThings(walk.transform, model.transform, layer);

            // the player (built as the town's)
            var solid = materials["DIO_Solid"];
            var playerModel = AssetDatabase.LoadAssetAtPath<GameObject>(TownTool.PlayerFbx);
            var playerGo = TownTool.BuildPlayer(root.transform, root.transform.InverseTransformPoint(start.position), playerModel, solid,
                townConfig, layer);
            playerGo.transform.rotation = Quaternion.LookRotation(Flat(tapHere.position - start.position, forward));
            var player = playerGo.GetComponent<TownPlayerView>();

            surface.BuildNavMesh();
            SaveNavMesh(surface);
            var reach = Reach(start.position, doorStand.position);
            report.Add("walking area: " + reach);

            // the green path (a copy of the town's) and the click ripples
            var townPath = (TownPathView)new SerializedObject(townInstaller).FindProperty("path").objectReferenceValue;
            TownPathView path = null;
            if (townPath != null)
            {
                var pathGo = Object.Instantiate(townPath.gameObject, root.transform);
                pathGo.name = "DoorPath";
                pathGo.transform.localPosition = Vector3.zero;
                path = pathGo.GetComponent<TownPathView>();
                path.Hide();
            }
            var ripples = BuildRipples(root.transform, layer);

            // the island's sun: a copy of the town's, warm and low from the side (golden hour); saved off
            Light sun = null;
            if (townSun != null)
            {
                sun = Object.Instantiate(townSun, root.transform);
                sun.name = "Sun";
                sun.color = new Color(1f, 0.79f, 0.58f);
                sun.intensity = Mathf.Max(1.1f, townSun.intensity);
                var from = (-right * 0.75f - forward * 0.35f + Vector3.up * 0.55f).normalized;
                sun.transform.rotation = Quaternion.LookRotation(-from, Vector3.up);
                sun.enabled = false;
            }

            // the wind
            var windGo = TownTool.New("Wind", root.transform, Vector3.zero, layer);
            var wind = windGo.AddComponent<AudioSource>();
            wind.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(WindClip);
            wind.loop = true;
            wind.playOnAwake = false;
            wind.volume = 0f;
            wind.spatialBlend = 0f;
            if (wind.clip == null) report.Add("warning: " + WindClip + " missing (make_wind_ambience.py)");

            // the sign's label
            var sign = SignLabel(root.transform, model, font, layer);
            report.Add(sign);

            // the follow shot, with the handheld wobble
            var shotGo = TownTool.New("Shot_SkyIsland", root.transform, Vector3.zero, layer);
            var shot = shotGo.AddComponent<CinemachineCamera>();
            shot.Priority = 0;
            shot.Follow = playerGo.transform;
            var lens = shot.Lens;
            lens.FieldOfView = tutorial.IslandFieldOfView;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 600f;
            shot.Lens = lens;
            var follow = shotGo.AddComponent<CinemachineFollow>();
            var offset = -forward * Mathf.Abs(tutorial.IslandCameraOffset.z) + Vector3.up * tutorial.IslandCameraOffset.y;
            var aim = forward * Mathf.Abs(tutorial.IslandAimOffset.z) + Vector3.up * tutorial.IslandAimOffset.y;
            SetConfigView(tutorial, offset, aim);
            follow.FollowOffset = offset;
            var tracker = follow.TrackerSettings;
            tracker.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            tracker.PositionDamping = Vector3.one * tutorial.IslandFollowDamping;
            follow.TrackerSettings = tracker;
            shotGo.transform.SetPositionAndRotation(playerGo.transform.position + offset, Quaternion.LookRotation((aim - offset).normalized));
            AddWobble(shot, noise, dioramaConfig);

            // life: DioramaMotion (sway, drift) and the view (rocks, water, door, sun, wind)
            var motion = root.AddComponent<DioramaMotion>();
            var parts = model.GetComponentsInChildren<Transform>(true);
            TownTool.Set(motion, "config", dioramaConfig);
            TownTool.SetArray(motion, "swaying", parts.Where(t => t.name.StartsWith("Sway_")).Cast<Object>().ToArray());
            TownTool.SetArray(motion, "drifting", parts.Where(t => t.name.StartsWith("Drift_")).Cast<Object>().ToArray());
            var view = root.AddComponent<SkyIslandView>();
            var door = parts.FirstOrDefault(t => t.name == "Hinge_Door");
            // the water flows in its own shader (Recreo/3D/Water) since 3 Dec 2026: nothing to drive from here
            view.EditorWire(start, tapHere, doorStand, doorTarget, doorTap, door, DoorSign(door, outward), sun, townSun, wind,
                parts.Where(t => t.name.StartsWith("Bob_")).ToArray());
            EditorUtility.SetDirty(view);
            var tris = model.GetComponentsInChildren<MeshFilter>(true).Where(f => f.sharedMesh != null && !f.name.StartsWith("Mark_"))
                .Sum(f => f.sharedMesh.triangles.Length / 3);
            report.Add($"island: door {(door != null ? "found" : "MISSING")}, {tris} triangles, " +
                       $"{parts.Count(t => t.name.StartsWith("Bob_"))} rocks, {parts.Count(t => t.name.StartsWith("Sway_"))} swaying");

            // ---- the screen
            var screenRoot = BuildScreen(scene, screens, townInstaller, report, out var card, out var group, out var overlay, out var anchor);
            if (screenRoot == null) return string.Join("; ", report);
            var installerGo = new GameObject("SkyIslandInstaller");
            installerGo.transform.SetParent(screenRoot.transform, false);
            var installer = installerGo.AddComponent<SkyIslandInstaller>();
            TownTool.Set(installer, "island", view);
            TownTool.Set(installer, "player", player);
            TownTool.Set(installer, "card", card);
            TownTool.Set(installer, "ui", group);
            TownTool.Set(installer, "overlay", overlay);
            TownTool.Set(installer, "pointerAnchor", anchor);
            TownTool.Set(installer, "islandCamera", rigCamera);
            TownTool.Set(installer, "config", tutorial);
            TownTool.Set(installer, "screens", screens);
            TownTool.Set(installer, "shot", shot);
            TownTool.Set(installer, "path", path);
            TownTool.Set(installer, "ripples", ripples);
            TownTool.Set(installer, "dioramas", dioramaConfig);
            var so = new SerializedObject(installer);
            so.FindProperty("tapMask").FindPropertyRelative("m_Bits").intValue = 1 << layer;
            so.ApplyModifiedPropertiesWithoutUndo();
            AddScreenEntry(screens, screenRoot, group, shot);
            screenRoot.SetActive(false);

            // ---- the town's camera wobbles too
            var townShot = (CinemachineCamera)new SerializedObject(townInstaller).FindProperty("shot").objectReferenceValue;
            if (townShot != null) AddWobble(townShot, noise, dioramaConfig);
            TownTool.Set(townInstaller, "dioramas", dioramaConfig);
            report.Add(townShot != null ? "town shot: handheld wobble added" : "warning: TownShot not found");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            report.Add("MainMenu saved");
            return string.Join("; ", report);
        }

        // ------------------------------------------------------------------ assets

        static Dictionary<string, Material> Materials()
        {
            if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/_Project/Art/Materials/Dioramas", "SkyIsland");
            var shader = Shader.Find("Recreo/3D/Diorama");
            var result = new Dictionary<string, Material>();
            Material Get(string name, System.Action<Material> firstTime)
            {
                var path = $"{MatFolder}/{name}.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null)
                {
                    m = new Material(shader) { name = name };
                    firstTime?.Invoke(m);
                    AssetDatabase.CreateAsset(m, path);
                }
                result[name] = m;
                return m;
            }
            Get("DIO_Solid", null);
            Get("DIO_Foliage", m => m.SetFloat("_Wind", 1f));
            // the grass blades are single sheets since 3 Dec 2026: drawn on both sides
            Get("DIO_Grass", m => { m.SetFloat("_Wind", 1f); m.SetFloat("_OutlineWidth", 0f); }).SetFloat("_Cull", (float)CullMode.Off);
            Get("DIO_Glow", m => m.SetFloat("_Emission", 2.5f));
            Get("DIO_Sky", m => { m.SetFloat("_Unlit", 1f); m.SetFloat("_OutlineWidth", 0f); });
            foreach (var pair in Pictures)
            {
                var texture = Picture(TexFolder + pair.Value);
                var m = Get(pair.Key, first =>
                {
                    // the grass top's edge has no ink (it would draw a dark ring round the lawn)
                    if (pair.Key == "SKY_Grass") first.SetFloat("_OutlineWidth", 0f);
                });
                m.SetTexture("_BaseMap", texture);
                SetBumps(m, NormalMaps.TryGetValue(pair.Key, out var bumps) ? bumps : null);
            }
            // the trail fades into the grass at its edges (vertex alpha) and casts no ink
            var trail = result["SKY_Trail"];
            Clear(trail);
            trail.renderQueue = 2600;   // after the opaque ground and grass, before the water
            foreach (var model in Models)
            {
                var m = Get(model.name, null);
                m.SetTexture("_BaseMap", Picture(TexFolder + model.picture));
                SetBumps(m, model.normals);
                m.SetFloat("_Wind", model.wind > 0f ? 1f : 0f);
                m.SetFloat("_WindStrength", model.wind);
                m.SetFloat("_Cull", (float)(model.twoSided ? CullMode.Off : CullMode.Back));
                m.SetFloat("_OutlineWidth", model.ink);
                // plants are shaded softly (less of the toon look), as the developer asked for semi-realistic
                if (model.wind > 0f)
                {
                    m.SetFloat("_CelSoftness", 0.2f);
                    m.SetFloat("_LitThreshold", 0.15f);
                    m.SetFloat("_ShadeThreshold", -0.35f);
                }
            }
            // the lanterns' glass: warm, half see-through and glowing (the candle behind it)
            var glass = Get("PH_LanternGlass", null);
            glass.SetTexture("_BaseMap", Picture(TexFolder + "wooden_lantern_01_glass_diff_1k.jpg"));
            Clear(glass);
            glass.SetColor("_BaseColor", new Color(1f, 0.74f, 0.42f, 0.62f));
            glass.SetFloat("_Emission", 1.6f);
            glass.SetFloat("_Cull", (float)CullMode.Off);
            // the pond: Recreo/3D/Water (ripples, sky reflection, glint, foam round its rim). Its stream and waterfall
            // (SKY_Water) were taken out on 3 Dec 2026 at the developer's request; the material is archived.
            var waterShader = Shader.Find("Recreo/3D/Water");
            var pond = Get("SKY_Pond", null);
            if (waterShader != null && pond.shader != waterShader) pond.shader = waterShader;
            pond.renderQueue = -1;   // the shader's (Transparent)
            pond.SetTexture("_FoamMap", Picture(StreakTexture));
            // a still pond: wide, gentle ripples (mostly a mirror of the sky) and only a thin light rim
            pond.SetFloat("_FlowSpeed", 0f);
            pond.SetFloat("_WaveScale", 0.5f);
            pond.SetFloat("_WaveStrength", 0.22f);
            pond.SetFloat("_WaveSpeed", 0.25f);
            pond.SetFloat("_EdgeFoam", 0.3f);
            pond.SetFloat("_FallFoam", 0f);
            pond.SetFloat("_Opacity", 0.88f);
            foreach (var m in result.Values)
            {
                m.SetColor("_HazeColor", Haze);
                m.SetFloat("_HazeStart", 45f);
                m.SetFloat("_HazeEnd", 170f);
                m.SetFloat("_HazeStrength", m.name == "DIO_Sky" ? 0.35f : 0.6f);
                EditorUtility.SetDirty(m);
            }
            AssetDatabase.SaveAssets();
            return result;
        }

        // A normal map on a Diorama material (or none): the texture imported as a normal map, the keyword set.
        static void SetBumps(Material m, string file)
        {
            var map = string.IsNullOrEmpty(file) ? null : NormalPicture(TexFolder + file);
            m.SetTexture("_BumpMap", map);
            if (map != null) m.EnableKeyword("_NORMALMAP");
            else m.DisableKeyword("_NORMALMAP");
        }

        static Texture2D NormalPicture(string path)
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                if (importer.textureType != TextureImporterType.NormalMap || importer.wrapMode != TextureWrapMode.Repeat ||
                    importer.maxTextureSize != 1024)
                {
                    importer.textureType = TextureImporterType.NormalMap;
                    importer.wrapMode = TextureWrapMode.Repeat;
                    importer.mipmapEnabled = true;
                    importer.maxTextureSize = 1024;
                    importer.anisoLevel = 4;
                    importer.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // See-through by vertex alpha (the trail's edges, the lanterns' glass), as the town's DIO_Clear.
        static void Clear(Material m)
        {
            m.SetFloat("_Clear", 1f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_OutlineWidth", 0f);
            m.SetShaderPassEnabled("ShadowCaster", false);
            m.renderQueue = 3000;
        }

        // A picture that repeats (the UVs from Blender run over several tiles), sRGB, with mipmaps.
        static Texture2D Picture(string path)
        {
            if (AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                var changed = importer.textureType != TextureImporterType.Default || importer.wrapMode != TextureWrapMode.Repeat ||
                              !importer.sRGBTexture || !importer.mipmapEnabled || importer.maxTextureSize != 1024;
                if (changed)
                {
                    importer.textureType = TextureImporterType.Default;
                    importer.wrapMode = TextureWrapMode.Repeat;
                    importer.sRGBTexture = true;
                    importer.mipmapEnabled = true;
                    importer.maxTextureSize = 1024;
                    importer.anisoLevel = 4;
                    importer.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static void Remap(Dictionary<string, Material> materials)
        {
            if (AssetImporter.GetAtPath(FbxPath) is not ModelImporter importer) return;
            importer.importCameras = true;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importBlendShapes = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            foreach (var pair in materials)
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key), pair.Value);
            importer.SaveAndReimport();
        }

        // A long ambience: compressed, streamed, mono.
        static void ImportWind()
        {
            if (AssetImporter.GetAtPath(WindClip) is not AudioImporter importer) return;
            importer.forceToMono = true;
            importer.loadInBackground = true;
            var s = importer.defaultSampleSettings;
            s.loadType = AudioClipLoadType.Streaming;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = 0.55f;
            importer.defaultSampleSettings = s;
            importer.SaveAndReimport();
        }

        // ------------------------------------------------------------------ the 3D parts

        static Vector3 Flat(Vector3 v, Vector3 fallback)
        {
            v.y = 0f;
            return v.sqrMagnitude > 0.001f ? v.normalized : fallback;
        }

        // The middle of a mark's mesh, in the world (a mark's origin is Blender's world origin, not the mark itself).
        static Vector3 MarkCentre(GameObject model, string mark)
        {
            var t = model.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == mark);
            var mesh = t != null && t.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null;
            if (mesh == null)
            {
                Debug.LogWarning("SkyIslandTool: " + mark + " not found in the FBX.");
                return model.transform.position;
            }
            return t.TransformPoint(mesh.bounds.center);
        }

        // A collider with the mark's mesh, at the mark's place (the mark stays as exported).
        static MeshCollider ColliderCopy(string name, Transform parent, GameObject model, string mark, int layer)
        {
            var t = model.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == mark);
            var go = TownTool.New(name, parent, Vector3.zero, layer);
            if (t == null || !t.TryGetComponent<MeshFilter>(out var f)) return null;
            go.transform.SetPositionAndRotation(t.position, t.rotation);
            go.transform.localScale = Vector3.Scale(t.lossyScale, new Vector3(1f / parent.lossyScale.x, 1f / parent.lossyScale.y, 1f / parent.lossyScale.z));
            var c = go.AddComponent<MeshCollider>();
            c.sharedMesh = f.sharedMesh;
            return c;
        }

        /// The whole tower is the tap area for its door (23 Dec 2026): a tap on its wall went through to the ground behind.
        static CapsuleCollider TowerTap(Transform taps, Transform doorTarget, Vector3 outward, int layer)
        {
            var go = TownTool.New("DoorTap", taps, Vector3.zero, layer);
            go.transform.position = doorTarget.position - outward * TowerRadius;
            var tap = go.AddComponent<CapsuleCollider>();
            tap.isTrigger = true;
            tap.radius = TowerRadius + 0.2f;
            tap.height = 9f;
            tap.center = Vector3.up * 2f;
            return tap;
        }

        const float TowerRadius = 2f;

        // What the player must not walk through: middle, size and turn, in Diorama_SkyIsland.blend's own frame.
        static readonly (string name, Vector2 at, Vector2 size, float turn)[] Things =
        {
            ("Tower", new Vector2(13.9f, 1.9f), new Vector2(4.1f, 4.1f), 30f),
            ("TowerDiagonal", new Vector2(13.9f, 1.9f), new Vector2(4.1f, 4.1f), 75f),
            ("TowerStep", new Vector2(12f, 0.8f), new Vector2(1.4f, 1.5f), 30f),
            ("TowerPots", new Vector2(12.4f, -0.65f), new Vector2(0.8f, 0.7f), 0f),
            ("Bench", new Vector2(10.96f, 1.99f), new Vector2(1.3f, 0.45f), -60f),
            ("Sign", new Vector2(8.3f, -1.95f), new Vector2(1.4f, 0.3f), -12f),
        };

        /// Cuts the tower, the bench and the sign out of the island's walking area, which was the bare ground: the player
        /// walked through them (23 Dec 2026, the developer: "player can enter the building like there's no collider").
        static void KeepOutOfThings(Transform walk, Transform model, int layer)
        {
            foreach (var (name, at, size, turn) in Things)
            {
                var old = walk.Find("KeepOut_" + name);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var go = TownTool.New("KeepOut_" + name, walk, Vector3.zero, layer);
                // Blender (x, y, z) is Unity (-x, z, -y) here, and its turns run the other way
                go.transform.SetPositionAndRotation(model.TransformPoint(new Vector3(-at.x, 0.8f, -at.y)), model.rotation * Quaternion.Euler(0f, -turn, 0f));
                var volume = go.AddComponent<NavMeshModifierVolume>();
                volume.center = Vector3.zero;
                volume.size = new Vector3(size.x, 3f, size.y);
                volume.area = NavMesh.GetAreaFromName("Not Walkable");
            }
        }

        /// The two fixes above on the island as it stands in the open MainMenu scene, without rebuilding it.
        [MenuItem("Recreo/Tools/Tutorial/Close the sky island's tower (MainMenu, open scene)")]
        static void CloseTowerMenu() => Debug.Log("Sky island: " + CloseTower());

        public static string CloseTower()
        {
            var view = Object.FindFirstObjectByType<SkyIslandView>(FindObjectsInactive.Include);
            var surface = view != null ? view.GetComponentInChildren<NavMeshSurface>(true) : null;
            var model = view != null ? view.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Mark_Doorway")?.parent : null;
            if (surface == null || model == null || view.DoorTap == null) return "open MainMenu first";
            var outward = view.DoorStand.position - view.DoorTarget.position;
            outward.y = 0f;
            var taps = view.DoorTap.transform.parent;
            Object.DestroyImmediate(view.DoorTap.gameObject);
            TownTool.Set(view, "doorTap", TowerTap(taps, view.DoorTarget, outward.normalized, surface.gameObject.layer));
            KeepOutOfThings(surface.transform, model, surface.gameObject.layer);
            surface.BuildNavMesh();
            SaveNavMesh(surface);
            EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
            EditorSceneManager.SaveScene(view.gameObject.scene);
            return "tower closed, " + Reach(view.StartPoint.position, view.DoorStand.position);
        }

        static void SaveNavMesh(NavMeshSurface surface)
        {
            if (surface.navMeshData == null) return;
            Directory.CreateDirectory(Path.GetDirectoryName(NavMeshPath));
            if (AssetDatabase.LoadAssetAtPath<NavMeshData>(NavMeshPath) != null) AssetDatabase.DeleteAsset(NavMeshPath);
            AssetDatabase.CreateAsset(surface.navMeshData, NavMeshPath);
            AssetDatabase.SaveAssets();
            surface.navMeshData = AssetDatabase.LoadAssetAtPath<NavMeshData>(NavMeshPath);
            surface.AddData();
            EditorUtility.SetDirty(surface);
        }

        // Whether the player can walk from the start across the bridge to the door.
        static string Reach(Vector3 from, Vector3 to)
        {
            if (!NavMesh.SamplePosition(from, out var a, 3f, NavMesh.AllAreas)) return "the start is off the walking area";
            if (!NavMesh.SamplePosition(to, out var b, 3f, NavMesh.AllAreas)) return "the door stand is off the walking area";
            var path = new NavMeshPath();
            NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, path);
            var length = 0f;
            for (var i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            return $"start → door {path.status} ({length:0.0} m)";
        }

        // The click ripples: copies of the town's ripple prefab (TapRippleTool), saved off.
        static TapRipplePool BuildRipples(Transform parent, int layer)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TapRippleTool.PrefabPath);
            if (prefab == null) return null;
            var poolGo = TownTool.New(TapRippleTool.PoolName, parent, Vector3.zero, layer);
            var views = new TapRippleView[TapRippleTool.PoolSize];
            for (var i = 0; i < views.Length; i++)
            {
                var copy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, poolGo.transform);
                copy.name = "Ripple_" + (i + 1);
                copy.transform.localPosition = Vector3.zero;
                copy.SetActive(false);
                views[i] = copy.GetComponent<TapRippleView>();
            }
            var pool = poolGo.AddComponent<TapRipplePool>();
            TownTool.SetArray(pool, "ripples", views.Cast<Object>().ToArray());
            return pool;
        }

        // The door swings into the tower: the turn (+1 or -1 round the world's up at the hinge) that moves it inwards.
        static float DoorSign(Transform door, Vector3 outward)
        {
            if (door == null || !door.TryGetComponent<Renderer>(out var r)) return 1f;
            var arm = r.bounds.center - door.position;
            var plus = Quaternion.AngleAxis(90f, Vector3.up) * arm;
            var minus = Quaternion.AngleAxis(-90f, Vector3.up) * arm;
            return Vector3.Dot(plus - arm, -outward) >= Vector3.Dot(minus - arm, -outward) ? 1f : -1f;
        }

        // The wooden sign's words (TextMeshPro on its board, localised): "Practice Tower".
        static string SignLabel(Transform root, GameObject model, TMP_FontAsset font, int layer)
        {
            var face = model.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == "Mark_SignFace");
            if (face == null || !face.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null) return "warning: no Mark_SignFace";
            var mesh = f.sharedMesh;
            var centre = face.TransformPoint(mesh.bounds.center);
            var normal = mesh.normals.Length > 0 ? face.TransformDirection(mesh.normals[0]).normalized : Vector3.back;
            var size = face.TransformVector(mesh.bounds.size);
            var width = Mathf.Max(Mathf.Abs(size.x), Mathf.Abs(size.z));
            var height = Mathf.Abs(size.y);
            var go = TownTool.New("SignLabel", root, Vector3.zero, layer);
            // TextMeshPro reads from its -z side: its forward goes into the board
            go.transform.SetPositionAndRotation(centre + normal * 0.012f, Quaternion.LookRotation(-normal, Vector3.up));
            var t = go.AddComponent<TextMeshPro>();
            // the font's own saved material: an outline set here would make a material copy in the scene
            if (font != null) { t.font = font; t.fontSharedMaterial = font.material; }
            t.rectTransform.sizeDelta = new Vector2(width * 0.86f, height * 0.7f);
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.2f;
            t.fontSizeMax = 2.4f;
            t.alignment = TextAlignmentOptions.Center;
            t.color = new Color32(0xfb, 0xf1, 0xe0, 0xff); // cream on the dark planks
            t.text = "Menara Latihan";
            var lt = go.AddComponent<LocalizedText>();
            var so = new SerializedObject(lt);
            so.FindProperty("key").stringValue = TextKeys.IslandSign;
            so.ApplyModifiedPropertiesWithoutUndo();
            return $"sign label {width:0.00} × {height:0.00} m";
        }

        static void AddWobble(CinemachineCamera shot, NoiseSettings profile, DioramaConfig config)
        {
            if (shot == null || profile == null) return;
            if (!shot.TryGetComponent<CinemachineBasicMultiChannelPerlin>(out var noise))
                noise = shot.gameObject.AddComponent<CinemachineBasicMultiChannelPerlin>();
            noise.NoiseProfile = profile;
            noise.AmplitudeGain = config.HandheldCamera ? config.HandheldAmplitude : 0f;
            noise.FrequencyGain = config.HandheldCamera ? config.HandheldFrequency : 0f;
            EditorUtility.SetDirty(noise);
        }

        static void SetConfigView(TutorialConfig config, Vector3 offset, Vector3 aim)
        {
            var so = new SerializedObject(config);
            so.FindProperty("islandCameraOffset").vector3Value = offset;
            so.FindProperty("islandAimOffset").vector3Value = aim;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(config);
        }

        // ------------------------------------------------------------------ the screen

        static GameObject BuildScreen(UnityEngine.SceneManagement.Scene scene, MenuScreens screens, TownInstaller townInstaller,
            List<string> report, out TownHudView card, out CanvasGroup group, out TutorialOverlayView overlay, out RectTransform anchor)
        {
            card = null;
            group = null;
            overlay = null;
            anchor = null;
            var townHud = (TownHudView)new SerializedObject(townInstaller).FindProperty("hud").objectReferenceValue;
            if (townHud == null) { report.Add("the town's canvas (TownHudView) not found"); return null; }
            var townScreen = townInstaller.transform.parent;
            var parent = townScreen != null ? townScreen.parent : screens.transform;

            var oldScreen = parent.Find(ScreenName);
            if (oldScreen != null) Object.DestroyImmediate(oldScreen.gameObject);
            var screenRoot = new GameObject(ScreenName);
            screenRoot.transform.SetParent(parent, false);
            if (townScreen != null) screenRoot.transform.SetSiblingIndex(townScreen.GetSiblingIndex() + 1);

            // the canvas: the town's, without its stars, hint and Back (the bubble and Skip take their place)
            var canvasGo = Object.Instantiate(townHud.gameObject, screenRoot.transform);
            canvasGo.name = "IslandCanvas";
            canvasGo.SetActive(true);
            foreach (var name in new[] { "StarPlate", "HintChip", "BackButton" })
            {
                var t = canvasGo.transform.Find(name);
                if (t != null) Object.DestroyImmediate(t.gameObject);
            }
            card = canvasGo.GetComponent<TownHudView>();
            var cso = new SerializedObject(card);
            foreach (var field in new[] { "backButton", "hint", "starTotal" }) cso.FindProperty(field).objectReferenceValue = null;
            cso.ApplyModifiedPropertiesWithoutUndo();
            group = canvasGo.GetComponent<CanvasGroup>();

            // the tutorial's bubble, Skip and pointer: copied from the practice room's overlay in the Gameplay scene
            var gameplay = EditorSceneManager.OpenScene(GameplayScene, OpenSceneMode.Additive);
            try
            {
                var source = gameplay.GetRootGameObjects().FirstOrDefault(r => r.name == "GameplayCanvas")?.transform.Find("Tutorial");
                var sourceView = source != null ? source.GetComponent<TutorialOverlayView>() : null;
                if (sourceView == null) report.Add("GameplayCanvas/Tutorial (TutorialOverlayView) not found in Gameplay");
                else
                {
                    var copy = Object.Instantiate(source.gameObject);
                    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(copy, scene);
                    copy.transform.SetParent(canvasGo.transform, false);
                    copy.name = "Tutorial";
                    copy.SetActive(true);
                    var spotCard = canvasGo.transform.Find("SpotCard");
                    if (spotCard != null) copy.transform.SetSiblingIndex(spotCard.GetSiblingIndex()); // the card draws on top
                    overlay = copy.GetComponent<TutorialOverlayView>();
                    report.Add(TutorialTool.BuildSkip(overlay, TutorialTool.SkipInCorner)); // D90: hold to skip, top left corner
                    if (overlay.DoorButtonRect != null) overlay.DoorButtonRect.gameObject.SetActive(false);
                    if (overlay.DoorLabel != null) overlay.DoorLabel.gameObject.SetActive(false);
                    var anchorGo = new GameObject("PointerAnchor", typeof(RectTransform));
                    anchor = (RectTransform)anchorGo.transform;
                    anchor.SetParent(copy.transform, false);
                    anchor.anchorMin = anchor.anchorMax = new Vector2(0.5f, 0.5f);
                    anchor.sizeDelta = new Vector2(8f, 8f);
                    anchor.anchoredPosition = Vector2.zero;
                    anchorGo.layer = copy.layer;
                }
            }
            finally
            {
                EditorSceneManager.CloseScene(gameplay, true);
            }
            report.Add(overlay != null ? "screen: card, bubble, Skip and pointer" : "screen without the bubble");
            return screenRoot;
        }

        static void AddScreenEntry(MenuScreens screens, GameObject root, CanvasGroup ui, CinemachineCamera shot)
        {
            var so = new SerializedObject(screens);
            var list = so.FindProperty("screens");
            for (var i = list.arraySize - 1; i >= 0; i--)
                if (list.GetArrayElementAtIndex(i).FindPropertyRelative("id").intValue == (int)MenuScreen.SkyIsland)
                    list.DeleteArrayElementAtIndex(i);
            list.arraySize++;
            var e = list.GetArrayElementAtIndex(list.arraySize - 1);
            e.FindPropertyRelative("id").intValue = (int)MenuScreen.SkyIsland;
            e.FindPropertyRelative("root").objectReferenceValue = root;
            e.FindPropertyRelative("ui").objectReferenceValue = ui;
            e.FindPropertyRelative("shot").objectReferenceValue = shot;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
