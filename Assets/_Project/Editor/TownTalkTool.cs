using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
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
    /// D129 (24 Dec 2026): builds the talk with Amy into the open MainMenu scene. Recreo → Tools → Town → Build the talk
    /// with Amy. Safe to run again: it replaces what it made. It makes:
    ///  1. the materials (the painted faces, Amy's body, the bin and the can in the town's shading);
    ///  2. TownTalkConfig (the lines, movements and faces; only when missing, so edits stay) and the texts;
    ///  3. Town/Amy: her figure, her can, the bin, where the player stands, the talk's camera. Saved switched off: the
    ///     town screen shows her once Level 3 is finished. Switch it on in the Scene view to look at it or move things;
    ///  4. Screen_Town/TownCanvas/Talk (also off) and her chip in SpotChips;
    /// and wires them to TownInstaller, TownHudView and the player.
    public static class TownTalkTool
    {
        const string Root = "Assets/_Project/", Mats = Root + "Art/Materials/Dioramas/Menu/", People = Root + "Art/Models/Characters/";
        const string Moves = "Assets/ThirdParty/Mixamo/", ConfigPath = Root + "Data/Config/TownTalkConfig.asset";
        const float EvenLight = 0.85f;  // no hard shadow across a face

        // Where they talk, and where she bins her can (world places in the town, 1 unit = 1 m)
        static readonly Vector3 TalkPlace = new(3f, -999.8f, 9.5f), BinPlace = new(4.75f, -999.8f, 9.6f);
        const float Apart = 0.43f, Turned = 42f, BinTurn = 162f;

        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255), Cream = new(0xF6, 0xEB, 0xD6, 255), Kraft = new(0xDF, 0xC4, 0x97, 255),
            Green = new(0x2F, 0x6B, 0x3F, 255), Grey = new(0xB4, 0xAE, 0xA6, 255), GreyInk = new(0x30, 0x2B, 0x27, 255),
            Paper = new(0xFB, 0xF4, 0xE4, 255), AmyTape = new(0xF3, 0xDC, 0xA0, 255), YouTape = new(0xA9, 0xCF, 0xA2, 255);

        // The lid follows her left hand: own_moves.lid(frame) for frames 95 to 173, in degrees (shut before and after).
        static readonly float[] Lid =
        {
            0f, .45f, 1.68f, 3.57f, 5.94f, 8.67f, 11.59f, 14.57f, 17.44f, 20.07f, 22.31f, 24f, 25.35f, 26.64f, 27.86f, 28.97f, 29.96f, 30.81f, 31.5f, 32f,
            32.39f, 32.76f, 33.1f, 33.4f, 33.65f, 33.84f, 33.96f, 34f, 34f, 33.99f, 33.98f, 33.97f, 33.95f, 33.94f, 33.91f, 33.89f, 33.85f, 33.82f,
            33.78f, 33.74f, 33.7f, 33.65f, 33.6f, 33.55f, 33.49f, 33.43f, 33.37f, 33.3f, 33.23f, 33.16f, 33.08f, 33f, 32.66f, 31.84f, 30.61f, 29.03f,
            27.16f, 25.08f, 22.84f, 20.51f, 18.15f, 15.83f, 13.6f, 11.55f, 9.72f, 8.19f, 7.02f, 6.26f, 6f, 5.76f, 5.04f, 3.84f, 2.16f, 0f, .92f, 1.3f,
            .92f, 0f,
        };
        const int LidFrom = 95;

        [MenuItem("Recreo/Tools/Town/Build the talk with Amy (MainMenu, open scene)")]
        static void Menu() => Debug.Log("The talk with Amy: " + Build());

        public static string Build()
        {
            var town = GameObject.Find("Dioramas/Diorama_Menu/Town");
            var installer = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (town == null || installer == null) return "open the MainMenu scene first";
            var hud = (TownHudView)new SerializedObject(installer).FindProperty("hud").objectReferenceValue;
            var cam = (Camera)new SerializedObject(installer).FindProperty("townCamera").objectReferenceValue;
            var player = town.GetComponentInChildren<TownPlayerView>(true);

            var error = UiKitTool.SetStrings(Texts());
            if (error != null) return error;
            var config = Config();
            var body = Material("DIO_PasserBy", "DIO_Player", People + "PasserBy.png", 0f);
            var amyFaces = Material("DIO_PasserBy_Faces", "DIO_Player", People + "PasserBy_Faces.png", EvenLight);
            var playerFaces = Material("DIO_Player_Faces", "DIO_Player", People + "Player_Faces.png", EvenLight);

            var amy = BuildAmy(town.transform, player, cam, body, amyFaces);
            var playerTalk = Figure(player.gameObject, player.transform.Find("Model").gameObject, "Player_Talk", playerFaces, "Player_Mesh", 440f,
                Loop("Listen", 20f / 30f, 20f / 30f, true), Loop("SlowClap", 0f, 24f / 30f, true));
            TownTool.Set(amy, "player", playerTalk);
            TownTool.Set(amy, "playerWalk", player);
            TownTool.Set(amy, "borderFog", Object.FindFirstObjectByType<TownBorderFog>(FindObjectsInactive.Include));

            var canvas = (RectTransform)hud.transform;
            var chip = BuildChip(canvas, amy, cam);
            TownTool.Set(amy, "chip", chip);
            var talk = BuildScreen(canvas, config);
            TownTool.Set(installer, "amy", amy);
            TownTool.Set(installer, "talkView", talk);
            TownTool.Set(installer, "talkConfig", config);
            TownTool.SetArray(hud, "hiddenWhileTalking", new[] { "SpotChips", "StarPlate", "HintChip", "BackButton" }
                .Select(n => (Object)canvas.Find(n).gameObject).ToArray());

            talk.gameObject.SetActive(false); // Amy herself stays on: visible in the Editor, TownAmyView hides her in the game
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(town.scene);
            EditorSceneManager.SaveScene(town.scene);
            return "built and saved";
        }

        // ------------------------------------------------------------------ the 3D parts
        static TownAmyView BuildAmy(Transform town, TownPlayerView player, Camera cam, Material body, Material faces)
        {
            var layer = town.gameObject.layer;
            Remove(town, "Amy");
            var root = TownTool.New("Amy", town, Vector3.zero, layer);
            root.transform.SetPositionAndRotation(TalkPlace, Quaternion.identity);
            root.AddComponent<NavMeshModifier>().ignoreFromBuild = true; // she comes and goes: obstacles cut her out instead
            var view = root.AddComponent<TownAmyView>();

            var figure = TownTool.New("Figure", root.transform, new Vector3(-Apart, 0f, 0f), layer);
            figure.transform.localRotation = Quaternion.Euler(0f, Turned, 0f);
            var model = Place(People + "PasserBy.fbx", figure.transform, "Model");
            model.transform.localRotation = Quaternion.Euler(0f, 90f, 0f) * model.transform.localRotation; // modelled facing sideways
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                r.sharedMaterials = Enumerable.Repeat(body, r.sharedMesh.subMeshCount).ToArray();
                r.updateWhenOffscreen = true; // she crouches: her saved bounds are for standing
            }
            TownTool.SetLayer(model, layer);
            var talk = Figure(figure, model, "PasserBy_Talk", faces, "PasserBy_Mesh", 0f,
                Loop("Laugh", 1f, 0f, false), Loop("Annoyed", 0f, 62f / 30f, true));

            var tap = TownTool.New("TapArea", root.transform, new Vector3(-Apart, 0.85f, 0f), layer);
            var capsule = tap.AddComponent<CapsuleCollider>();
            capsule.isTrigger = true;
            capsule.height = 1.9f;
            capsule.radius = 0.4f;
            Obstacle(tap, 0.25f);

            var stand = TownTool.New("StandPoint", root.transform, new Vector3(Apart, 0f, 0f), layer);
            stand.transform.localRotation = Quaternion.Euler(0f, -Turned, 0f);
            TownTool.New("ChipAnchor", root.transform, new Vector3(-Apart, 1.85f, 0f), layer);
            var both = View(root.transform, "View_Both", new Vector3(-0.05f, 0.93f, 0f), layer);
            var replies = View(root.transform, "View_Replies", new Vector3(-0.6f, 0.9f, 0f), layer);

            var shotGo = TownTool.New("TalkShot", root.transform, both.localPosition, layer);
            shotGo.transform.localRotation = both.localRotation;
            var shot = shotGo.AddComponent<CinemachineCamera>();
            shot.Priority = 0;
            var lens = shot.Lens;
            lens.FieldOfView = 29f;
            lens.FarClipPlane = 600f; // as the town's own shots: the tutorial's sky island is 1000 m away
            shot.Lens = lens;

            TownTool.Set(view, "tapArea", capsule);
            TownTool.Set(view, "standPoint", stand.transform);
            TownTool.Set(view, "amy", talk);
            TownTool.Set(view, "viewBoth", both);
            TownTool.Set(view, "viewReplies", replies);
            TownTool.Set(view, "shot", shot);
            TownTool.Set(view, "brain", cam.GetComponent<CinemachineBrain>());
            TownTool.Set(view, "bin", BuildBin(root.transform, model.transform, layer));
            return view;
        }

        static Transform View(Transform parent, string name, Vector3 look, int layer)
        {
            var go = TownTool.New(name, parent, new Vector3(0.12f, 1.3f, 2.6f), layer).transform;
            go.localRotation = Quaternion.LookRotation(look - go.localPosition, Vector3.up);
            return go;
        }

        // Her movement was made with x in front of her, y to her left and z up, from the place where she ends up.
        static Vector3 From(float x, float y, float z) => new(-y, z, x);

        static AmyBinScene BuildBin(Transform parent, Transform amyModel, int layer)
        {
            var root = TownTool.New("BinScene", parent, Vector3.zero, layer);
            root.transform.SetPositionAndRotation(BinPlace, Quaternion.Euler(0f, BinTurn, 0f));
            var scene = root.AddComponent<AmyBinScene>();

            var bin = Place(Root + "Art/Models/Bins/Bin_PLASTIC_METAL.fbx", root.transform, "Bin");
            bin.transform.localPosition = From(0.76f, -0.02f, 0f);
            bin.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * bin.transform.localRotation;
            bin.transform.localScale *= 0.92f;
            Dress(bin, layer);
            // From this close the rim's shadow on the bin itself is jagged: its parts cast none, a hidden box inside does.
            foreach (var r in bin.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "BinShadow";
            Object.DestroyImmediate(box.GetComponent<Collider>());
            box.layer = layer;
            box.transform.SetParent(root.transform, false);
            box.transform.localPosition = From(0.76f, -0.02f, 0.5f);
            box.transform.localScale = new Vector3(0.4f, 0.8f, 0.46f);
            var boxRenderer = box.GetComponent<MeshRenderer>();
            boxRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            boxRenderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Mats + "DIO_Solid.mat");
            TownTool.SetArray(scene, "onlyInScene", new Object[] { bin, box });
            bin.SetActive(false);
            box.SetActive(false);

            var can = TownTool.New("Can", root.transform, From(-0.15f, -0.135f, 0.0375f), layer);
            can.transform.localRotation = Quaternion.FromToRotation(Vector3.up, new Vector3(-0.97f, 0f, -0.242f));
            Dress(Place(Root + "Art/Models/Items/Item_drink_can.fbx", can.transform, "Model"), layer);

            var clap = TownTool.New("ClapPlace", root.transform, new Vector3(-1.15f, 0f, -0.62f), layer);
            clap.transform.localRotation = Quaternion.Euler(0f, 62f, 0f);

            TownTool.Set(scene, "can", can.transform);
            TownTool.Set(scene, "hand", amyModel.GetComponentsInChildren<Transform>(true).First(t => t.name == "HandR"));
            TownTool.Set(scene, "lid", bin.GetComponentsInChildren<Transform>(true).First(t => t.name.EndsWith("_LidHinge")));
            TownTool.Set(scene, "clapPlace", clap.transform);
            var so = new SerializedObject(scene);
            var keys = Lid.Select((d, i) => new Keyframe((LidFrom + i) / 30f, d)).ToArray();
            var curve = new AnimationCurve(keys);
            for (var i = 0; i < keys.Length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
            }
            so.FindProperty("lidDegrees").animationCurveValue = curve;
            var shots = so.FindProperty("shots");
            var all = new (float at, float a, float b, Vector3 p, Vector3 l, Vector3 q, Vector3 m, float fov)[]
            {
                // she picks it up and turns to the bin
                (0f, 40f / 30f, 118f / 30f, From(-1.05f, -3.8f, 1.45f), From(0.1f, 0.1f, 0.8f), From(0.4f, -2.95f, 1.5f), From(0.22f, 0.1f, 0.9f), 25f),
                // the player claps
                (6.2f, 6.2f, 9.3f, From(1.05f, 0f, 1.42f), From(-0.6f, 1.24f, 1.14f), From(0.97f, 0f, 1.42f), From(-0.6f, 1.24f, 1.14f), 28f),
                // over the player's shoulder: she turns round
                (9.3f, 9.3f, 11.5f, From(-0.22f, 2.75f, 1.42f), From(-0.12f, 0.4f, 1.08f), From(-0.22f, 2.75f, 1.42f), From(-0.12f, 0.4f, 1.08f), 27f),
                // close to her
                (11.5f, 11.5f, 14.5f, From(-0.42f, 1.5f, 1.33f), From(0.02f, 0f, 1.25f), From(-0.42f, 1.4f, 1.33f), From(0.02f, 0f, 1.25f), 25f),
            };
            shots.arraySize = all.Length;
            for (var i = 0; i < all.Length; i++)
            {
                var s = shots.GetArrayElementAtIndex(i);
                s.FindPropertyRelative("at").floatValue = all[i].at;
                s.FindPropertyRelative("moveFrom").floatValue = all[i].a;
                s.FindPropertyRelative("moveTo").floatValue = all[i].b;
                s.FindPropertyRelative("fromPlace").vector3Value = all[i].p;
                s.FindPropertyRelative("fromLook").vector3Value = all[i].l;
                s.FindPropertyRelative("toPlace").vector3Value = all[i].q;
                s.FindPropertyRelative("toLook").vector3Value = all[i].m;
                s.FindPropertyRelative("fieldOfView").floatValue = all[i].fov;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return scene;
        }

        static TalkFigureView.ClipLoop Loop(string clip, float start, float from, bool loops) =>
            new() { clip = clip, start = start, loopFrom = from, loops = loops };

        static TalkFigureView Figure(GameObject on, GameObject model, string file, Material faces, string mesh, float bodyTop, params TalkFigureView.ClipLoop[] loops)
        {
            var view = on.GetComponent<TalkFigureView>();
            if (view == null) view = on.AddComponent<TalkFigureView>();
            var clips = model.GetComponent<Animation>();
            clips.playAutomatically = false;
            clips.cullingType = AnimationCullingType.AlwaysAnimate;
            TownTool.Set(view, "clips", clips);
            TownTool.Set(view, "faces", faces);
            TownTool.Set(view, "body", model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.name == mesh));
            TownTool.SetArray(view, "moves", AssetDatabase.LoadAllAssetsAtPath(Moves + file + ".fbx").OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__")).OrderBy(c => c.name).ToArray<Object>());
            var so = new SerializedObject(view);
            so.FindProperty("bodyTop").floatValue = bodyTop;
            var list = so.FindProperty("loops");
            list.arraySize = loops.Length;
            for (var i = 0; i < loops.Length; i++)
            {
                var item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("clip").stringValue = loops[i].clip;
                item.FindPropertyRelative("start").floatValue = loops[i].start;
                item.FindPropertyRelative("loopFrom").floatValue = loops[i].loopFrom;
                item.FindPropertyRelative("loops").boolValue = loops[i].loops;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return view;
        }

        static GameObject Place(string path, Transform parent, string name)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path), parent);
            go.name = name;
            return go;
        }

        static void Obstacle(GameObject go, float radius)
        {
            var o = go.AddComponent<NavMeshObstacle>();
            o.shape = NavMeshObstacleShape.Capsule;
            o.radius = radius;
            o.height = 2f;
            o.carving = true;
        }

        // The bin's and the can's own colours in the town's shading, saved as DIO_Talk_<name>.
        static void Dress(GameObject go, int layer)
        {
            TownTool.SetLayer(go, layer);
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                r.sharedMaterials = r.sharedMaterials.Select(m =>
                {
                    var path = Mats + "DIO_Talk_" + m.name + ".mat";
                    var made = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (made == null) AssetDatabase.CreateAsset(made = new Material(AssetDatabase.LoadAssetAtPath<Material>(Mats + "DIO_Player.mat")), path);
                    made.SetTexture("_BaseMap", m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : null);
                    if (made.HasProperty("_BaseColor") && m.HasProperty("_BaseColor")) made.SetColor("_BaseColor", m.GetColor("_BaseColor"));
                    EditorUtility.SetDirty(made);
                    return made;
                }).ToArray();
        }

        static Material Material(string name, string from, string picture, float evenLight)
        {
            var path = Mats + name + ".mat";
            var made = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (made == null) AssetDatabase.CreateAsset(made = new Material(AssetDatabase.LoadAssetAtPath<Material>(Mats + from + ".mat")), path);
            made.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(picture));
            made.SetFloat("_EvenLight", evenLight);
            EditorUtility.SetDirty(made);
            return made;
        }

        static void Remove(Transform parent, string name)
        {
            var old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }

        // ------------------------------------------------------------------ the screen
        static TownTalkView BuildScreen(RectTransform canvas, TownTalkConfig config)
        {
            Remove(canvas, "Talk");
            var hand = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitTool.BodyBoldFont);
            var marker = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(MenuLogoTool.LogoFont);
            var root = Rect("Talk", canvas, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            root.gameObject.AddComponent<CanvasGroup>();
            var view = root.gameObject.AddComponent<TownTalkView>();

            var tap = Rect("TapArea", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var clear = tap.gameObject.AddComponent<Image>();
            clear.color = Color.clear;
            var tapButton = Button(tap.gameObject, clear, hover: false);

            // the paper with what is said: bottom middle, as wide as the mock-up's
            var paperSprite = Sprite("Cardboard/Cb_Paper_980x180");
            var paper = Picture("Paper", root, paperSprite, Paper, 1240f, new Vector2(0.5f, 0f), new Vector2(0f, 142f));
            Shadow(paper);
            var line = Text("Line", paper.transform, hand, 58f, Ink, TextAlignmentOptions.MidlineLeft);
            Stretch(line.rectTransform, 78f, 130f, 46f, 26f);
            line.lineSpacing = -12f;
            var arrow = Picture("Arrow", paper.transform, Sprite("Px_IconNext"), Ink, 62f, new Vector2(1f, 0f), new Vector2(-77f, 61f));
            var amyTape = Tape("Tape_Amy", paper.transform, AmyTape, marker, "Amy");
            var youTape = Tape("Tape_You", paper.transform, YouTape, marker, "You");
            youTape.transform.parent.gameObject.SetActive(false);

            // three replies on the right
            var replies = Rect("Replies", root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-404f, -448f), new Vector2(700f, 560f));
            var group = replies.gameObject.AddComponent<CanvasGroup>();
            var board = Sprite("Cardboard/Cb_Button_520x130");
            float[] tilts = { 0.7f, -0.5f, 0.4f };
            var boards = new Object[3];
            for (var i = 0; i < 3; i++)
            {
                var card = Picture("Reply" + (i + 1), replies, board, Lift(Kraft), 700f, new Vector2(0.5f, 0.5f), new Vector2(0f, 186f * (1 - i)));
                card.transform.localRotation = Quaternion.Euler(0f, 0f, tilts[i]);
                card.raycastTarget = true;
                Shadow(card);
                var button = Button(card.gameObject, card, hover: true);
                var label = Text("Label", card.transform, hand, 50f, Ink, TextAlignmentOptions.MidlineLeft);
                Stretch(label.rectTransform, 44f, 112f, 8f, 20f);
                label.fontSizeMin = 30f;
                label.lineSpacing = -12f;
                var mark = Picture("Mark", card.transform, Sprite("Px_IconCross"), Ink, 62f, new Vector2(1f, 0.5f), new Vector2(-60f, 7f));
                mark.gameObject.SetActive(false);
                var reply = card.gameObject.AddComponent<TalkReplyView>();
                TownTool.Set(reply, "button", button);
                TownTool.Set(reply, "board", card);
                TownTool.Set(reply, "label", label);
                TownTool.Set(reply, "mark", mark);
                TownTool.Set(reply, "cross", Sprite("Px_IconCross"));
                TownTool.Set(reply, "tick", Sprite("Px_IconCheck"));
                var so = new SerializedObject(reply);
                so.FindProperty("open").colorValue = Lift(Kraft);
                so.FindProperty("wrong").colorValue = Lift(Grey);
                so.FindProperty("right").colorValue = Lift(Green);
                so.FindProperty("ink").colorValue = Ink;
                so.FindProperty("wrongInk").colorValue = GreyInk;
                so.FindProperty("rightInk").colorValue = Cream;
                so.ApplyModifiedPropertiesWithoutUndo();
                boards[i] = reply;
            }

            var close = Picture("CloseButton", root, Sprite("Cardboard/Cb_Button_Square"), Lift(Kraft), 104f, new Vector2(1f, 1f), new Vector2(-86f, -78f));
            close.raycastTarget = true;
            Shadow(close);
            var closeButton = Button(close.gameObject, close, hover: true);
            Picture("Icon", close.transform, Sprite("Px_IconCross"), Ink, 56f, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f));

            TownTool.Set(view, "tapArea", tapButton);
            TownTool.Set(view, "closeButton", closeButton);
            TownTool.Set(view, "paper", paper.gameObject);
            TownTool.Set(view, "line", line);
            TownTool.Set(view, "arrow", arrow.gameObject);
            TownTool.Set(view, "amyTape", amyTape.transform.parent.gameObject);
            TownTool.Set(view, "youTape", youTape.transform.parent.gameObject);
            TownTool.Set(view, "amyName", amyTape);
            TownTool.Set(view, "youName", youTape);
            TownTool.Set(view, "replyGroup", group);
            TownTool.SetArray(view, "replies", boards);

            // Edit Mode: the first excuse and its replies, so the screen can be seen when it is switched on
            var english = AssetDatabase.LoadAssetAtPath<StringTable>(Root + "Data/Localization/StringTable_en.asset").ToDictionary();
            var first = config.Excuses[0];
            line.text = english[first.line.textKey];
            for (var i = 0; i < 3; i++) ((TalkReplyView)boards[i]).Label.text = english[first.replies[i].textKey];
            return view;
        }

        static TMP_Text Tape(string name, Transform paper, Color colour, TMP_FontAsset font, string word)
        {
            var tape = Picture(name, paper, Sprite("Px_Tape"), colour, 214f, new Vector2(0f, 1f), new Vector2(150f, -2f));
            tape.rectTransform.sizeDelta = new Vector2(214f, 74f);
            tape.transform.localRotation = Quaternion.Euler(0f, 0f, 2.2f);
            var label = Text("Name", tape.transform, font, 46f, Ink, TextAlignmentOptions.Midline);
            Stretch(label.rectTransform, 0f, 0f, 0f, 2f);
            label.text = word;
            return label;
        }

        static TownSpotChipView BuildChip(RectTransform canvas, TownAmyView amy, Camera cam)
        {
            var chips = canvas.Find("SpotChips");
            Remove(chips, "Chip_Amy");
            var from = chips.Find("Chip_Campus").gameObject;
            var chip = Object.Instantiate(from, chips);
            chip.name = "Chip_Amy";
            chip.transform.localRotation = Quaternion.Euler(0f, 0f, 1f);
            chip.transform.localPosition = new Vector3(0f, 60f, 0f);
            var view = chip.GetComponent<TownSpotChipView>();
            TownTool.Set(view, "starRow", null);
            TownTool.Set(view, "bestRow", null);
            TownTool.Set(view, "bestScore", null);
            TownTool.SetArray(view, "stars", new Object[0]);
            Object.DestroyImmediate(chip.transform.Find("Stars").gameObject);
            var best = chip.transform.Find("Best").gameObject; // its trophy becomes the speech bubble
            best.name = "Bubble";
            Object.DestroyImmediate(best.transform.Find("Score").gameObject);
            var icon = best.GetComponentInChildren<Image>(true);
            icon.name = "Icon";
            icon.sprite = Sprite("Px_IconTalk");
            icon.color = Ink;
            best.SetActive(true);
            chip.transform.Find("Name").GetComponent<TMP_Text>().text = "Amy";
            TownTool.Set(chip.GetComponent<WorldPointFollower>(), "target", amy.transform.Find("ChipAnchor"));
            return view;
        }

        // ------------------------------------------------------------------ helpers
        static Color Lift(Color32 c) => CardboardKitTool.TintFor(c, 1f);

        static Sprite Sprite(string name)
        {
            var sprite = UiKitTool.LoadSprite(UiKitTool.UiFolder + name + ".png");
            if (sprite == null) throw new System.IO.FileNotFoundException("No sprite " + name);
            return sprite;
        }

        static RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 at, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.sizeDelta = size;
            rect.anchoredPosition = at;
            return rect;
        }

        static Image Picture(string name, Transform parent, Sprite sprite, Color colour, float width, Vector2 anchor, Vector2 at)
        {
            var size = new Vector2(width, width * sprite.rect.height / sprite.rect.width);
            var image = Rect(name, parent, anchor, anchor, at, size).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = colour;
            image.raycastTarget = false;
            return image;
        }

        static TextMeshProUGUI Text(string name, Transform parent, TMP_FontAsset font, float size, Color colour, TextAlignmentOptions align)
        {
            var text = Rect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSize = size;
            text.color = colour;
            text.alignment = align;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }

        static void Stretch(RectTransform rect, float left, float right, float top, float bottom)
        {
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        static void Shadow(Image image) => image.gameObject.AddComponent<UiSoftShadow>();

        static Button Button(GameObject go, Graphic graphic, bool hover)
        {
            var button = go.AddComponent<Button>();
            button.targetGraphic = graphic;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            go.AddComponent<UiClickSound>();
            if (hover) go.AddComponent<HoverFeedback>();
            return button;
        }

        // ------------------------------------------------------------------ what is said
        static TownTalkConfig Config()
        {
            var config = AssetDatabase.LoadAssetAtPath<TownTalkConfig>(ConfigPath);
            if (config != null) return config;
            AssetDatabase.CreateAsset(config = ScriptableObject.CreateInstance<TownTalkConfig>(), ConfigPath);
            TalkLine Amy(string key, string move, AmyFace face, string playerMove = "Listen", PlayerFace playerFace = PlayerFace.Cool) =>
                new() { textKey = key, amyMove = move, amyFace = face, playerMove = playerMove, playerFace = playerFace };
            TalkReply Right(int n, string move, AmyFace face) =>
                new() { textKey = $"talk.{n}.right", answer = Amy($"talk.{n}.right.answer", move, face, "Nod", PlayerFace.Smile) };
            TalkReply Wrong(int n, int w, string move, AmyFace face) =>
                new() { textKey = $"talk.{n}.wrong{w}", answer = Amy($"talk.{n}.wrong{w}.answer", move, face, "Listen", PlayerFace.Deadpan) };
            var excuses = new[]
            {
                new TalkExcuse { line = Amy("talk.1", "Whatever", AmyFace.Whatever),
                    replies = new[] { Right(1, "Talk", AmyFace.Shock), Wrong(1, 1, "TalkFunny", AmyFace.Laugh), Wrong(1, 2, "Shrug", AmyFace.Whatever) } },
                new TalkExcuse { line = Amy("talk.2", "Shrug", AmyFace.Think),
                    replies = new[] { Right(2, "Talk", AmyFace.Shock), Wrong(2, 1, "Laugh", AmyFace.Laugh), Wrong(2, 2, "Crazy", AmyFace.Whatever) } },
                new TalkExcuse { line = Amy("talk.3", "Whatever", AmyFace.Whatever),
                    replies = new[] { Right(3, "Talk", AmyFace.Embarrassed), Wrong(3, 1, "TalkFunny", AmyFace.Shock), Wrong(3, 2, "Shrug", AmyFace.Whatever) } },
                new TalkExcuse { line = Amy("talk.4", "Shrug", AmyFace.Whatever),
                    replies = new[] { Right(4, "Think", AmyFace.Think), Wrong(4, 1, "Talk", AmyFace.Think), Wrong(4, 2, "Laugh", AmyFace.Laugh) } },
            };
            var ask = Amy("talk.open", "HappyIdle", AmyFace.Blink, "Ask", PlayerFace.Ask);
            ask.byPlayer = true;
            void Put(string field, object value)
            {
                var f = typeof(TownTalkConfig).GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                f.SetValue(config, value);
            }
            Put("opening", ask);
            Put("excuses", excuses);
            Put("givingIn", Amy("talk.end", "Whatever", AmyFace.Embarrassed, "Listen", PlayerFace.Smile));
            Put("last", Amy("talk.last", "Annoyed", AmyFace.Annoyed, "SlowClap", PlayerFace.Smirk));
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            return config;
        }

        // The English is the developer's approved script (24 Dec 2026); the Malay is a draft.
        static Dictionary<string, (string ms, string en)> Texts() => new()
        {
            { TextKeys.TownHintAmy, ("Ketik Amy untuk bercakap dengannya.", "Tap Amy to talk to her.") },
            { TextKeys.TalkAmy, ("Amy", "Amy") },
            { TextKeys.TalkYou, ("Awak", "You") },
            { "talk.open", ("Eh! Kenapa buang sampah tu merata-rata?", "Hey! Did you just throw that on the ground?") },
            { "talk.1", ("Rilekslah! Satu je pun.", "Relax! It's only one piece.") },
            { "talk.1.right", ("Semua cakap macam tu. Kita buang 38,427 tan sampah sehari.", "Everyone says that. We make 38,427 tonnes of waste a day.") },
            { "talk.1.right.answer", ("38,427 tan? Setiap hari?!", "38,427 tonnes? Every single day?!") },
            { "talk.1.wrong1", ("Kalau macam tu, letak saja di tepi tong. Senang nak kutip.", "Then leave it beside a bin, so it's easy to collect.") },
            { "talk.1.wrong1.answer", ("Tepi tong? Tong tu ada kat situ je!", "Beside it? The bin is right there!") },
            { "talk.1.wrong2", ("Kalau kertas tak apa, sebab kertas akan reput.", "One piece of paper is fine, it breaks down. But that's a can!") },
            { "talk.1.wrong2.answer", ("Jadi kertas boleh la buang merata-rata? Saya pun tahu tu salah.", "So I can litter if it's paper? Even I know that's wrong.") },
            { "talk.2", ("Tapi tin ni ada air lagi. Siapa nak kitar semula?", "But there's still some drink in it. Who recycles that?") },
            { "talk.2.right", ("Bilas dulu, lepas tu masukkan dalam Plastik & Logam.", "Rinse it first, then put it in Plastic & Metal.") },
            { "talk.2.right.answer", ("Tu je? Bilas je?", "That's it? Just rinse it?") },
            { "talk.2.wrong1", ("Masukkan saja dalam Plastik & Logam. Nanti diorang basuh.", "Put it in Plastic & Metal. They'll wash it for you.") },
            { "talk.2.wrong1.answer", ("\"Diorang\" tu siapa? Mak saya?", "Who's \"they\"? My mum?") },
            { "talk.2.wrong2", ("Kalau dah kena makanan atau air, tak boleh dikitar semula.", "It's had drink in it, so it goes in General Waste.") },
            { "talk.2.wrong2.answer", ("Memang tak boleh? Kat tong tu ada gambar tin.", "Every drink can has had drink in it. So none get recycled?") },
            { "talk.3", ("Yalah. Saya buang semua dalam satu tong je.", "Fine. I'll just throw everything in one bin.") },
            { "talk.3.right", ("Barang salah buat tong jadi kotor, barang elok pun rosak.", "Wrong items make the bin dirty, and the good ones are lost too.") },
            { "talk.3.right.answer", ("Jadi seorang pemalas boleh rosakkan satu tong? Oh. Sayalah tu.", "So one lazy person ruins the whole bin? Oh. That's me.") },
            { "talk.3.wrong1", ("Tak apa, asalkan kebanyakannya boleh dikitar semula.", "Use a recycling bin, then. At least some of it gets recycled.") },
            { "talk.3.wrong1.answer", ("Kebanyakannya? Bekal saya pun ada dalam tu.", "Even with my leftover curry all over the clean paper?") },
            { "talk.3.wrong2", ("Tak apa kalau semua diikat dalam satu beg dulu.", "Tie it all in one bag first, so the bin stays clean.") },
            { "talk.3.wrong2.answer", ("Lepas tu jadi satu beg besar penuh sampah.", "Clean bin, sure. But it's all still mixed up in the bag!") },
            { "talk.4", ("Kat sini mana ada orang kitar semula.", "Nobody recycles here anyway.") },
            { "talk.4.right", ("Ada je. Kita kitar semula 31.5% sampah pada tahun 2021.", "Some of us do. We recycled 31.5% of our waste in 2021.") },
            { "talk.4.right.answer", ("31.5%? Okey, ada juga orangnya.", "31.5%? Okay, that's not nobody.") },
            { "talk.4.wrong1", ("Ya, tapi tu kalau dekat rumah. Kalau dekat luar, mana-mana tong sampah pun boleh.", "They do, but at home. Outside, any bin is fine.") },
            { "talk.4.wrong1.answer", ("Jadi tin ni bukan lagi tin kalau saya keluar rumah?", "So my can stops being a can when I leave the house?") },
            { "talk.4.wrong2", ("Betul, seorang saja tak boleh ubah apa-apa.", "Give it time. Once more people start, you can join in.") },
            { "talk.4.wrong2.answer", ("Kejap. Bukan awak patut ubah fikiran saya ke?", "What if they're all waiting for me?") },
            { "talk.end", ("Yalah, yalah. Saya masukkan dalam tong. Puas hati?", "Okay, okay. I'll put it in the bin. Happy now?") },
            { "talk.last", ("Dah, dah. Boleh berhenti tepuk tangan.", "You can stop clapping now.") },
        };
    }
}
