using System.Collections.Generic;
using System.IO;
using System.Linq;
using Recreo.Common;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D108 (16–18 Dec 2026): the crumpled cardboard UI, made with Nano Banana 3, one picture per size (the developer's
    /// choice of 13 Dec, agreed in detail on 16 Dec; ArtSource/UI/D108_Cardboard_Prompts.md).
    /// Part 1 (16 Dec): buttons and tick boxes (sheet A).
    /// Part 2 (18 Dec, Antigravity): chips, badges, rows, hover labels (sheet B), title plates (sheet C), crumpled paper
    /// (sheet D), small cards (sheet E) and big cards 1–8.
    ///
    /// - Pictures live in Art/UI/Cardboard/Cb_<Kind>_<W>x<H>.png (and Cb_Button_Square / Cb_Card_Square), cut at 1.5 ×
    ///   game size by ArtSource/UI/cut_d108_sheet.ps1, neutral grey (~235/255) and tinted in Unity;
    /// - Every matched Image draws Simple (no stretching or tiling); kraft surfaces take CardboardKitTool.KraftTint,
    ///   paper surfaces take CardboardKitTool.PaperTint, tinted boxes (green/blue/red/gold) keep their tints;
    /// - Dynamic-width pieces (TitlePlate, StarPlate, main menu Tooltip, town HintChip) get CrumpledWidthPicker so they
    ///   pick the smallest fixed-width picture that fits their text in either language without stretching;
    /// - Runtime colour fields on RecyclingGuideView, GuideCardView and LeaderboardRowView are updated to match the grey
    ///   cardboard sprites;
    /// - Out of scope (untouched): chalkboard skill check, sliders, dark tooltips (SkipHold, item Bubble, AchievementToast),
    ///   bin Highlight, Recycling Guide SelectedFrame and BinPill, and the unused base UI_Button prefab.
    ///
    /// Changes are made only where a value differs, so prefab instances keep inheriting and running it again changes
    /// nothing. Run CardboardKitTool's Apply the cardboard look (D72) and Cardboard Freeze buttons before this, not
    /// after: they put the kit's drawn boxes back. Recreo → Tools → UI kit → Crumpled cardboard UI (D108).
    public static class CrumpledCardboardTool
    {
        internal const string Folder = UiKitTool.UiFolder + "Cardboard/";
        const float SizeSlack = 4f;                       // UI units a face may differ from its picture's size
        const float SquareMin = 60f, SquareMax = 116f;    // Cb_Button_Square: tick boxes (64) to Back buttons (112)
        const float CardSquareMin = 170f, CardSquareMax = 210f; // Cb_Card_Square: item card (190)
        const float AspectSlack = 0.025f;                 // 2.5 % aspect tolerance for shared card pictures (SettingsCard, DetailPopup)

        [MenuItem("Recreo/Tools/UI kit/Crumpled cardboard UI (D108)")]
        static void ApplyMenu() => Debug.Log("Crumpled cardboard UI: " + ApplyAll(false));

        [MenuItem("Recreo/Tools/UI kit/Report what the crumpled cardboard UI would change")]
        static void ReportMenu() => Debug.Log("Crumpled cardboard UI (dry run): " + ApplyAll(true));

        class Pictures
        {
            public readonly List<(Vector2 size, Sprite sprite)> buttons = new();
            public readonly List<(Vector2 size, Sprite sprite)> chips = new();
            public readonly List<(Vector2 size, Sprite sprite)> cards = new();
            public readonly List<(Vector2 size, Sprite sprite)> papers = new();
            public readonly List<CrumpledWidthPicker.Option> plateOptions = new();
            public readonly List<CrumpledWidthPicker.Option> tabOptions = new();
            public readonly List<CrumpledWidthPicker.Option> hoverOptions = new();
            public readonly List<CrumpledWidthPicker.Option> hintOptions = new();
            public Sprite buttonSquare, cardSquare, logoPlate, hintBannerPaper;
            public Sprite box, card, cardboard, paper;
            public readonly SortedDictionary<string, int> unmatched = new();
            public readonly List<string> log = new();
        }

        /// Applies the D108 pictures to every prefab under Assets/_Project and every scene in Assets/_Project/Scenes,
        /// then reopens the scene that was open. With dryRun nothing is saved; the report lists what would change.
        public static string ApplyAll(bool dryRun)
        {
            var pictures = Load(out var missing);
            if (pictures == null) return "missing: " + missing;
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";
            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();

            foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Project" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var n = ApplyTo(root, pictures, Path.GetFileNameWithoutExtension(path), dryRun);
                    if (n == 0) continue;
                    if (!dryRun) PrefabUtility.SaveAsPrefabAsset(root, path);
                    report.Add($"{Path.GetFileNameWithoutExtension(path)} {n}");
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            foreach (var path in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/_Project/Scenes" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p))
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var fresh = Load(out _);
                fresh.log.AddRange(pictures.log);
                foreach (var u in pictures.unmatched) fresh.unmatched[u.Key] = u.Value;
                pictures = fresh;
                var n = scene.GetRootGameObjects().Sum(r => ApplyTo(r, pictures, scene.name, dryRun));
                if (n == 0) continue;
                if (!dryRun) EditorSceneManager.SaveScene(scene);
                report.Add($"{scene.name} {n}");
            }
            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            foreach (var line in pictures.log) Debug.Log("[Crumpled] " + line);
            var left = pictures.unmatched.Count == 0 ? "" : "; no picture for " + string.Join(", ", pictures.unmatched.Select(u => $"{u.Key} ×{u.Value}"));
            var summary = (report.Count == 0 ? "nothing to change" : "changed " + string.Join(", ", report)) + left;
            return dryRun
                ? summary + " (dry run: nothing saved)\n" + string.Join("\n", pictures.log.GroupBy(l => l.Substring(l.IndexOf('→') + 2)).OrderBy(g => g.Key)
                    .Select(g => g.Key + ": " + string.Join(", ", g.Select(l => l.Substring(0, l.IndexOf(' '))))))
                : summary;
        }

        static Pictures Load(out string missing)
        {
            var p = new Pictures
            {
                box = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Box.png"),
                card = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Card.png"),
                cardboard = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Cardboard.png"),
                paper = UiKitTool.LoadSprite(UiKitTool.UiFolder + "Px_Paper.png"),
            };

            void LoadKind(string prefix, List<(Vector2 size, Sprite sprite)> target, ref Sprite square)
            {
                foreach (var path in Directory.GetFiles(Folder, prefix + "*.png").Select(f => f.Replace('\\', '/')))
                {
                    var sprite = UiKitTool.LoadSprite(path);
                    if (sprite == null) continue;
                    var tail = Path.GetFileNameWithoutExtension(path).Substring(prefix.Length);
                    if (tail == "Square") { square = sprite; continue; }
                    var parts = tail.Split('x');
                    if (parts.Length == 2 && int.TryParse(parts[0], out var w) && int.TryParse(parts[1], out var h))
                        target.Add((new Vector2(w, h), sprite));
                }
            }

            Sprite unused = null;
            LoadKind("Cb_Button_", p.buttons, ref p.buttonSquare);
            LoadKind("Cb_Chip_", p.chips, ref unused);
            LoadKind("Cb_Card_", p.cards, ref p.cardSquare);
            LoadKind("Cb_Paper_", p.papers, ref unused);

            var plates = new List<(Vector2 size, Sprite sprite)>();
            LoadKind("Cb_Plate_", plates, ref unused);
            foreach (var (s, sp) in plates.OrderBy(x => x.size.x))
            {
                if (Mathf.Abs(s.y - 253f) <= 2f) p.logoPlate = sp;
                else
                {
                    p.plateOptions.Add(new CrumpledWidthPicker.Option { width = s.x, height = s.y, sprite = sp });
                    if (s.x <= 930f)
                        p.tabOptions.Add(new CrumpledWidthPicker.Option { width = Mathf.Round(s.x * (64f / s.y)), height = 64f, sprite = sp });
                }
            }
            foreach (var (s, sp) in p.chips.OrderBy(x => x.size.x))
            {
                if (Mathf.Abs(s.y - 50f) <= 1f)
                    p.hoverOptions.Add(new CrumpledWidthPicker.Option { width = s.x, height = s.y, sprite = sp });
                if (Mathf.Abs(s.y - 70f) <= 1f && s.x >= 1100f)
                    p.hintOptions.Add(new CrumpledWidthPicker.Option { width = s.x, height = s.y, sprite = sp });
            }
            p.hintBannerPaper = p.papers.FirstOrDefault(x => Mathf.Abs(x.size.x - 560f) <= 1f && Mathf.Abs(x.size.y - 260f) <= 1f).sprite;

            var gaps = new List<string>();
            if (p.box == null) gaps.Add("Px_Box");
            if (p.card == null) gaps.Add("Px_Card");
            if (p.cardboard == null) gaps.Add("Px_Cardboard");
            if (p.paper == null) gaps.Add("Px_Paper");
            if (p.buttonSquare == null) gaps.Add(Folder + "Cb_Button_Square.png");
            if (p.buttons.Count == 0) gaps.Add(Folder + "Cb_Button_<W>x<H>.png");
            missing = string.Join(", ", gaps);
            return gaps.Count == 0 ? p : null;
        }

        static bool IsExcluded(Image image, Pictures p)
        {
            if (image.GetComponentInParent<Slider>(true) != null) return true;
            if (image.GetComponentInParent<Gameplay.SkillCheckPanelView>(true) != null) return true;
            var n = image.name;
            if (n == "Highlight" || n == "SelectedFrame" || n == "BinPill" || n == "SkipHold" || n == "FreezeGlow") return true;
            if (image.transform.parent != null && image.transform.parent.name == "FreezeButton") return true;
            // Item-name bubble (dark ink Px_Box) stays dark; Tutorial/Bubble uses Px_Paper and is in scope.
            if (n == "Bubble" && image.sprite != p.paper && !(image.sprite != null && image.sprite.name.StartsWith("Cb_Paper_"))) return true;
            if (n == "Panel" && image.transform.parent != null && image.transform.parent.name == "AchievementToast") return true;
            if (n == "UI_Button" && image.transform.parent == null) return true;
            return false;
        }

        static Sprite MatchExact(Vector2 size, List<(Vector2 size, Sprite sprite)> list)
        {
            foreach (var (s, sprite) in list)
                if (Mathf.Abs(size.x - s.x) <= SizeSlack && Mathf.Abs(size.y - s.y) <= SizeSlack) return sprite;
            return null;
        }

        static Sprite MatchAspect(Vector2 size, List<(Vector2 size, Sprite sprite)> list)
        {
            if (size.x < 10f || size.y < 10f) return null;
            var target = size.x / size.y;
            Sprite best = null;
            var bestDiff = AspectSlack;
            foreach (var (s, sprite) in list)
            {
                var diff = Mathf.Abs((s.x / s.y) / target - 1f);
                if (diff < bestDiff) { bestDiff = diff; best = sprite; }
            }
            return best;
        }

        static Sprite ButtonPictureFor(Vector2 size, Pictures p)
        {
            if (Mathf.Abs(size.x - size.y) <= SizeSlack && size.x >= SquareMin && size.x <= SquareMax) return p.buttonSquare;
            return MatchExact(size, p.buttons) ?? MatchExact(size, p.cards);
        }

        static Sprite BoardPictureFor(Vector2 size, Pictures p)
        {
            if (Mathf.Abs(size.x - size.y) <= SizeSlack && size.x >= CardSquareMin && size.x <= CardSquareMax && p.cardSquare != null)
                return p.cardSquare;
            return MatchExact(size, p.cards)
                ?? MatchExact(size, p.chips)
                ?? MatchAspect(size, p.cards);
        }

        static Sprite PaperPictureFor(Image image, Vector2 size, Pictures p)
        {
            var exact = MatchExact(size, p.papers);
            if (exact != null) return exact;
            if ((image.name == "UI_HintBanner" || image.name == "HintBanner") && p.hintBannerPaper != null)
                return p.hintBannerPaper;
            return null;
        }

        static bool ApplySimple(Image image, Sprite picture, Color colour, bool dryRun, Pictures p, string where, string note = "")
        {
            if (image.sprite == picture && image.type == Image.Type.Simple && image.color == colour && !image.preserveAspect) return false;
            var oldName = image.sprite != null ? image.sprite.name : "none";
            if (!dryRun)
            {
                image.sprite = picture;
                image.type = Image.Type.Simple;
                image.preserveAspect = false;
                image.color = colour;
                image.pixelsPerUnitMultiplier = 1f;
                UiKitTool.Mark(image);
            }
            p.log.Add($"{where}:{image.name} {oldName} → {picture.name}{note}");
            return true;
        }

        static int ApplyPicker(Image image, List<CrumpledWidthPicker.Option> allOptions, bool capToParent, bool dryRun, Pictures p, string where)
        {
            if (allOptions == null || allOptions.Count == 0) return 0;
            var options = allOptions;
            if (capToParent && image.transform.parent is RectTransform parentRt)
            {
                var pw = parentRt.rect.width;
                if (pw > 100f && pw < 1400f)
                {
                    var fitting = allOptions.Where(o => o.width <= pw - 20f).ToList();
                    if (fitting.Count == 0) fitting.Add(allOptions[0]);
                    options = fitting;
                }
            }

            var fromKraft = image.sprite == p.card || image.sprite == p.cardboard;
            var colour = fromKraft ? CardboardKitTool.KraftTint(image.color.a) : image.color;

            var picker = image.GetComponent<CrumpledWidthPicker>();
            var fitter = image.GetComponent<ContentSizeFitter>();
            var layout = image.GetComponent<HorizontalLayoutGroup>();
            var label = image.GetComponentInChildren<TMP_Text>(true);
            var parentHasLayout = image.transform.parent != null && image.transform.parent.GetComponent<LayoutGroup>() != null;

            var optionsMatch = picker != null && picker.Options != null && picker.Options.Length == options.Count;
            if (optionsMatch)
            {
                for (var i = 0; i < options.Count; i++)
                    if (picker.Options[i].sprite != options[i].sprite || !Mathf.Approximately(picker.Options[i].width, options[i].width) || !Mathf.Approximately(picker.Options[i].height, options[i].height))
                    { optionsMatch = false; break; }
            }
            var fitterNeedsChange = fitter != null && (fitter.horizontalFit != ContentSizeFitter.FitMode.Unconstrained || fitter.verticalFit != ContentSizeFitter.FitMode.Unconstrained);
            var needsLayoutElem = parentHasLayout && image.GetComponent<LayoutElement>() == null;
            var spriteAlreadyCrumpled = CardboardKitTool.IsCrumpled(image.sprite) && options.Any(o => o.sprite == image.sprite);

            if (optionsMatch && !fitterNeedsChange && !needsLayoutElem && spriteAlreadyCrumpled && image.type == Image.Type.Simple && image.color == colour)
                return 0;

            var oldName = image.sprite != null ? image.sprite.name : "none";
            if (!dryRun)
            {
                if (picker == null) picker = image.gameObject.AddComponent<CrumpledWidthPicker>();
                var so = new SerializedObject(picker);
                var arr = so.FindProperty("options");
                arr.arraySize = options.Count;
                for (var i = 0; i < options.Count; i++)
                {
                    var el = arr.GetArrayElementAtIndex(i);
                    el.FindPropertyRelative("width").floatValue = options[i].width;
                    el.FindPropertyRelative("height").floatValue = options[i].height;
                    el.FindPropertyRelative("sprite").objectReferenceValue = options[i].sprite;
                }
                so.FindProperty("label").objectReferenceValue = label;
                so.ApplyModifiedPropertiesWithoutUndo();

                if (fitter != null)
                {
                    fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                    fitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
                    UiKitTool.Mark(fitter);
                }
                if (parentHasLayout && image.GetComponent<LayoutElement>() == null)
                    image.gameObject.AddComponent<LayoutElement>();

                // Single-label plates / tooltips / hints: let the label fill the inner width so auto-size prevents any
                // long Malay string from overflowing past the fixed-width cardboard edge.
                if (layout != null && label != null)
                {
                    var activeChildren = 0;
                    for (var i = 0; i < image.transform.childCount; i++)
                        if (image.transform.GetChild(i).gameObject.activeSelf) activeChildren++;
                    if (activeChildren == 1)
                    {
                        layout.childControlWidth = true;
                        layout.childForceExpandWidth = true;
                        UiKitTool.Mark(layout);
                        if (!label.enableAutoSizing)
                        {
                            label.fontSizeMax = label.fontSize;
                            label.fontSizeMin = Mathf.Min(22f, label.fontSize);
                            label.enableAutoSizing = true;
                            UiKitTool.Mark(label);
                        }
                    }
                }

                image.type = Image.Type.Simple;
                image.preserveAspect = false;
                image.color = colour;
                image.pixelsPerUnitMultiplier = 1f;
                picker.Refresh();
                UiKitTool.Mark(image);
                UiKitTool.Mark(picker);
                UiKitTool.Mark(image.rectTransform);
                if (image.TryGetComponent<LayoutElement>(out var le)) UiKitTool.Mark(le);
            }
            var targetDesc = options.Count == 1 ? options[0].sprite.name : $"{options[0].sprite.name}..{options[options.Count - 1].sprite.name}";
            p.log.Add($"{where}:{image.name} {oldName} → {targetDesc} (picker{(fromKraft ? ", kraft tint" : "")})");
            return 1;
        }

        static int ApplyTo(GameObject root, Pictures p, string where, bool dryRun)
        {
            var changes = 0;
            var handled = new HashSet<Image>();

            // 1. Buttons and toggles (sheet A + 230x272 card button from sheet E).
            var faces = new HashSet<Image>();
            foreach (var button in root.GetComponentsInChildren<Button>(true))
                if (button.targetGraphic is Image image) faces.Add(image);
            foreach (var toggle in root.GetComponentsInChildren<Toggle>(true))
                if (toggle.targetGraphic is Image image) faces.Add(image);

            foreach (var image in faces)
            {
                handled.Add(image);
                if (IsExcluded(image, p)) continue;
                var s = image.sprite;
                var fromCard = s == p.card || s == p.cardboard;
                var crumpled = CardboardKitTool.IsCrumpled(s);
                if (!(s == p.box || fromCard || crumpled)) continue;
                if (image.transform.parent != null && image.transform.parent.name == "Tabs" && p.tabOptions.Count > 0)
                {
                    changes += ApplyPicker(image, p.tabOptions, capToParent: false, dryRun, p, where);
                    continue;
                }
                var size = image.rectTransform.rect.size;
                var picture = ButtonPictureFor(size, p);
                if (picture == null)
                {
                    var key = $"{Mathf.RoundToInt(size.x)}x{Mathf.RoundToInt(size.y)} ({s.name})";
                    p.unmatched[key] = p.unmatched.TryGetValue(key, out var c) ? c + 1 : 1;
                    continue;
                }
                var colour = fromCard ? CardboardKitTool.KraftTint(image.color.a) : image.color;
                if (ApplySimple(image, picture, colour, dryRun, p, where, fromCard ? " (kraft tint)" : "")) changes++;
            }

            // 2. All other cardboard, plate, chip, tooltip and paper images.
            foreach (var image in root.GetComponentsInChildren<Image>(true))
            {
                if (handled.Contains(image)) continue;
                var s = image.sprite;
                if (s == null) continue;
                var isKit = s == p.box || s == p.card || s == p.cardboard || s == p.paper || CardboardKitTool.IsCrumpled(s);
                if (!isKit) continue;
                if (IsExcluded(image, p)) continue;

                // 2a. Main menu logo plate (863x253, with TapeLeft / TapeRight / Arrows).
                // Disable ContentSizeFitter and lock sizeDelta to 863x253: the 1.5x sprite (1294x380) otherwise makes
                // Image.preferredWidth/Height win over HorizontalLayoutGroup and enlarges the logo by 1.5x.
                if (image.name == "TitlePlate" && (image.transform.Find("TapeLeft") != null || (image.transform.parent != null && image.transform.parent.name == "MainMenuCanvas")))
                {
                    if (p.logoPlate == null) continue;
                    var fromKraft = s == p.card || s == p.cardboard;
                    var colour = fromKraft ? CardboardKitTool.KraftTint(image.color.a) : image.color;
                    var logoSize = new Vector2(863f, 253f);
                    var csf = image.GetComponent<ContentSizeFitter>();
                    var csfNeedsChange = csf != null && (csf.horizontalFit != ContentSizeFitter.FitMode.Unconstrained || csf.verticalFit != ContentSizeFitter.FitMode.Unconstrained);
                    var sizeNeedsChange = (image.rectTransform.sizeDelta - logoSize).sqrMagnitude > 1f;
                    var imgChanged = ApplySimple(image, p.logoPlate, colour, dryRun, p, where, fromKraft ? " (kraft tint)" : "");
                    if (csfNeedsChange || sizeNeedsChange)
                    {
                        if (!dryRun)
                        {
                            if (csf != null)
                            {
                                csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                                csf.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
                                UiKitTool.Mark(csf);
                            }
                            image.rectTransform.sizeDelta = logoSize;
                            UiKitTool.Mark(image.rectTransform);
                        }
                        if (!imgChanged) p.log.Add($"{where}:{image.name} {s.name} → {p.logoPlate.name} (size 863x253)");
                        changes++;
                    }
                    else if (imgChanged) changes++;
                    continue;
                }

                // 2b. Dynamic-width TitlePlate and StarPlate (4 fixed widths).
                if (image.name == "TitlePlate" || image.name == "StarPlate")
                {
                    changes += ApplyPicker(image, p.plateOptions, capToParent: true, dryRun, p, where);
                    continue;
                }

                // 2c. Main menu hover tooltips (3 fixed widths).
                if (image.name == "Tooltip")
                {
                    changes += ApplyPicker(image, p.hoverOptions, capToParent: false, dryRun, p, where);
                    continue;
                }

                // 2d. Town bottom hint bar (2 fixed widths: 1200x70, 1400x70).
                if (image.name == "HintChip")
                {
                    changes += ApplyPicker(image, p.hintOptions, capToParent: false, dryRun, p, where);
                    continue;
                }

                // 2e. Crumpled paper pieces (sheet D).
                if (s == p.paper || s.name.StartsWith("Cb_Paper_"))
                {
                    var size = image.rectTransform.rect.size;
                    var picture = PaperPictureFor(image, size, p);
                    if (picture == null)
                    {
                        var key = $"{Mathf.RoundToInt(size.x)}x{Mathf.RoundToInt(size.y)} ({s.name})";
                        p.unmatched[key] = p.unmatched.TryGetValue(key, out var c) ? c + 1 : 1;
                        continue;
                    }
                    var fromPaper = s == p.paper;
                    var colour = fromPaper ? CardboardKitTool.PaperTint(image.color.a) : image.color;
                    if (ApplySimple(image, picture, colour, dryRun, p, where, fromPaper ? " (paper tint)" : "")) changes++;
                    continue;
                }

                // 2f. Fixed-size cards, chips, badges and list rows.
                {
                    var size = image.rectTransform.rect.size;
                    var picture = BoardPictureFor(size, p);
                    if (picture == null)
                    {
                        var key = $"{Mathf.RoundToInt(size.x)}x{Mathf.RoundToInt(size.y)} ({s.name})";
                        p.unmatched[key] = p.unmatched.TryGetValue(key, out var c) ? c + 1 : 1;
                        continue;
                    }
                    var fromKraft = s == p.card || s == p.cardboard;
                    var colour = fromKraft ? CardboardKitTool.KraftTint(image.color.a) : image.color;
                    if (ApplySimple(image, picture, colour, dryRun, p, where, fromKraft ? " (kraft tint)" : "")) changes++;
                }
            }

            // 3. Runtime colour/sprite fields on views that tint grey cardboard sprites at run time.
            var kraft = CardboardKitTool.KraftTint(1f);
            var lockedBoard = CardboardKitTool.TrackTint(1f);
            var rowHighlight = CardboardKitTool.TintFor(new Color32(0xEB, 0xCA, 0x82, 255), 1f);

            foreach (var guide in root.GetComponentsInChildren<RecyclingGuide.RecyclingGuideView>(true))
            {
                var so = new SerializedObject(guide);
                var open = so.FindProperty("openTabSprite");
                var closed = so.FindProperty("closedTabSprite");
                var closedColour = so.FindProperty("closedTabColor");
                if (open == null || closed == null || closedColour == null) continue;
                var dirty = false;
                if (open.objectReferenceValue != p.buttonSquare) { open.objectReferenceValue = p.buttonSquare; dirty = true; }
                if (closed.objectReferenceValue != p.buttonSquare) { closed.objectReferenceValue = p.buttonSquare; dirty = true; }
                if (closedColour.colorValue != kraft) { closedColour.colorValue = kraft; dirty = true; }
                if (dirty)
                {
                    if (!dryRun) { so.ApplyModifiedPropertiesWithoutUndo(); UiKitTool.Mark(guide); }
                    changes++;
                    p.log.Add($"{where}:RecyclingGuideView tabs → {p.buttonSquare.name}, closed tabs kraft");
                }
            }

            foreach (var cardView in root.GetComponentsInChildren<RecyclingGuide.GuideCardView>(true))
            {
                var so = new SerializedObject(cardView);
                var unlocked = so.FindProperty("unlockedBackground");
                var locked = so.FindProperty("lockedBackground");
                if (unlocked == null || locked == null) continue;
                var dirty = false;
                if (unlocked.colorValue != kraft) { unlocked.colorValue = kraft; dirty = true; }
                if (locked.colorValue != lockedBoard) { locked.colorValue = lockedBoard; dirty = true; }
                if (dirty)
                {
                    if (!dryRun) { so.ApplyModifiedPropertiesWithoutUndo(); UiKitTool.Mark(cardView); }
                    changes++;
                    p.log.Add($"{where}:GuideCardView backgrounds → kraft / locked board");
                }
            }

            foreach (var rowView in root.GetComponentsInChildren<Leaderboard.LeaderboardRowView>(true))
            {
                var so = new SerializedObject(rowView);
                var normal = so.FindProperty("normalColor");
                var highlight = so.FindProperty("highlightColor");
                if (normal == null || highlight == null) continue;
                var dirty = false;
                if (normal.colorValue != kraft) { normal.colorValue = kraft; dirty = true; }
                if (highlight.colorValue != rowHighlight) { highlight.colorValue = rowHighlight; dirty = true; }
                if (dirty)
                {
                    if (!dryRun) { so.ApplyModifiedPropertiesWithoutUndo(); UiKitTool.Mark(rowView); }
                    changes++;
                    p.log.Add($"{where}:LeaderboardRowView colours → kraft / warm gold highlight");
                }
            }

            return changes;
        }
    }
}
