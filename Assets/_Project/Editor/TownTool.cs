using System.IO;
using System.Linq;
using Recreo.Common;
using Recreo.Data;
using Recreo.MainMenu;
using Recreo.Town;
using TMPro;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// Builds the walkable town (28 Nov 2026) into the open MainMenu scene as saved objects, so it can be seen and edited
    /// in Edit Mode: under the menu town's rig (Dioramas/Diorama_Menu/Town) the player, the four spots (litter pile,
    /// signpost, stand point, tap areas), the walking area (NavMeshSurface, baked and saved), the tap floor and the
    /// town's camera shot; under MenuScreens a Screen_Town with its canvas (Back, hint, star total, spot card) and
    /// installer. Running it again rebuilds those objects. Recreo → Tools → Town → Build town in MainMenu (open scene).
    public static class TownTool
    {
        const string PropsFbx = "Assets/_Project/Art/Models/Town/Props_Town.fbx";
        internal const string PlayerFbx = "Assets/_Project/Art/Models/Characters/Player.fbx";
        const string PlayerPaint = "Assets/_Project/Art/Models/Characters/Player.png";
        const string MatDir = "Assets/_Project/Art/Materials/Dioramas/Menu/";
        const string ConfigPath = "Assets/_Project/Data/Config/TownConfig.asset";
        const string NavMeshPath = "Assets/_Project/Scenes/MainMenu/NavMesh_Town.asset";
        const string FontPath = UiKitTool.ButtonFont;   // Permanent Marker since D97 (was Archivo ExtraBold)

        struct SpotDef
        {
            public string name, mess, key;
            public int level;
            public Vector3 pos;      // local to the town rig (metres; the street runs along x, the camera looks along -z)
            public float yaw;
        }

        // y: the floor under the spot's middle (28 Nov 2026; it was 0.2 everywhere, so piles floated on the near pavement
        // and sank into the far one); BlenderSource/Town/spot_ground.json, from which the piles are built, has the same.
        static readonly SpotDef[] Spots =
        {
            // D91 (9 Dec 2026): no signposts any more; each spot's name is on a chip on the town screen (TownChipTool)
            new() { name = "Spot_Campus", mess = "Mess_Campus", key = TextKeys.TownSpotCampus, level = 1, pos = new Vector3(-11f, 0.185f, 8f), yaw = 20f },
            new() { name = "Spot_Kitchen", mess = "Mess_Kitchen", key = TextKeys.TownSpotKitchen, level = 2, pos = new Vector3(4.5f, 0.22f, -5.6f), yaw = 160f },
            new() { name = "Spot_GotongRoyong", mess = "Mess_GotongRoyong", key = TextKeys.TownSpotGotongRoyong, level = 3, pos = new Vector3(11f, 0.185f, 9f), yaw = 250f },
            // 30 Nov 2026 (Iteration 56, the developer: "Put the landmark cage near the ref edge kerb", the spot with it):
            // at the hedge kerb (z 13) beside the recycling cage (Landmark_Cage, x -1.45 to 1.3, z 10.95 to 12.8). The
            // camera sits on the player's -x side (TownConfig camera offset x -4) and the cage on the spot's +x side, so
            // the cage never stands between the camera and the pile. Before: in front of the four grouped bins at
            // (-2.2, 0.18, 6.9). Keep in step with BlenderSource/Town/sample_spot_ground.py (SPOTS) and
            // build_town_walk.py (recycling_cage).
            new() { name = "Spot_Challenge", mess = "Mess_Challenge", key = TextKeys.TownSpotChallenge, level = 0, pos = new Vector3(-3.9f, 0.18f, 9.9f), yaw = 300f },
        };

        [MenuItem("Recreo/Tools/Town/Build town in MainMenu (open scene)")]
        public static void BuildFromMenu() => Debug.Log(Build());

        public static string Build()
        {
            var rig = GameObject.Find("Dioramas/Diorama_Menu");
            var screensComp = Object.FindFirstObjectByType<MenuScreens>(FindObjectsInactive.Include);
            if (rig == null || screensComp == null) return "Open the MainMenu scene first (Dioramas/Diorama_Menu or MenuScreens missing).";
            // This first build (28 Nov 2026) copied the main menu's mode card for the spot card. D93 (10 Dec 2026) removed
            // the mode card, and the town has been built on since (D78-D92), so stop before anything is destroyed.
            if (screensComp.transform.Find("Screen_MainMenu/MainMenuCanvas/ModePanel") == null)
                return "Not run: this first-build tool copies the main menu's mode card, which D93 removed (10 Dec 2026). "
                       + "The town is built; use the later Town tools to change it.";
            var layer = LayerMask.NameToLayer("Diorama3D");
            if (layer < 0) return "Layer Diorama3D missing.";

            var solid = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Solid.mat");
            var leaves = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Leaves.mat");
            var clear = ClearMaterial(solid);
            var config = Config();
            var props = AssetDatabase.LoadAssetAtPath<GameObject>(PropsFbx);
            var playerModel = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerFbx);
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (solid == null || props == null || playerModel == null) return "Missing DIO_Solid, Props_Town.fbx or Player.fbx.";

            // ---- the 3D side, under the town rig
            var old = rig.transform.Find("Town");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var town = New("Town", rig.transform, Vector3.zero, layer);

            var start = New("StartPoint", town.transform, new Vector3(3f, 0.2f, 10.5f), layer);
            var player = BuildPlayer(town.transform, start.transform.localPosition, playerModel, solid, config, layer);

            var spotsRoot = New("Spots", town.transform, Vector3.zero, layer);
            var spotViews = Spots.Select(d => BuildSpot(spotsRoot.transform, d, props, solid, clear, leaves, layer)).ToArray();

            var floor = New("TapFloor", town.transform, Vector3.zero, layer);
            var box = floor.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 0.15f, 3f);
            box.size = new Vector3(40f, 0.1f, 22f);

            var walk = New("TownWalk", town.transform, Vector3.zero, layer);
            var surface = walk.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Volume;
            surface.center = new Vector3(0f, 1f, 3f);
            surface.size = new Vector3(40f, 4f, 22f);
            surface.layerMask = 1 << layer;
            surface.useGeometry = NavMeshCollectGeometry.RenderMeshes;
            surface.BuildNavMesh();
            SaveNavMesh(surface);

            var shotGo = New("TownShot", town.transform, Vector3.zero, layer);
            var shot = shotGo.AddComponent<CinemachineCamera>();
            shot.Priority = 0;
            shot.Follow = player.transform;
            var lens = shot.Lens;
            lens.FieldOfView = config.FieldOfView;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 600f;
            shot.Lens = lens;
            var follow = shotGo.AddComponent<CinemachineFollow>();
            follow.FollowOffset = config.CameraOffset;
            var tracker = follow.TrackerSettings;
            tracker.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            tracker.PositionDamping = Vector3.one * config.FollowDamping;
            follow.TrackerSettings = tracker;
            shotGo.transform.position = player.transform.position + config.CameraOffset;
            shotGo.transform.rotation = Quaternion.LookRotation(-config.CameraOffset.normalized, Vector3.up);

            // ---- the interface, a screen of MenuScreens
            var screenRoot = BuildScreen(screensComp, font, out var hud, out var canvasGroup);
            var installerGo = new GameObject("TownInstaller");
            installerGo.transform.SetParent(screenRoot.transform, false);
            var installer = installerGo.AddComponent<TownInstaller>();
            var cam = GetRigCamera(rig);
            Set(installer, "hud", hud);
            Set(installer, "ui", canvasGroup);
            Set(installer, "player", player.GetComponent<TownPlayerView>());
            SetArray(installer, "spots", spotViews);
            Set(installer, "startPoint", start.transform);
            Set(installer, "townCamera", cam);
            Set(installer, "config", config);
            Set(installer, "screens", screensComp);
            Set(installer, "shot", shot);
            var so = new SerializedObject(installer);
            so.FindProperty("tapMask").FindPropertyRelative("m_Bits").intValue = 1 << layer;
            so.ApplyModifiedPropertiesWithoutUndo();

            AddScreenEntry(screensComp, screenRoot, canvasGroup, shot);
            var menuInstaller = Object.FindFirstObjectByType<MainMenuInstaller>(FindObjectsInactive.Include);
            if (menuInstaller != null)
                Set(menuInstaller, "dioramas", AssetDatabase.LoadAssetAtPath<DioramaConfig>("Assets/_Project/Data/Config/DioramaConfig.asset"));
            screenRoot.SetActive(false);
            AddFindingAids(false);   // the path, the hint chip (Iteration 51)
            PlaceWalkModels(false);  // the row's ends, the back edge, the locked spots' tape; rebakes the walking area
            TownChipTool.Build(false); // D91: the spots' name chips on the town screen (and their anchors)

            var scene = rig.scene;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            var tris = NavMesh.CalculateTriangulation();
            return $"Town built: {spotViews.Length} spots, player, NavMesh with {tris.indices.Length / 3} triangles, Screen_Town; scene saved.";
        }

        // ------------------------------------------------------------------ the 3D parts
        internal static GameObject BuildPlayer(Transform parent, Vector3 at, GameObject model, Material solid, TownConfig config, int layer)
        {
            var go = New("Player", parent, at, layer);
            var agent = go.AddComponent<NavMeshAgent>();
            agent.radius = 0.3f;
            agent.height = 1.6f;
            agent.baseOffset = 0f;
            agent.speed = config.WalkSpeed;
            agent.stoppingDistance = 0.05f;
            agent.autoBraking = true;
            var view = go.AddComponent<TownPlayerView>();
            Set(view, "agent", agent);
            var ignore = go.AddComponent<NavMeshModifier>();
            ignore.ignoreFromBuild = true;

            go.AddComponent<CharacterWalkMotion>();
            DressPlayer(go, model, solid, layer);
            return go;
        }

        /// Puts the figure (Player.fbx) into both players of the open MainMenu scene, the town's and the sky island's,
        /// without rebuilding anything else (D121). Run it after build_player.py. Saves the scene.
        [MenuItem("Recreo/Tools/Town/Refresh the player figure (MainMenu scene)")]
        static void RefreshPlayerMenu() => Debug.Log("Player figure: " + RefreshPlayer());

        public static string RefreshPlayer()
        {
            var players = Object.FindObjectsByType<TownPlayerView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (players.Length == 0) return "open MainMenu first";
            var importer = (ModelImporter)AssetImporter.GetAtPath(PlayerFbx);
            CatTool.ImportClips(importer);
            importer.importTangents = ModelImporterTangents.None; // no normal map
            importer.SaveAndReimport();
            var paint = (TextureImporter)AssetImporter.GetAtPath(PlayerPaint);
            paint.maxTextureSize = 1024;
            paint.SaveAndReimport();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerFbx);
            foreach (var player in players)
            {
                var island = player.GetComponentInParent<Recreo.Tutorial.SkyIslandView>(true) != null;
                var solid = AssetDatabase.LoadAssetAtPath<Material>(island ? MatDir.Replace("Menu", "SkyIsland") + "DIO_Solid.mat" : MatDir + "DIO_Solid.mat");
                DressPlayer(player.gameObject, model, solid, player.gameObject.layer);
            }
            AssetDatabase.SaveAssets();
            var scene = players[0].gameObject.scene;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            return $"{players.Length} dressed";
        }

        // The figure under a player, its walk, and its paint: a copy of the place's DIO_Solid (same light and haze) with the
        // painted sheet, saved beside it as DIO_Player.
        static void DressPlayer(GameObject player, GameObject model, Material solid, int layer)
        {
            var old = player.transform.Find("Model");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var path = AssetDatabase.GetAssetPath(solid).Replace("DIO_Solid", "DIO_Player");
            var paint = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (paint == null) AssetDatabase.CreateAsset(paint = new Material(solid), path);
            paint.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(PlayerPaint));

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model, player.transform);
            inst.name = "Model";
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * inst.transform.localRotation; // modelled facing sideways
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterials = Enumerable.Repeat(paint, r.sharedMaterials.Length).ToArray(); // his face is a part of its own
                if (r.name == "Player_Hair") r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // it broke up into streaks on the cheeks
            }
            SetLayer(inst, layer);
            var clips = inst.GetComponent<Animation>();
            clips.playAutomatically = false;
            clips.GetClip("Stand").SampleAnimation(inst, 0f); // the pose saved in the scene
            var walk = player.GetComponent<CharacterWalkMotion>();
            Set(walk, "agent", player.GetComponent<NavMeshAgent>());
            Set(walk, "clips", clips);
            Set(player.GetComponent<TownPlayerView>(), "motion", walk);
        }

        static TownSpotView BuildSpot(Transform parent, SpotDef d, GameObject props, Material solid, Material clear, Material leaves,
            int layer)
        {
            var root = New(d.name, parent, d.pos, layer);
            var mess = CopyPart(props, d.mess, root.transform, solid, clear, leaves, layer);
            mess.name = "Mess";
            mess.transform.localPosition = Vector3.zero;
            mess.transform.localRotation = Quaternion.Euler(0f, d.yaw, 0f) * mess.transform.localRotation;
            // D91 (9 Dec 2026): no signpost (Props_Town.fbx still has Spot_Sign); the name is on a chip (TownChipTool)
            var stand = New("StandPoint", root.transform, new Vector3(0f, 0f, 2f), layer);

            var view = root.AddComponent<TownSpotView>();
            var so = new SerializedObject(view);
            so.FindProperty("levelNumber").intValue = d.level;
            so.FindProperty("nameKey").stringValue = d.key;
            so.ApplyModifiedPropertiesWithoutUndo();
            Set(view, "standPoint", stand.transform);
            Set(view, "mess", mess);
            // the tap area round the pile (Iteration 65: one tall box caught taps on the paving behind the
            // pile; the sign's board and pole had areas too until D91)
            TownTapAreaTool.Fit(view);
            KeepPileOffTheWalk(view);
            return view;
        }

        /// The litter pile is not part of the baked walking area: baked in, its top stayed as an invisible step once the
        /// spot was clean and the pile gone (23 Dec 2026, the developer: "he suddenly went up like there's a stair").
        /// While the pile shows, an obstacle under it cuts it out of the area instead, so the player walks round it.
        static void KeepPileOffTheWalk(TownSpotView view)
        {
            var mess = new SerializedObject(view).FindProperty("mess").objectReferenceValue as GameObject;
            if (mess == null || view.TapArea is not MeshCollider area) return;
            Comp<NavMeshModifier>(mess).ignoreFromBuild = true;   // its children (the rubbish bits) too

            var old = mess.transform.Find("PileObstacle");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = New("PileObstacle", view.transform, Vector3.zero, view.gameObject.layer);
            var pile = area.bounds;                               // the heap itself, without the loose bits round it
            go.transform.position = pile.center;
            go.transform.SetParent(mess.transform, true);         // on and off with the pile (TownSpotView hides Mess)
            var obstacle = go.AddComponent<NavMeshObstacle>();
            obstacle.shape = NavMeshObstacleShape.Capsule;
            obstacle.center = Vector3.zero;
            obstacle.radius = (pile.extents.x + pile.extents.z) / 2f;
            obstacle.height = 2f;
            obstacle.carving = true;
        }

        /// The seat on the menu town's bench (D126): Park_Bench in Diorama_Menu.blend, x 3.65 to 5.35, z 2.87 to 3.48. The
        /// feet go 0.4 m in front of its middle and 0.44 m from its armrest, as in the sitting clips (build_player.py, SEAT and ARMS).
        static void PlaceSeat(Transform town, int layer)
        {
            var old = town.Find("BenchSeat");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var go = New("BenchSeat", town, Vector3.zero, layer);
            go.transform.localPosition = new Vector3(4.85f, 0.18f, 3.6f);  // faces +z, as the bench does
            var area = go.AddComponent<BoxCollider>();
            area.isTrigger = true;
            area.center = new Vector3(-0.35f, 0.5f, -0.4f);
            area.size = new Vector3(1.8f, 1f, 0.75f);
            var seat = go.AddComponent<TownSeatView>();
            Set(seat, "tapArea", area);
            var installer = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (installer != null) Set(installer, "seat", seat);
        }

        static GameObject CopyPart(GameObject fbx, string child, Transform parent, Material solid, Material clear, Material leaves, int layer)
        {
            var src = fbx.transform.Find(child);
            var go = new GameObject(child);
            go.transform.SetParent(parent, false);
            go.layer = layer;
            if (src == null) return go;
            go.transform.localRotation = src.localRotation;
            go.transform.localScale = src.localScale;
            go.AddComponent<MeshFilter>().sharedMesh = src.GetComponent<MeshFilter>().sharedMesh;
            var r = go.AddComponent<MeshRenderer>();
            var names = src.GetComponent<MeshRenderer>().sharedMaterials.Select(m => m != null ? m.name : "").ToArray();
            r.sharedMaterials = names.Select(n => n.Contains("Clear") ? clear : n.Contains("Leaves") ? leaves : solid).ToArray();
            return go;
        }

        static GameObject BuildScreen(MenuScreens screens, TMP_FontAsset font, out TownHudView hud, out CanvasGroup group)
        {
            var oldScreen = screens.transform.Find("Screen_Town");
            if (oldScreen != null) Object.DestroyImmediate(oldScreen.gameObject);
            var settings = screens.transform.Find("Screen_Settings");
            var settingsCanvas = settings.Find("SettingsCanvas");
            var root = new GameObject("Screen_Town");
            root.transform.SetParent(screens.transform, false);
            var canvas = Object.Instantiate(settingsCanvas.gameObject, root.transform);
            canvas.name = "TownCanvas";
            canvas.SetActive(true);
            Object.DestroyImmediate(canvas.GetComponent<Recreo.Settings.SettingsView>());
            var keep = new[] { "BackButton", "TitlePlate", "LanguageLabel" };
            foreach (Transform c in canvas.transform.Cast<Transform>().ToArray())
                if (!keep.Contains(c.name)) Object.DestroyImmediate(c.gameObject);
            foreach (var lt in canvas.GetComponentsInChildren<LocalizedText>(true)) Object.DestroyImmediate(lt);

            var hint = canvas.transform.Find("LanguageLabel").GetComponent<RectTransform>();
            hint.name = "Hint";
            hint.anchorMin = hint.anchorMax = new Vector2(0.5f, 0f);
            hint.pivot = new Vector2(0.5f, 0f);
            hint.anchoredPosition = new Vector2(0f, 40f);
            hint.sizeDelta = new Vector2(1400f, 70f);

            var plate = canvas.transform.Find("TitlePlate");
            plate.name = "StarPlate";
            var stars = plate.GetComponentInChildren<TMP_Text>(true);

            // the spot card: a copy of the main menu's mode card (title, a big button and the close button)
            var modePanel = screens.transform.Find("Screen_MainMenu/MainMenuCanvas/ModePanel");
            var cardPanel = Object.Instantiate(modePanel.gameObject, canvas.transform);
            cardPanel.name = "SpotCard";
            foreach (var lt in cardPanel.GetComponentsInChildren<LocalizedText>(true)) Object.DestroyImmediate(lt);
            var buttons = cardPanel.GetComponentsInChildren<Button>(true);
            var close = buttons.FirstOrDefault(b => b.name.Contains("Close"));
            var enter = buttons.FirstOrDefault(b => b.name.Contains("Journey"));
            foreach (var b in buttons)
                if (b != close && b != enter) Object.DestroyImmediate(b.gameObject);
            var card = cardPanel.transform.Find("Card") as RectTransform;
            if (card != null) card.sizeDelta = new Vector2(980f, 560f);
            var texts = cardPanel.GetComponentsInChildren<TMP_Text>(true).Where(t => enter == null || !t.transform.IsChildOf(enter.transform)).ToArray();
            var title = texts.FirstOrDefault();
            // The body text sits in the card itself, under the title plate (the plate lines its children up in a row,
            // so a second text inside it ends up beside the title: the bug the developer saw on 28 Nov 2026).
            var cardRect = cardPanel.transform.Find("Card") as RectTransform;
            var bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(cardRect != null ? cardRect : cardPanel.transform, false);
            var body = bodyGo.AddComponent<TextMeshProUGUI>();
            var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitTool.BodyFont);   // Patrick Hand since D96
            if (bodyFont != null) body.font = bodyFont;
            body.fontSize = UiKitTool.BodySize(38f);
            body.lineSpacing = UiKitTool.BodyLineSpacing;
            body.color = new Color32(0x2f, 0x2a, 0x24, 0xff);
            body.alignment = TextAlignmentOptions.Center;
            body.textWrappingMode = TextWrappingModes.Normal;
            body.raycastTarget = false;
            var br = body.rectTransform;
            br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.5f);
            br.anchoredPosition = new Vector2(0f, 20f);
            br.sizeDelta = new Vector2(860f, 220f);
            TMP_Text enterLabel = null;
            if (enter != null)
            {
                enter.name = "EnterButton";
                var er = enter.GetComponent<RectTransform>();
                er.anchoredPosition = new Vector2(0f, -170f);
                er.sizeDelta = new Vector2(520f, 130f);
                var labels = enter.GetComponentsInChildren<TMP_Text>(true);
                enterLabel = labels.FirstOrDefault();
                foreach (var extra in labels.Skip(1)) Object.DestroyImmediate(extra.gameObject);
                if (enterLabel != null)
                {
                    // the mode card's label was pinned near the top of a taller, two-line button: fill and centre it
                    var lr = enterLabel.rectTransform;
                    lr.anchorMin = Vector2.zero;
                    lr.anchorMax = Vector2.one;
                    lr.pivot = new Vector2(0.5f, 0.5f);
                    lr.offsetMin = new Vector2(16f, 6f);
                    lr.offsetMax = new Vector2(-16f, -6f);
                    enterLabel.alignment = TextAlignmentOptions.Center;
                }
            }
            cardPanel.SetActive(false);

            hud = canvas.AddComponent<TownHudView>();
            Set(hud, "backButton", canvas.transform.Find("BackButton").GetComponent<Button>());
            Set(hud, "hint", hint.GetComponent<TMP_Text>());
            Set(hud, "starTotal", stars);
            Set(hud, "card", cardPanel);
            Set(hud, "cardTitle", title);
            Set(hud, "cardBody", body);
            Set(hud, "enterButton", enter);
            Set(hud, "enterLabel", enterLabel);
            Set(hud, "closeButton", close);
            group = canvas.GetComponent<CanvasGroup>();
            return root;
        }

        static void AddScreenEntry(MenuScreens screens, GameObject root, CanvasGroup ui, CinemachineCamera shot)
        {
            var so = new SerializedObject(screens);
            var list = so.FindProperty("screens");
            for (var i = list.arraySize - 1; i >= 0; i--)
                if (list.GetArrayElementAtIndex(i).FindPropertyRelative("id").enumValueIndex == (int)MenuScreen.Town)
                    list.DeleteArrayElementAtIndex(i);
            list.arraySize++;
            var e = list.GetArrayElementAtIndex(list.arraySize - 1);
            e.FindPropertyRelative("id").enumValueIndex = (int)MenuScreen.Town;
            e.FindPropertyRelative("root").objectReferenceValue = root;
            e.FindPropertyRelative("ui").objectReferenceValue = ui;
            e.FindPropertyRelative("shot").objectReferenceValue = shot;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ------------------------------------------------------------------ finding aids (Iteration 51, 28 Nov 2026)
        const string RingMeshPath = "Assets/_Project/Art/Models/Town/Mesh_SpotRing.asset";
        const string DotTexturePath = "Assets/_Project/Art/Models/Town/TOWN_PathDot.png";
        const string TownMatDir = "Assets/_Project/Art/Materials/Town/";
        [MenuItem("Recreo/Tools/Town/Add finding aids (path, hint chip)")]
        public static void AddFindingAidsFromMenu() => Debug.Log(AddFindingAids(true));

        /// Adds (or updates, safe to run again) what makes the spots easy to find from the walking camera: the dotted
        /// path to the next spot (the ring round each spot was removed on 28 Nov 2026, its "!" on 22 Dec 2026)
        /// (Town/NextPath, wired into TownInstaller). Until D91 (9 Dec 2026) it also enlarged each signpost and saved its
        /// Malay name; the signs are gone and the names are on the town screen's chips (TownChipTool).
        public static string AddFindingAids(bool save)
        {
            var town = GameObject.Find("Dioramas/Diorama_Menu/Town");
            if (town == null) return "Open the MainMenu scene first (Dioramas/Diorama_Menu/Town missing).";
            var layer = LayerMask.NameToLayer("Diorama3D");
            var dots = AssetDatabase.LoadAssetAtPath<Texture2D>(DotTexturePath);
            var dotMat = UnlitMaterial("TOWN_PathDots", dots, new Color(0.22f, 0.72f, 0.40f, 1f));   // the ring's green, a shade darker

            var spots = town.GetComponentsInChildren<TownSpotView>(true);
            foreach (var view in spots)
            {
                // no ring round the spot any more (28 Nov 2026, the developer: "Remove the green circle thing around
                // the litter, it look ugly"); any left from before is removed
                RemoveRing(view);

                // no green "!" over it either (22 Dec 2026, the developer: "it doesn't serve any purpose now")
                var marker = view.transform.Find("Marker");
                if (marker != null) Object.DestroyImmediate(marker.gameObject);
            }

            var pathGo = Child(town.transform, "NextPath", layer);
            pathGo.transform.localPosition = Vector3.zero;
            pathGo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);   // TransformZ alignment: the line lies flat, facing up
            var line = Comp<LineRenderer>(pathGo);
            line.useWorldSpace = true;
            line.alignment = LineAlignment.TransformZ;
            line.textureMode = LineTextureMode.Tile;
            line.widthMultiplier = 0.42f;
            line.textureScale = new Vector2(1.2f, 1f);
            line.numCornerVertices = 3;
            line.numCapVertices = 0;
            line.sharedMaterial = dotMat;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.positionCount = 0;
            line.enabled = false;
            if (pathGo.GetComponent<NavMeshModifier>() == null) pathGo.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            var pathView = Comp<TownPathView>(pathGo);
            Set(pathView, "line", line);
            var installer = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (installer != null) Set(installer, "path", pathView);
            // the fog that closes the world's border while the town screen is open
            var fog = Comp<TownBorderFog>(town);
            if (installer != null) Set(installer, "borderFog", fog);

            // the hint on a kraft card chip (like the HUD's labels), so it reads over the hedge at the bottom
            var hud = Object.FindFirstObjectByType<TownHudView>(FindObjectsInactive.Include);
            var hint = hud != null ? hud.transform.Find("Hint") as RectTransform : null;
            var card = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/Px_Card.png");
            if (hint != null)
            {
                var chip = new GameObject("HintChip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image),
                    typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
                chip.layer = hint.gameObject.layer;
                var rt = (RectTransform)chip.transform;
                rt.SetParent(hint.parent, false);
                rt.SetSiblingIndex(hint.GetSiblingIndex());
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(0f, 34f);
                var image = chip.GetComponent<Image>();
                image.sprite = card;
                image.type = Image.Type.Tiled;
                image.pixelsPerUnitMultiplier = 1f;
                image.raycastTarget = false;
                var layout = chip.GetComponent<HorizontalLayoutGroup>();
                layout.padding = new RectOffset(34, 34, 12, 14);
                layout.childAlignment = TextAnchor.MiddleCenter;
                layout.childControlWidth = layout.childControlHeight = true;
                layout.childForceExpandWidth = layout.childForceExpandHeight = false;
                var fit = chip.GetComponent<ContentSizeFitter>();
                fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                hint.SetParent(rt, false);
                if (hint.TryGetComponent<TMP_Text>(out var hintText))
                {
                    hintText.textWrappingMode = TextWrappingModes.NoWrap;
                    hintText.raycastTarget = false;
                    hintText.fontSize = 40f;
                }
            }

            if (save)
            {
                EditorSceneManager.MarkSceneDirty(town.scene);
                EditorSceneManager.SaveScene(town.scene);
            }
            return $"Finding aids: {spots.Length} spots, NextPath{(installer != null ? " (wired)" : " (no TownInstaller found)")}" +
                   (save ? "; scene saved." : ".");
        }

        static T Comp<T>(GameObject go) where T : Component
        {
            var c = go.GetComponent<T>();
            if (c == null) c = go.AddComponent<T>();   // explicit check: Unity objects must not use ?? (fake null)
            return c;
        }

        static GameObject Child(Transform parent, string name, int layer)
        {
            var t = parent.Find(name);
            if (t != null) return t.gameObject;
            var go = New(name, parent, Vector3.zero, layer);
            return go;
        }

        /// A flat dashed ring (20 dashes, 1.4-1.82 m radius) lying on the ground, saved as a mesh asset.
        static Mesh RingMesh()
        {
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(RingMeshPath);
            var create = mesh == null;
            if (create) mesh = new Mesh { name = "Mesh_SpotRing" };
            const int dashes = 20, steps = 4;
            const float inner = 1.4f, outer = 1.82f, fill = 0.62f;
            var verts = new System.Collections.Generic.List<Vector3>();
            var tris = new System.Collections.Generic.List<int>();
            for (var d = 0; d < dashes; d++)
            {
                var a0 = d * Mathf.PI * 2f / dashes;
                var a1 = a0 + Mathf.PI * 2f / dashes * fill;
                var start = verts.Count;
                for (var s = 0; s <= steps; s++)
                {
                    var a = Mathf.Lerp(a0, a1, s / (float)steps);
                    var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    verts.Add(dir * inner);
                    verts.Add(dir * outer);
                }
                for (var s = 0; s < steps; s++)
                {
                    var i = start + s * 2;
                    tris.AddRange(new[] { i, i + 2, i + 1, i + 1, i + 2, i + 3 });
                }
            }
            mesh.Clear();
            mesh.SetVertices(verts);
            mesh.SetTriangles(tris, 0);
            mesh.SetNormals(Enumerable.Repeat(Vector3.up, verts.Count).ToList());
            mesh.RecalculateBounds();
            if (create) AssetDatabase.CreateAsset(mesh, RingMeshPath);
            else EditorUtility.SetDirty(mesh);
            AssetDatabase.SaveAssets();
            return mesh;
        }

        /// A URP Unlit, transparent, two-sided material in Art/Materials/Town (created once, then updated).
        internal static Material UnlitMaterial(string name, Texture2D texture, Color color)
        {
            Directory.CreateDirectory(TownMatDir);
            var path = TownMatDir + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name };
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Cull", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            m.SetColor("_BaseColor", color);
            if (texture != null) m.SetTexture("_BaseMap", texture);
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            return m;
        }

        // ------------------------------------------------------------------ the walk models (Iteration 51, 28 Nov 2026)
        const string WalkFbx = "Assets/_Project/Art/Models/Town/Town_Walk.fbx";
        const string TidyFbx = "Assets/_Project/Art/Models/Town/Town_Tidy.fbx";

        [MenuItem("Recreo/Tools/Town/Place walk models (row ends, edge, landmarks) and rebake")]
        public static void PlaceWalkModelsFromMenu() => Debug.Log(PlaceWalkModels(true));

        /// Places Town_Walk.fbx (BlenderSource/Town/build_town_walk.py) on the menu town: the shophouse row's two new ends
        /// and the near pavement's back edge (kerb, verge, hedge, lamps), the landmarks and the street-end trees' grass
        /// beds, with the menu town's own materials; removes any cones and tape left under the spots (28 Nov 2026);
        /// limits the walking area to the pavement (it stops at the kerb, z 13) and rebakes it with a height mesh, so
        /// the player stands on the paving. Safe to run again.
        public static string PlaceWalkModels(bool save)
        {
            var rig = GameObject.Find("Dioramas/Diorama_Menu");
            var town = rig != null ? rig.transform.Find("Town") : null;
            if (town == null) return "Open the MainMenu scene first (Dioramas/Diorama_Menu/Town missing).";
            var layer = LayerMask.NameToLayer("Diorama3D");
            var solid = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Solid.mat");
            var leaves = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Leaves.mat");
            var clear = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Clear.mat");

            // 1. the menu town's materials, by name (as Diorama_Menu.fbx does)
            var importer = AssetImporter.GetAtPath(WalkFbx) as ModelImporter;
            if (importer == null) return "Town_Walk.fbx missing: run build_town_walk.py's export_walk() in Blender.";
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            foreach (var n in new[] { "DIO_Solid", "DIO_Foliage", "DIO_Glow", "DIO_Grass" })
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(MatDir + n + ".mat");
                if (m != null) importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), n), m);
            }
            importer.SaveAndReimport();

            // 2. the model, at the rig's origin like the menu town's own FBX
            var old = rig.transform.Find("Town_Walk");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(WalkFbx);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model, rig.transform);
            inst.name = "Town_Walk";
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;
            SetLayer(inst, layer);
            var source = inst.transform.Find("Spot_Tape");
            if (source != null) source.gameObject.SetActive(false);   // the copies under the spots are the ones used
            var keepOut = Comp<NavMeshModifier>(inst);
            keepOut.ignoreFromBuild = true;
            // the landmarks (Iteration 52) stand on the walking area: each is an obstacle (its own modifier overrides
            // the model's "ignore"), so the player walks round the bus shelter, the khemah and the cage
            var landmarks = 0;
            foreach (Transform child in inst.transform)
            {
                if (!child.name.StartsWith("Landmark_")) continue;
                Comp<NavMeshModifier>(child.gameObject).ignoreFromBuild = false;
                landmarks++;
            }

            // 3. no cones or tape round a locked spot any more (28 Nov 2026, the developer: "The cone is clipping with
            // many object, just remove cone and tape thing"): any left from before are removed; a locked spot still
            // shows its grey ring and its card says which level opens it
            var views = town.GetComponentsInChildren<TownSpotView>(true);
            foreach (var view in views)
            {
                var oldTape = view.transform.Find("Tape");
                if (oldTape != null) Object.DestroyImmediate(oldTape.gameObject);
                Set(view, "lockedMark", null);
                RemoveRing(view);
            }

            // 3b. the bus stop's poster: TownConfig's image on its own material (28 Nov 2026, the developer: "Add an
            // option in sandbox tuning for adding an image to this poster placeholder")
            var poster = inst.transform.Find("Poster_BusStop");
            if (poster != null && poster.TryGetComponent<MeshRenderer>(out var posterRenderer))
            {
                posterRenderer.sharedMaterial = PosterMaterial(solid);
                posterRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var posterView = Comp<TownPosterView>(poster.gameObject);
                Set(posterView, "config", Config());
                Set(posterView, "fallback", AssetDatabase.LoadAssetAtPath<Texture2D>(PosterPlaceholderPath));
                posterView.Apply();
            }

            // 3c. the rubbish bits round each spot (30 Nov 2026, Iteration 56; the developer, asked whether the town's
            // clutter gets cleaner as levels are finished: "Rubbish bits tidy"): each spot's set goes under its Mess, so
            // it disappears with the litter pile once the spot is clean (TownSpotView hides Mess)
            var tidy = PlaceTidy(rig.transform, views, layer, solid);
            foreach (var view in views) KeepPileOffTheWalk(view);
            PlaceSeat(town, layer);

            // 4. the walking area stops at the kerb (z 13): the hedge and verge behind it are not walkable
            var walk = town.Find("TownWalk");
            var floor = town.Find("TapFloor");
            if (floor != null && floor.TryGetComponent<BoxCollider>(out var box))
            {
                box.center = new Vector3(0f, 0.15f, 2.5f);
                box.size = new Vector3(40f, 0.1f, 21f);
            }
            var triangles = 0;
            if (walk != null && walk.TryGetComponent<NavMeshSurface>(out var surface))
            {
                surface.center = new Vector3(0f, 1f, 2.5f);
                surface.size = new Vector3(40f, 4f, 21f);
                // the walking surface's true height (28 Nov 2026, the developer: "Player is also floating when
                // playing"): without the height mesh the agent stood on the voxel NavMesh, about 12 cm above the paving
                surface.buildHeightMesh = true;
                surface.BuildNavMesh();
                SaveNavMesh(surface);
                triangles = NavMesh.CalculateTriangulation().indices.Length / 3;
            }
            HideHomeFront(inst.transform);   // after the bake: the player still walks round it

            if (save)
            {
                EditorSceneManager.MarkSceneDirty(rig.scene);
                EditorSceneManager.SaveScene(rig.scene);
            }
            return $"Walk models placed: Town_Walk, {landmarks} landmarks, no tape on {views.Length} spots, rubbish bits under {tidy} spots, walking area rebaked ({triangles} triangles)" +
                   (save ? "; scene saved." : ".");
        }

        /// Level 2's house front is saved switched off (22 Dec 2026): TownInstaller shows it with the town screen only.
        [MenuItem("Recreo/Tools/Town/Hide the house front on the menu")]
        static void HideHomeFrontMenu()
        {
            var walk = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include) == null ? null : GameObject.Find("Town_Walk");
            if (walk == null) { Debug.LogWarning("TownTool: open MainMenu first."); return; }
            HideHomeFront(walk.transform);
            EditorSceneManager.MarkSceneDirty(walk.scene);
            EditorSceneManager.SaveScene(walk.scene);
        }

        static void HideHomeFront(Transform townWalk)
        {
            var front = townWalk.Find("Landmark_Home");
            var installer = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (front == null || installer == null) return;
            front.gameObject.SetActive(false);
            Set(installer, "homeFront", front.gameObject);
        }

        /// Town_Tidy.fbx (BlenderSource/Dioramas/menu_clutter.py → export_tidy()) holds one object per spot (Tidy_Campus,
        /// Tidy_Kitchen, Tidy_GotongRoyong, Tidy_Challenge: flattened cardboard, newspaper bundles, cans, bottles, flyers)
        /// in the menu town's frame. The model is placed at the rig's origin like Town_Walk, unpacked, and each object is
        /// moved under its spot's Mess with its place in the town kept. Any set placed before is replaced. Returns how
        /// many spots got one.
        static int PlaceTidy(Transform rig, TownSpotView[] views, int layer, Material solid)
        {
            var importer = AssetImporter.GetAtPath(TidyFbx) as ModelImporter;
            if (importer == null) { Debug.LogWarning("TownTool: Town_Tidy.fbx missing: run menu_clutter.py's export_tidy() in Blender."); return 0; }
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "DIO_Solid"), solid);
            importer.SaveAndReimport();

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(TidyFbx);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model, rig);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            inst.transform.localScale = Vector3.one;
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            var placed = 0;
            foreach (var view in views)
            {
                var mess = new SerializedObject(view).FindProperty("mess").objectReferenceValue as GameObject;
                if (mess == null) continue;
                var key = view.name.Replace("Spot_", "Tidy_");
                var old = mess.transform.Find(key);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var set = inst.transform.Find(key);
                if (set == null) continue;
                set.SetParent(mess.transform, true);
                SetLayer(set.gameObject, layer);
                placed++;
            }
            Object.DestroyImmediate(inst);
            return placed;
        }

        // ------------------------------------------------------------------ kopitiam steam
        const string SteamMaterialPath = "Assets/_Project/Art/Materials/Town/TOWN_Steam.mat";

        // The two kopi cups on the kopitiam's pavement tables (Diorama_Menu.blend: Det_Cup0, Det_Cup1, after Iteration
        // 54's natural disorder): their rims, local to the town rig (Unity (x, y, z) = Blender (-x, z, -y)).
        static readonly Vector3[] SteamCups = { new(10.355f, 1.085f, -5.475f), new(8.09f, 1.085f, -5.45f) };

        [MenuItem("Recreo/Tools/Town/Add kopitiam steam (open scene)")]
        public static void AddSteamFromMenu() => Debug.Log(AddKopitiamSteam(true));

        /// Steam rising from the two hot kopi cups on the kopitiam's tables (30 Nov 2026, Iteration 56; the developer
        /// chose a Unity particle system over modelled wisps). Saved in the scene under the menu town's rig
        /// (Dioramas/Diorama_Menu/KopitiamSteam/Cup0, Cup1), so it shows in the main menu's town and in the walkable
        /// town, in Edit Mode too. Each cup gives a few soft, slow, fading puffs (at most 14 at once) that drift and
        /// widen as they rise; the material is URP's Particles/Unlit with Unity's built-in soft particle texture.
        /// Safe to run again (replaces the old steam).
        public static string AddKopitiamSteam(bool save)
        {
            var rig = GameObject.Find("Dioramas/Diorama_Menu");
            if (rig == null) return "Open the MainMenu scene first (Dioramas/Diorama_Menu missing).";
            var layer = LayerMask.NameToLayer("Diorama3D");
            var old = rig.transform.Find("KopitiamSteam");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = New("KopitiamSteam", rig.transform, Vector3.zero, layer);
            var mat = SteamMaterial();
            for (var i = 0; i < SteamCups.Length; i++)
            {
                var go = New("Cup" + i, root.transform, SteamCups[i], layer);
                var ps = go.AddComponent<ParticleSystem>();
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = ps.main;
                main.loop = true;
                main.prewarm = true;
                main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.3f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(0.09f, 0.14f);
                main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.08f);
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                main.startColor = new Color(1f, 1f, 1f, 0.32f);
                main.simulationSpace = ParticleSystemSimulationSpace.World;
                main.maxParticles = 14;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                main.gravityModifier = -0.01f;
                var emission = ps.emission;
                emission.rateOverTime = 6f;
                var shape = ps.shape;
                shape.shapeType = ParticleSystemShapeType.Circle;
                shape.radius = 0.025f;
                shape.rotation = new Vector3(-90f, 0f, 0f);        // the circle lies flat on the cup's rim, puffs go up
                var size = ps.sizeOverLifetime;
                size.enabled = true;
                size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 3.2f));
                var color = ps.colorOverLifetime;
                color.enabled = true;
                var g = new Gradient();
                g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.55f, 0.6f), new GradientAlphaKey(0f, 1f) });
                color.color = g;
                var rot = ps.rotationOverLifetime;
                rot.enabled = true;
                rot.z = new ParticleSystem.MinMaxCurve(-0.6f, 0.6f);
                var noise = ps.noise;
                noise.enabled = true;
                noise.strength = 0.06f;
                noise.frequency = 0.8f;
                noise.scrollSpeed = 0.25f;
                noise.quality = ParticleSystemNoiseQuality.Low;
                var r = go.GetComponent<ParticleSystemRenderer>();
                r.sharedMaterial = mat;
                r.renderMode = ParticleSystemRenderMode.Billboard;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
                r.sortingFudge = -2f;                                  // drawn over the table and cup behind it
                ps.Play();
            }
            if (save)
            {
                EditorSceneManager.MarkSceneDirty(rig.scene);
                EditorSceneManager.SaveScene(rig.scene);
            }
            return $"Kopitiam steam placed: {SteamCups.Length} cups" + (save ? "; scene saved." : ".");
        }

        static Material SteamMaterial()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(SteamMaterialPath);
            if (m == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                m = new Material(shader) { name = "TOWN_Steam" };
                AssetDatabase.CreateAsset(m, SteamMaterialPath);
            }
            m.SetTexture("_BaseMap", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"));
            m.SetColor("_BaseColor", new Color(0.97f, 0.96f, 0.93f, 1f));   // a warm white, like the town's light
            m.SetFloat("_Surface", 1f);                                      // transparent
            m.SetFloat("_Blend", 0f);                                        // alpha blending
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_SoftParticlesEnabled", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            return m;
        }

        // ------------------------------------------------------------------ assets
        const string PosterMaterialPath = "Assets/_Project/Art/Materials/Town/TOWN_BusPoster.mat";
        const string PosterPlaceholderPath = "Assets/_Project/Art/Models/Town/PH_BusStopPoster.png";

        static void RemoveRing(TownSpotView view)
        {
            var oldRing = view.transform.Find("Ring");
            if (oldRing != null) Object.DestroyImmediate(oldRing.gameObject);
            Set(view, "ring", null);
        }

        /// The bus stop poster's material: the menu town's DIO_Solid (the Diorama shader, so it gets the town's light,
        /// haze and ink) with the picture in _BaseMap, which TownPosterView fills from TownConfig.
        static Material PosterMaterial(Material solid)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(PosterMaterialPath);
            if (m == null)
            {
                m = new Material(solid) { name = "TOWN_BusPoster" };
                AssetDatabase.CreateAsset(m, PosterMaterialPath);
            }
            m.SetFloat("_OutlineWidth", 0f);
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            return m;
        }

        static Material ClearMaterial(Material solid)
        {
            var path = MatDir + "DIO_Clear.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(solid) { name = "DIO_Clear" };
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetFloat("_Clear", 1f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_OutlineWidth", 0f);
            // no shadows from see-through plastic (28 Nov 2026: the bubble tea's cup shaded its own tea dark grey)
            m.SetShaderPassEnabled("ShadowCaster", false);
            m.renderQueue = 3000;
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();
            return m;
        }

        static TownConfig Config()
        {
            var c = AssetDatabase.LoadAssetAtPath<TownConfig>(ConfigPath);
            if (c != null) return c;
            c = ScriptableObject.CreateInstance<TownConfig>();
            AssetDatabase.CreateAsset(c, ConfigPath);
            AssetDatabase.SaveAssets();
            return c;
        }

        internal static void SaveNavMesh(NavMeshSurface surface)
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

        internal static Camera GetRigCamera(GameObject rig)
        {
            var so = new SerializedObject(rig.GetComponent<Recreo.Gameplay.DioramaRig>());
            return so.FindProperty("dioramaCamera").objectReferenceValue as Camera;
        }

        // ------------------------------------------------------------------ helpers
        internal static GameObject New(string name, Transform parent, Vector3 localPos, int layer)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.layer = layer;
            return go;
        }

        internal static void SetLayer(GameObject go, int layer)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
        }

        internal static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogWarning($"TownTool: {target.GetType().Name} has no field '{field}'."); return; }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            p.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
