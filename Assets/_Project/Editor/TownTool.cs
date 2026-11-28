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
    /// signpost, stand point, tap area), the walking area (NavMeshSurface, baked and saved), the tap floor and the
    /// town's camera shot; under MenuScreens a Screen_Town with its canvas (Back, hint, star total, spot card) and
    /// installer. Running it again rebuilds those objects. Recreo → Tools → Town → Build town in MainMenu (open scene).
    public static class TownTool
    {
        const string PropsFbx = "Assets/_Project/Art/Models/Town/Props_Town.fbx";
        const string PlayerFbx = "Assets/_Project/Art/Models/Characters/PH_Character_Player.fbx";   // placeholder (ASSET_TRACKER)
        const string MatDir = "Assets/_Project/Art/Materials/Dioramas/Menu/";
        const string ConfigPath = "Assets/_Project/Data/Config/TownConfig.asset";
        const string NavMeshPath = "Assets/_Project/Scenes/MainMenu/NavMesh_Town.asset";
        const string FontPath = "Assets/_Project/Art/Fonts/Archivo ExtraBold SDF.asset";

        struct SpotDef
        {
            public string name, mess, key;
            public int level;
            public Vector3 pos;      // local to the town rig (metres; the street runs along x, the camera looks along -z)
            public float yaw;
        }

        static readonly SpotDef[] Spots =
        {
            new() { name = "Spot_Campus", mess = "Mess_Campus", key = TextKeys.TownSpotCampus, level = 1, pos = new Vector3(-11f, 0.2f, 8f), yaw = 20f },
            new() { name = "Spot_Kitchen", mess = "Mess_Kitchen", key = TextKeys.TownSpotKitchen, level = 2, pos = new Vector3(4.5f, 0.2f, -5.6f), yaw = 160f },
            new() { name = "Spot_GotongRoyong", mess = "Mess_GotongRoyong", key = TextKeys.TownSpotGotongRoyong, level = 3, pos = new Vector3(11f, 0.2f, 9f), yaw = 250f },
            new() { name = "Spot_Challenge", mess = "Mess_Challenge", key = TextKeys.TownSpotChallenge, level = 0, pos = new Vector3(-2.2f, 0.2f, 6.2f), yaw = 300f },
        };

        [MenuItem("Recreo/Tools/Town/Build town in MainMenu (open scene)")]
        public static void BuildFromMenu() => Debug.Log(Build());

        public static string Build()
        {
            var rig = GameObject.Find("Dioramas/Diorama_Menu");
            var screensComp = Object.FindFirstObjectByType<MenuScreens>(FindObjectsInactive.Include);
            if (rig == null || screensComp == null) return "Open the MainMenu scene first (Dioramas/Diorama_Menu or MenuScreens missing).";
            var layer = LayerMask.NameToLayer("Diorama3D");
            if (layer < 0) return "Layer Diorama3D missing.";

            var solid = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Solid.mat");
            var leaves = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "DIO_Leaves.mat");
            var clear = ClearMaterial(solid);
            var config = Config();
            var props = AssetDatabase.LoadAssetAtPath<GameObject>(PropsFbx);
            var playerModel = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerFbx);
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (solid == null || props == null || playerModel == null) return "Missing DIO_Solid, Props_Town.fbx or Character_Player.fbx.";

            // ---- the 3D side, under the town rig
            var old = rig.transform.Find("Town");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var town = New("Town", rig.transform, Vector3.zero, layer);

            var start = New("StartPoint", town.transform, new Vector3(3f, 0.2f, 10.5f), layer);
            var player = BuildPlayer(town.transform, start.transform.localPosition, playerModel, solid, config, layer);

            var spotsRoot = New("Spots", town.transform, Vector3.zero, layer);
            var spotViews = Spots.Select(d => BuildSpot(spotsRoot.transform, d, props, solid, clear, leaves, font, layer)).ToArray();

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

            var scene = rig.scene;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            var tris = NavMesh.CalculateTriangulation();
            return $"Town built: {spotViews.Length} spots, player, NavMesh with {tris.indices.Length / 3} triangles, Screen_Town; scene saved.";
        }

        // ------------------------------------------------------------------ the 3D parts
        static GameObject BuildPlayer(Transform parent, Vector3 at, GameObject model, Material solid, TownConfig config, int layer)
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

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model, go.transform);
            inst.name = "Model";
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
                r.sharedMaterials = Enumerable.Repeat(solid, r.sharedMaterials.Length).ToArray();
            SetLayer(inst, layer);
            // The figure must face the root's forward (the way the agent walks): its backpack is behind it, so the body's
            // bounds centre sits a little behind the root. If it sits in front, the model was imported facing backwards.
            var body = inst.transform.Find("Player_Body");
            if (body != null)
            {
                var c = body.GetComponent<Renderer>().bounds.center - go.transform.position;
                if (Vector3.Dot(c, go.transform.forward) > 0f) inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            }
            var walk = go.AddComponent<CharacterWalkMotion>();
            Set(walk, "agent", agent);
            Set(walk, "body", inst.transform);
            Set(walk, "armLeft", inst.transform.Find("Player_ArmL"));
            Set(walk, "armRight", inst.transform.Find("Player_ArmR"));
            Set(walk, "legLeft", inst.transform.Find("Player_LegL"));
            Set(walk, "legRight", inst.transform.Find("Player_LegR"));
            Set(walk, "config", config);
            return go;
        }

        static TownSpotView BuildSpot(Transform parent, SpotDef d, GameObject props, Material solid, Material clear, Material leaves,
            TMP_FontAsset font, int layer)
        {
            var root = New(d.name, parent, d.pos, layer);
            var mess = CopyPart(props, d.mess, root.transform, solid, clear, leaves, layer);
            mess.name = "Mess";
            mess.transform.localPosition = Vector3.zero;
            mess.transform.localRotation = Quaternion.Euler(0f, d.yaw, 0f) * mess.transform.localRotation;
            var sign = CopyPart(props, "Spot_Sign", root.transform, solid, clear, leaves, layer);
            sign.name = "Sign";
            sign.transform.localPosition = new Vector3(1.5f, 0f, -1.4f);
            // the board faces the camera (+z): flip the sign if it was imported facing away
            var front = sign.GetComponent<Renderer>().bounds.center - sign.transform.position;
            if (front.z < 0f) sign.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * sign.transform.localRotation;
            var label = Text3D("Label", sign.transform.parent, root.transform.position + new Vector3(1.5f, 1.42f, -1.4f + 0.085f),
                font, new Vector2(0.82f, 0.34f), 1.6f, new Color32(0x2f, 0x2a, 0x24, 0xff), layer);
            label.transform.SetParent(sign.transform, true);
            var marker = Text3D("Marker", root.transform, root.transform.position + new Vector3(0f, 1.9f, 0f), font,
                new Vector2(0.6f, 0.8f), 7f, new Color32(0x2f, 0x9a, 0x57, 0xff), layer);
            marker.text = "!";
            var stand = New("StandPoint", root.transform, new Vector3(0f, 0f, 2f), layer);
            var tap = root.AddComponent<BoxCollider>();
            tap.isTrigger = true;
            tap.center = new Vector3(0.4f, 0.9f, -0.3f);
            tap.size = new Vector3(3.6f, 1.9f, 3.4f);

            var view = root.AddComponent<TownSpotView>();
            var so = new SerializedObject(view);
            so.FindProperty("levelNumber").intValue = d.level;
            so.FindProperty("nameKey").stringValue = d.key;
            so.ApplyModifiedPropertiesWithoutUndo();
            Set(view, "standPoint", stand.transform);
            Set(view, "tapArea", tap);
            Set(view, "mess", mess);
            Set(view, "signLabel", label);
            Set(view, "marker", marker.gameObject);
            return view;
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

        static TextMeshPro Text3D(string name, Transform parent, Vector3 worldPos, TMP_FontAsset font, Vector2 size, float fontSize,
            Color32 color, int layer)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            go.transform.rotation = Quaternion.Euler(0f, 180f, 0f);   // readable from the camera, which looks along -z
            go.layer = layer;
            var t = go.AddComponent<TextMeshPro>();
            if (font != null) t.font = font;
            t.rectTransform.sizeDelta = size;
            t.enableAutoSizing = true;
            t.fontSizeMin = 0.2f;
            t.fontSizeMax = fontSize;
            t.alignment = TextAlignmentOptions.Center;
            t.color = color;
            t.text = name;
            var ignore = go.AddComponent<NavMeshModifier>();
            ignore.ignoreFromBuild = true;
            return t;
        }

        // ------------------------------------------------------------------ the interface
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
            var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Art/Fonts/Archivo Medium SDF.asset");
            if (bodyFont != null) body.font = bodyFont;
            body.fontSize = 38f;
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

        // ------------------------------------------------------------------ assets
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

        static Camera GetRigCamera(GameObject rig)
        {
            var so = new SerializedObject(rig.GetComponent<Recreo.Gameplay.DioramaRig>());
            return so.FindProperty("dioramaCamera").objectReferenceValue as Camera;
        }

        // ------------------------------------------------------------------ helpers
        static GameObject New(string name, Transform parent, Vector3 localPos, int layer)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.layer = layer;
            return go;
        }

        static void SetLayer(GameObject go, int layer)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
        }

        static void Set(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            if (p == null) { Debug.LogWarning($"TownTool: {target.GetType().Name} has no field '{field}'."); return; }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            var p = so.FindProperty(field);
            p.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
