using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Town;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D91 (9 Dec 2026): the walkable town's name chips, in place of the spots' 3D signposts (the developer: the signs
    /// were "the default AI way" to mark a level; of three options they chose chips: "Let's try C first").
    /// In the open MainMenu scene it:
    ///  1. removes each spot's Sign (and its Label) and, through TownTapAreaTool, the sign's two tap areas (Props_Town.fbx
    ///     keeps its Spot_Sign; nothing else uses it);
    ///  2. gives each spot a ChipAnchor just above its litter pile (made once; move it in the Scene view to move the chip;
    ///     running the tool again keeps the place);
    ///  3. builds Screen_Town/TownCanvas/SpotChips with one chip per spot (Chip_Campus, Chip_Kitchen, Chip_GotongRoyong,
    ///     Chip_Challenge): since D92 (10 Dec 2026) a torn paper strip button (Paper_Strip, sliced so its torn edges stay
    ///     whole as it grows with the name) with the name in Permanent Marker, then three stars, or a trophy and the best
    ///     score, straight on the paper (since D97's look check, 13 Dec 2026: the ink pill under them went, the developer:
    ///     "remove the black ui, it doesn't look nice"); no level number and no lock (a chip shows only once its level is open);
    ///     each tilted a degree or so (Tilts); a WorldPointFollower
    ///     keeps it over its anchor, sliding clear of the star plate, the hint and Back; wires
    ///     TownSpotView → Chip. The chips are rebuilt each run (their text in Malay, placed as the town camera sees them
    ///     from the start point, so they can be seen and edited in Edit Mode with Screen_Town switched on);
    ///  4. writes the string town.hint in both tables (Malay drafts);
    ///  5. rebakes the walking area if a sign was removed (its pole had made a hole in it) and saves the scene.
    /// Recreo → Tools → Town → Build spot name chips (MainMenu, open scene). TownTool's Build town calls it last.
    public static class TownChipTool
    {
        const float AnchorAbovePile = 0.3f;              // metres above the pile's highest point
        static readonly Vector2 ChipOffset = new(0f, 6f); // canvas units: the chip's foot a little above the anchor
        // degrees, Level 1, 2, 3, then the corner: each chip a little crooked, like a sticker stuck on by hand (the
        // developer, 9 Dec 2026: the game must not look AI-made; an even row of straight labels is one of the tells)
        static readonly float[] Tilts = { -1.5f, 1.2f, -0.8f, 1.5f };

        // V's palette (CardboardKitTool, GAME_SYSTEMS §10.11)
        // D97: on the paper itself an earned star (and the trophy) is a dark gold, 3.0:1 on the paper's #E6E1D6 (the kit's
        // gold #E8B23E is 1.5:1 there), and a star not yet earned is the ink, faint (the developer's choice F, 13 Dec 2026)
        static readonly Color32 Ink = new(0x2A, 0x1D, 0x11, 255), PaperGold = new(0xB0, 0x74, 0x14, 255),
            StarOff = new(0x2A, 0x1D, 0x11, 77);

        class Kit
        {
            public Sprite paper, star, trophy;
            public TMP_FontAsset marker, bold;
            public RectTransform[] keepClear;   // the star plate, the hint chip, Back: a chip slides clear of them
        }

        [MenuItem("Recreo/Tools/Town/Build spot name chips (MainMenu, open scene)")]
        static void Menu() => Debug.Log("Spot name chips: " + Build(true));

        public static string Build(bool save)
        {
            var town = GameObject.Find("Dioramas/Diorama_Menu/Town");
            if (town == null) return "Open the MainMenu scene first (Dioramas/Diorama_Menu/Town missing).";
            var hud = Object.FindFirstObjectByType<TownHudView>(FindObjectsInactive.Include);
            var installer = Object.FindFirstObjectByType<TownInstaller>(FindObjectsInactive.Include);
            if (hud == null || installer == null) return "Screen_Town's TownHudView or TownInstaller is missing (run Build town first).";
            var installerSo = new SerializedObject(installer);
            var cam = installerSo.FindProperty("townCamera").objectReferenceValue as Camera;
            var config = installerSo.FindProperty("config").objectReferenceValue as TownConfig;
            if (cam == null || config == null) return "TownInstaller → Town Camera or Config is empty.";

            var k = new Kit
            {
                paper = UiKitTool.LoadSprite(BinChipTool.PaperPath),
                star = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_IconStar.png"),
                trophy = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_IconTrophy.png"),
                marker = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(MenuLogoTool.LogoFont),
                bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(UiKitTool.BodyBoldFont),
            };
            if (k.paper == null || k.star == null || k.trophy == null)
                return "A sprite is missing (Paper_Strip, Px_IconStar or Px_IconTrophy).";
            if (k.marker == null || k.bold == null) return "A font asset is missing (PermanentMarker SDF or PatrickHand SDF).";
            k.keepClear = new[] { "StarPlate", "HintChip", "BackButton" }
                .Select(n => hud.transform.Find(n) as RectTransform).Where(t => t != null).ToArray();

            var stringsError = UiKitTool.SetStrings(new Dictionary<string, (string ms, string en)>
            {
                { TextKeys.TownHint, ("Ketik jalan untuk berjalan. Ketik nama tempat untuk ke sana.",
                                      "Tap the street to walk. Tap a place's name to go there.") },
            });
            if (stringsError != null) return stringsError;
            var malayTable = AssetDatabase.LoadAssetAtPath<StringTable>("Assets/_Project/Data/Localization/StringTable_ms.asset");
            var malay = malayTable != null ? malayTable.ToDictionary() : new Dictionary<string, string>();

            // the chips' layer: under everything else on the town's canvas (the hint, the star plate, Back, the card)
            var canvas = (RectTransform)hud.transform;
            var rootTr = canvas.Find("SpotChips") as RectTransform;
            if (rootTr == null)
            {
                rootTr = new GameObject("SpotChips", typeof(RectTransform)).GetComponent<RectTransform>();
                rootTr.SetParent(canvas, false);
            }
            rootTr.gameObject.layer = canvas.gameObject.layer;
            rootTr.anchorMin = Vector2.zero;
            rootTr.anchorMax = Vector2.one;
            rootTr.pivot = new Vector2(0.5f, 0.5f);
            rootTr.offsetMin = rootTr.offsetMax = Vector2.zero;
            rootTr.localScale = Vector3.one;
            rootTr.localRotation = Quaternion.identity;
            rootTr.SetSiblingIndex(0);

            var preview = PreviewCamera(town.transform, config);
            var report = new List<string>();
            var removedSigns = 0;
            try
            {
                var spots = town.GetComponentsInChildren<TownSpotView>(true).OrderBy(s => s.IsChallenge ? 99 : s.LevelNumber).ToArray();
                for (var i = 0; i < spots.Length; i++)
                {
                    var spot = spots[i];
                    var sign = spot.transform.Find("Sign");
                    if (sign != null)
                    {
                        Object.DestroyImmediate(sign.gameObject);
                        removedSigns++;
                    }
                    TownTapAreaTool.Fit(spot);
                    var anchor = Anchor(spot, out var made);
                    var name = malay.TryGetValue(spot.NameKey, out var n) ? n : spot.name;
                    var chip = Chip(rootTr, spot, anchor, cam, k, name, preview);
                    chip.transform.localRotation = Quaternion.Euler(0f, 0f, Tilts[i % Tilts.Length]);
                    TownTool.Set(spot, "chip", chip);
                    report.Add($"{chip.name} over {anchor.name}{(made ? " (new)" : "")}");
                }
            }
            finally
            {
                if (preview != null) Object.DestroyImmediate(preview.gameObject);
            }

            var rebake = "";
            var walk = town.transform.Find("TownWalk");
            if (removedSigns > 0 && walk != null && walk.TryGetComponent<NavMeshSurface>(out var surface))
            {
                surface.BuildNavMesh();
                TownTool.SaveNavMesh(surface);
                rebake = $"; walking area rebaked ({NavMesh.CalculateTriangulation().indices.Length / 3} triangles)";
            }

            EditorUtility.SetDirty(hud);
            if (save)
            {
                EditorSceneManager.MarkSceneDirty(town.scene);
                EditorSceneManager.SaveScene(town.scene);
            }
            return $"{report.Count} chips ({string.Join(", ", report)}); {removedSigns} signs removed{rebake}" + (save ? "; scene saved." : ".");
        }

        // A spot's ChipAnchor: made once just above the middle of its litter pile; later runs keep where it was put.
        static Transform Anchor(TownSpotView spot, out bool made)
        {
            var t = spot.transform.Find("ChipAnchor");
            made = t == null;
            if (!made) return t;
            t = new GameObject("ChipAnchor").transform;
            t.SetParent(spot.transform, false);
            t.gameObject.layer = spot.gameObject.layer;
            var at = spot.transform.position + Vector3.up * 1.1f;
            var mess = spot.transform.Find("Mess");
            if (mess != null && mess.TryGetComponent<Renderer>(out var pile))
            {
                var b = pile.bounds;   // the pile's own renderer only (its Tidy_ child lies round it on the ground)
                at = new Vector3(b.center.x, b.max.y + AnchorAbovePile, b.center.z);
            }
            t.position = at;
            t.localRotation = Quaternion.identity;
            return t;
        }

        // A camera where the town screen's camera stands when the player is at the start point (TownInstaller.ApplyCamera),
        // to save each chip where it will first be seen. Destroyed after the build.
        static Camera PreviewCamera(Transform town, TownConfig config)
        {
            var start = town.Find("StartPoint");
            if (start == null) return null;
            var go = new GameObject("ChipPreviewCamera") { hideFlags = HideFlags.HideAndDontSave };
            var c = go.AddComponent<Camera>();
            c.enabled = false;
            c.fieldOfView = config.FieldOfView;
            c.aspect = 16f / 9f;
            go.transform.position = start.position + config.CameraOffset;
            var look = config.AimOffset - config.CameraOffset;
            if (look.sqrMagnitude > 0.01f) go.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
            return c;
        }

        static TownSpotChipView Chip(RectTransform parent, TownSpotView spot, Transform anchor, Camera cam, Kit k, string name,
            Camera preview)
        {
            var objectName = "Chip_" + spot.name.Replace("Spot_", "");
            var old = parent.Find(objectName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup),
                typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0f);   // its foot on the point, so it stands above the pile
            var card = go.GetComponent<Image>();
            card.sprite = k.paper;
            card.type = Image.Type.Sliced;
            card.pixelsPerUnitMultiplier = 2.5f;   // the torn edges at 16 x 12 units, the paper itself about 80 units tall
            card.raycastTarget = true;
            var layout = go.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(24, 26, 12, 14);
            layout.spacing = 12f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            var fit = go.GetComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var group = go.GetComponent<CanvasGroup>();
            group.alpha = 1f;
            group.interactable = group.blocksRaycasts = true;

            var button = go.AddComponent<Button>();
            button.targetGraphic = card;
            button.transition = Selectable.Transition.None;   // HoverFeedback scales it instead, like the kit's buttons
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            go.AddComponent<UiClickSound>();
            go.AddComponent<HoverFeedback>();   // no shadow or outline: the paper's own torn edge and shading (D92)

            // the place's name, hand-written in marker on the paper
            var label = Text("Name", rt, k.marker, 34f, Ink, TextAlignmentOptions.MidlineLeft);
            label.text = name;

            // the stars, or the trophy and the best score, straight on the paper in dark gold (D97: no ink pill)
            var starRow = Row("Stars", rt);
            var stars = new Image[3];
            for (var i = 0; i < stars.Length; i++) stars[i] = Icon("Star" + (i + 1), starRow.transform, k.star, PaperGold, 34f);
            var bestRow = Row("Best", rt);
            Icon("Trophy", bestRow.transform, k.trophy, PaperGold, 34f);
            // D96: Patrick Hand in its drawn bold (was Archivo Bold 28); D97: in ink, like the name
            var bestScore = Text("Score", bestRow.transform, k.bold, UiKitTool.BodySize(28f), Ink, TextAlignmentOptions.MidlineLeft);
            bestScore.fontStyle |= FontStyles.Bold;
            bestScore.text = "0";

            var follower = go.AddComponent<WorldPointFollower>();
            var fso = new SerializedObject(follower);
            fso.FindProperty("target").objectReferenceValue = anchor;
            fso.FindProperty("worldCamera").objectReferenceValue = cam;
            fso.FindProperty("offset").vector2Value = ChipOffset;
            fso.FindProperty("group").objectReferenceValue = group;
            var clear = fso.FindProperty("keepClearOf");
            clear.arraySize = k.keepClear.Length;
            for (var i = 0; i < k.keepClear.Length; i++) clear.GetArrayElementAtIndex(i).objectReferenceValue = k.keepClear[i];
            fso.ApplyModifiedPropertiesWithoutUndo();

            var view = go.AddComponent<TownSpotChipView>();
            var vso = new SerializedObject(view);
            vso.FindProperty("button").objectReferenceValue = button;
            vso.FindProperty("nameLabel").objectReferenceValue = label;
            vso.FindProperty("starRow").objectReferenceValue = starRow.gameObject;
            var starList = vso.FindProperty("stars");
            starList.arraySize = stars.Length;
            for (var i = 0; i < stars.Length; i++) starList.GetArrayElementAtIndex(i).objectReferenceValue = stars[i];
            vso.FindProperty("starEarned").colorValue = PaperGold;
            vso.FindProperty("starEmpty").colorValue = StarOff;
            vso.FindProperty("bestRow").objectReferenceValue = bestRow.gameObject;
            vso.FindProperty("bestScore").objectReferenceValue = bestScore;
            vso.ApplyModifiedPropertiesWithoutUndo();

            // Edit Mode: every chip open, so all four can be seen and edited; the game hides the locked ones (D92)
            view.Show(name, new SpotChip(SpotChipStatus.Open, 0));
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
            PlaceForEditMode(rt, anchor, preview);
            return view;
        }

        // Saves the chip where the town camera first sees its anchor (kept inside the screen, so all four can be seen
        // when Screen_Town is switched on in Edit Mode). In Play the WorldPointFollower moves it every frame.
        static void PlaceForEditMode(RectTransform chip, Transform anchor, Camera preview)
        {
            var area = ((RectTransform)chip.parent).rect;
            if (area.width < 1f || area.height < 1f) area = new Rect(-960f, -540f, 1920f, 1080f);
            var at = preview != null ? preview.WorldToViewportPoint(anchor.position) : new Vector3(0.5f, 0.5f, 1f);
            var x = Mathf.Clamp(at.x, 0.1f, 0.9f);
            var y = Mathf.Clamp(at.y, 0.12f, 0.8f);
            chip.localPosition = new Vector3(area.xMin + x * area.width + ChipOffset.x, area.yMin + y * area.height + ChipOffset.y, 0f);
        }

        // A row on the paper (the stars, or the trophy and the score). Until D97 it was a small ink pill (Px_Box).
        static RectTransform Row(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var row = go.GetComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset(2, 2, 0, 0);
            row.spacing = 4f;
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            return (RectTransform)go.transform;
        }

        static Image Icon(string name, Transform parent, Sprite sprite, Color color, float size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.color = color;
            image.raycastTarget = false;
            var le = go.GetComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = size;
            le.minHeight = le.preferredHeight = size;
            return image;
        }

        static TextMeshProUGUI Text(string name, Transform parent, TMP_FontAsset font, float size, Color color, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }
    }
}
