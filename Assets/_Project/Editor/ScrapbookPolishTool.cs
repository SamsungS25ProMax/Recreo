using System.Collections.Generic;
using System.Linq;
using Recreo.Common;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.EditorTools
{
    /// D109 (18 Dec 2026, Antigravity): Batch 1 UI scrapbook & visual polish.
    /// - Adds CardboardFaceVariant to repeated cardboard items (Recycling Guide cards, Achievement rows,
    ///   Leaderboard rows, and Recycling Guide category tabs) so adjacent items do not show clone-stamped creases.
    /// - Sets dark ink-brown silhouette colour on locked Recycling Guide cards and the Detail Popup.
    /// - Pins FactPanel and MistakesPanel on UI_ResultsPanel with cream masking tape matching the Main Menu logo.
    /// - Gives UI_ResultsPanel stars a crisp ink outline and playful hand-stuck tilt.
    /// Idempotent: only changes values that differ and saves only modified prefabs/scenes.
    /// Recreo → Tools → UI kit → Scrapbook UI polish (D109).
    public static class ScrapbookPolishTool
    {
        const string GuideCardPrefab = "Assets/_Project/Prefabs/UI/UI_GuideCard.prefab";
        const string AchievementRowPrefab = "Assets/_Project/Prefabs/UI/UI_AchievementRow.prefab";
        const string LeaderboardRowPrefab = "Assets/_Project/Prefabs/UI/UI_LeaderboardRow.prefab";
        const string ResultsPanelPrefab = "Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab";
        const string HintBannerPrefab = "Assets/_Project/Prefabs/UI/UI_HintBanner.prefab";
        const string MainMenuScene = "Assets/_Project/Scenes/MainMenu.unity";
        const string GameplayScene = "Assets/_Project/Scenes/Gameplay.unity";
        const string ChallengeScene = "Assets/_Project/Scenes/Challenge.unity";
        const string PlayFieldConfigPath = "Assets/_Project/Data/Config/PlayFieldConfig.asset";
        const string SquareCardboardPath = CrumpledCardboardTool.Folder + "Cb_Button_Square.png";

        static readonly Color LockedSilhouette = new(0.23f, 0.17f, 0.11f, 0.82f);
        static readonly Color32 TapeColour = new(0xF3, 0xE3, 0xB5, 224); // matches MenuLogoTool (#F3E3B5 at 88 %)
        static readonly Color32 StarOutlineColour = new(0x3A, 0x27, 0x16, 215);
        static readonly Vector2 StarOutlineDistance = new(3.5f, -3.5f);
        static readonly float[] StarTilts = { 6f, -2f, -7f };
        // D110: Freeze button cardboard integration colours (frost-white snowflake with deep icy-blue ink outline).
        static readonly Color32 FreezeChargingIcon = new(0x43, 0x3B, 0x2D, 150);
        static readonly Color32 FreezeReadyIcon = new(0xF0, 0xF8, 0xFF, 255);
        static readonly Color32 FreezeIconOutline = new(0x1D, 0x3E, 0x5C, 210);
        static readonly Vector2 FreezeIconOutlineDistance = new(2f, -2f);
        static readonly Color32 FreezeLiquidTint = new(0x6C, 0xB2, 0xEA, 0xF5);
        static readonly Color32 FreezeSurfaceTint = new(0xEB, 0xF7, 0xFF, 0xFF);
        static readonly Color32 FreezeRimGlow = new(0xB8, 0xE6, 0xFF, 0xD8);
        const float FreezeGlowScale = 1.13f;

        [MenuItem("Recreo/Tools/UI kit/Scrapbook UI polish (D109)")]
        static void ApplyMenu() => Debug.Log("Scrapbook UI polish: " + ApplyAll(false));

        [MenuItem("Recreo/Tools/UI kit/Report what scrapbook UI polish would change")]
        static void ReportMenu() => Debug.Log("Scrapbook UI polish (dry run): " + ApplyAll(true));

        public static string ApplyAll(bool dryRun)
        {
            if (EditorSceneManager.GetSceneManagerSetup().Any(s => EditorSceneManager.GetSceneByPath(s.path).isDirty))
                return "the open scene has unsaved changes: save it first";

            var openScene = EditorSceneManager.GetActiveScene().path;
            var report = new List<string>();

            EditPrefab(GuideCardPrefab, "UI_GuideCard", dryRun, report, root =>
            {
                var n = 0;
                var bg = root.transform.Find("Background");
                if (bg != null) n += EnsureVariant(bg.gameObject, 0.5f, null, dryRun);
                var view = root.GetComponent<RecyclingGuide.GuideCardView>();
                if (view != null) n += SetColourField(view, "lockedSilhouetteColor", LockedSilhouette, dryRun);
                return n;
            });

            EditPrefab(AchievementRowPrefab, "UI_AchievementRow", dryRun, report, root =>
                EnsureVariant(root, 0f, null, dryRun));

            EditPrefab(LeaderboardRowPrefab, "UI_LeaderboardRow", dryRun, report, root =>
                EnsureVariant(root, 0f, null, dryRun));

            EditPrefab(ResultsPanelPrefab, "UI_ResultsPanel", dryRun, report, root =>
            {
                var n = 0;
                var fact = root.transform.Find("Card/FactPanel") as RectTransform;
                if (fact != null)
                {
                    n += EnsureTape(fact, "TapeLeft", new Vector2(0f, 1f), new Vector2(30f, -4f), new Vector2(108f, 30f), -9f, dryRun);
                    n += EnsureTape(fact, "TapeRight", new Vector2(1f, 1f), new Vector2(-30f, 0f), new Vector2(108f, 30f), 8f, dryRun);
                }

                var mistakes = root.transform.Find("Card/Report/MistakesPanel") as RectTransform;
                if (mistakes != null)
                    n += EnsureTape(mistakes, "TapeTop", new Vector2(0.5f, 1f), new Vector2(0f, 4f), new Vector2(126f, 32f), -2.5f, dryRun);

                var starsRoot = root.transform.Find("Card/Stars");
                if (starsRoot != null)
                {
                    for (var i = 0; i < StarTilts.Length; i++)
                    {
                        var star = starsRoot.Find($"Star{i + 1}") as RectTransform;
                        if (star != null) n += EnsureStarPolish(star, StarTilts[i], dryRun);
                    }
                }
                return n;
            });

            EditPrefab(HintBannerPrefab, "UI_HintBanner", dryRun, report, root =>
                PolishHintBanner(root, dryRun));

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuScene) != null)
            {
                var scene = EditorSceneManager.OpenScene(MainMenuScene, OpenSceneMode.Single);
                var n = 0;
                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (var guide in root.GetComponentsInChildren<RecyclingGuide.RecyclingGuideView>(true))
                    {
                        n += SetColourField(guide, "lockedSilhouetteColor", LockedSilhouette, dryRun);
                        var tabs = guide.transform.Find("Tabs");
                        if (tabs != null)
                        {
                            for (var i = 0; i < tabs.childCount; i++)
                                n += EnsureVariant(tabs.GetChild(i).gameObject, 0f, i, dryRun);
                        }
                    }
                }
                if (n > 0)
                {
                    if (!dryRun) EditorSceneManager.SaveScene(scene);
                    report.Add($"MainMenu {n}");
                }
            }

            // D110: Integrate Freeze button liquid, snowflake icon, countdown label and frost rim with Cb_Button_Square.
            var cfg = AssetDatabase.LoadAssetAtPath<Data.PlayFieldConfig>(PlayFieldConfigPath);
            if (cfg != null)
            {
                var cn = 0;
                cn += SetColourField(cfg, "freezeLiquidColor", FreezeLiquidTint, dryRun);
                cn += SetColourField(cfg, "freezeSurfaceColor", FreezeSurfaceTint, dryRun);
                cn += SetColourField(cfg, "freezeReadyGlowColor", FreezeRimGlow, dryRun);
                if (cn > 0)
                {
                    if (!dryRun) AssetDatabase.SaveAssets();
                    report.Add($"PlayFieldConfig {cn}");
                }
            }

            foreach (var scenePath in new[] { GameplayScene, ChallengeScene })
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null) continue;
                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                var square = UiKitTool.LoadSprite(SquareCardboardPath);
                var n = 0;
                if (square != null)
                {
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        foreach (var hud in root.GetComponentsInChildren<Gameplay.HudView>(true))
                        {
                            n += PolishFreezeButton(hud, square, dryRun);
                            n += PolishHudLabels(hud, dryRun);
                        }
                        foreach (var hint in root.GetComponentsInChildren<Gameplay.HintView>(true))
                            n += PositionHintBanner(hint, dryRun);
                    }
                }
                if (n > 0)
                {
                    if (!dryRun) EditorSceneManager.SaveScene(scene);
                    report.Add($"{scene.name} {n}");
                }
            }

            if (!string.IsNullOrEmpty(openScene)) EditorSceneManager.OpenScene(openScene, OpenSceneMode.Single);
            var summary = report.Count == 0 ? "nothing to change" : "changed " + string.Join(", ", report);
            return dryRun ? summary + " (dry run: nothing saved)" : summary;
        }

        static void EditPrefab(string path, string label, bool dryRun, List<string> report, System.Func<GameObject, int> apply)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) return;
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var n = apply(root);
                if (n == 0) return;
                if (!dryRun) PrefabUtility.SaveAsPrefabAsset(root, path);
                report.Add($"{label} {n}");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static int EnsureVariant(GameObject target, float maxTilt, int? staticIndex, bool dryRun)
        {
            var variant = target.GetComponent<CardboardFaceVariant>();
            if (variant == null)
            {
                if (!dryRun)
                {
                    variant = target.AddComponent<CardboardFaceVariant>();
                    ApplyVariantSettings(variant, maxTilt, staticIndex);
                }
                return 1;
            }

            var so = new SerializedObject(variant);
            var mtProp = so.FindProperty("maxTilt");
            var needs = !Mathf.Approximately(mtProp.floatValue, maxTilt);
            if (staticIndex.HasValue)
            {
                var p = CardboardFaceVariant.PatternFor(staticIndex.Value, maxTilt);
                if (so.FindProperty("flipX").boolValue != p.flipX
                    || so.FindProperty("flipY").boolValue != p.flipY
                    || !Mathf.Approximately(so.FindProperty("shade").floatValue, p.shade)
                    || !Mathf.Approximately(so.FindProperty("tiltDegrees").floatValue, p.tiltDegrees))
                    needs = true;
            }
            if (!needs) return 0;
            if (!dryRun) ApplyVariantSettings(variant, maxTilt, staticIndex);
            return 1;
        }

        static void ApplyVariantSettings(CardboardFaceVariant variant, float maxTilt, int? staticIndex)
        {
            var so = new SerializedObject(variant);
            so.FindProperty("maxTilt").floatValue = maxTilt;
            if (staticIndex.HasValue)
            {
                var p = CardboardFaceVariant.PatternFor(staticIndex.Value, maxTilt);
                so.FindProperty("flipX").boolValue = p.flipX;
                so.FindProperty("flipY").boolValue = p.flipY;
                so.FindProperty("shade").floatValue = p.shade;
                so.FindProperty("tiltDegrees").floatValue = p.tiltDegrees;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            UiKitTool.Mark(variant);
        }

        static int SetColourField(Object target, string fieldName, Color expected, bool dryRun)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null) return 0;
            if (ColorsClose(prop.colorValue, expected)) return 0;
            if (!dryRun)
            {
                prop.colorValue = expected;
                so.ApplyModifiedPropertiesWithoutUndo();
                UiKitTool.Mark(target);
            }
            return 1;
        }

        static int PolishFreezeButton(Gameplay.HudView hud, Sprite square, bool dryRun)
        {
            var so = new SerializedObject(hud);
            var button = so.FindProperty("freezeButton")?.objectReferenceValue as Button;
            var liquid = so.FindProperty("freezeLiquid")?.objectReferenceValue as Image;
            var glow = so.FindProperty("freezeGlow")?.objectReferenceValue as Image;
            var iconGo = so.FindProperty("freezeIcon")?.objectReferenceValue as GameObject;
            var label = so.FindProperty("freezeLabel")?.objectReferenceValue as TMPro.TMP_Text;
            if (button == null || liquid == null) return 0;

            var changes = 0;
            var btnRect = (RectTransform)button.transform;

            // 1. Liquid hugs the exact wavy cardboard square (0 inset) so creases and outline carry straight through.
            var lr = liquid.rectTransform;
            var liqMatches = liquid.sprite == square && liquid.type == Image.Type.Simple && !liquid.preserveAspect
                && ColorsClose(liquid.color, Color.white)
                && lr.anchorMin == Vector2.zero && lr.anchorMax == Vector2.one
                && lr.offsetMin.sqrMagnitude < 0.01f && lr.offsetMax.sqrMagnitude < 0.01f;
            if (!liqMatches)
            {
                if (!dryRun)
                {
                    liquid.sprite = square;
                    liquid.type = Image.Type.Simple;
                    liquid.preserveAspect = false;
                    liquid.color = Color.white;
                    liquid.pixelsPerUnitMultiplier = 1f;
                    lr.anchorMin = Vector2.zero;
                    lr.anchorMax = Vector2.one;
                    lr.pivot = new Vector2(0.5f, 0.5f);
                    lr.offsetMin = Vector2.zero;
                    lr.offsetMax = Vector2.zero;
                    UiKitTool.Mark(liquid);
                    UiKitTool.Mark(lr);
                }
                changes++;
            }

            // 2. Snowflake icon: muted dark kraft while charging, frosty ice-white with deep icy ink outline when ready.
            changes += SetColourField(hud, "freezeChargingIcon", FreezeChargingIcon, dryRun);
            changes += SetColourField(hud, "freezeReadyIcon", FreezeReadyIcon, dryRun);

            var icon = iconGo != null ? iconGo.GetComponent<Image>() : null;
            if (icon != null)
            {
                var outline = icon.GetComponent<Outline>();
                var outlineOk = outline != null && ColorsClose(outline.effectColor, FreezeIconOutline)
                    && (outline.effectDistance - FreezeIconOutlineDistance).sqrMagnitude < 0.01f
                    && outline.useGraphicAlpha;
                var iconColorOk = ColorsClose(icon.color, FreezeReadyIcon);
                if (!outlineOk || !iconColorOk)
                {
                    if (!dryRun)
                    {
                        icon.color = FreezeReadyIcon;
                        if (outline == null) outline = icon.gameObject.AddComponent<Outline>();
                        outline.effectColor = FreezeIconOutline;
                        outline.effectDistance = FreezeIconOutlineDistance;
                        outline.useGraphicAlpha = true;
                        UiKitTool.Mark(icon);
                        UiKitTool.Mark(outline);
                    }
                    changes++;
                }
            }

            // 3. Countdown text over icy blue: deep icy ink (crisp without cloning TMP font materials).
            if (label != null)
            {
                var labelColour = new Color32(0x16, 0x32, 0x4A, 255);
                if (!ColorsClose(label.color, labelColour))
                {
                    if (!dryRun)
                    {
                        label.color = labelColour;
                        UiKitTool.Mark(label);
                    }
                    changes++;
                }
            }

            // 4. Ready glow: tight cardboard-shaped frost rim behind the button instead of a wide blurry halo.
            if (glow != null)
            {
                var gr = glow.rectTransform;
                var targetSize = btnRect.sizeDelta * FreezeGlowScale;
                var glowOk = glow.sprite == square && glow.type == Image.Type.Simple && !glow.preserveAspect
                    && (gr.sizeDelta - targetSize).sqrMagnitude < 0.25f
                    && (gr.anchoredPosition - btnRect.anchoredPosition).sqrMagnitude < 0.25f;
                if (!glowOk)
                {
                    if (!dryRun)
                    {
                        glow.sprite = square;
                        glow.type = Image.Type.Simple;
                        glow.preserveAspect = false;
                        glow.pixelsPerUnitMultiplier = 1f;
                        gr.sizeDelta = targetSize;
                        gr.anchoredPosition = btnRect.anchoredPosition;
                        UiKitTool.Mark(glow);
                        UiKitTool.Mark(gr);
                    }
                    changes++;
                }
            }

            return changes;
        }

        internal static int EnsureTape(RectTransform parent, string name, Vector2 corner, Vector2 centre, Vector2 size, float angle, bool dryRun)
        {
            var existing = parent.Find(name) as RectTransform;
            var expectedColour = (Color)TapeColour;
            if (existing != null)
            {
                var img = existing.GetComponent<Image>();
                var le = existing.GetComponent<LayoutElement>();
                var matches = img != null && img.sprite == null && ColorsClose(img.color, expectedColour) && !img.raycastTarget
                    && le != null && le.ignoreLayout
                    && existing.anchorMin == corner && existing.anchorMax == corner
                    && existing.pivot == new Vector2(0.5f, 0.5f)
                    && (existing.anchoredPosition - centre).sqrMagnitude < 0.01f
                    && (existing.sizeDelta - size).sqrMagnitude < 0.01f
                    && Mathf.Abs(Mathf.DeltaAngle(existing.localEulerAngles.z, angle)) < 0.05f;
                if (matches) return 0;
            }

            if (!dryRun)
            {
                RectTransform rt;
                if (existing != null) rt = existing;
                else
                {
                    var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                    go.layer = parent.gameObject.layer;
                    rt = (RectTransform)go.transform;
                    rt.SetParent(parent, false);
                }
                rt.anchorMin = rt.anchorMax = corner;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = centre;
                rt.sizeDelta = size;
                rt.localEulerAngles = new Vector3(0f, 0f, angle);
                rt.localScale = Vector3.one;
                rt.SetAsLastSibling();

                var le = rt.GetComponent<LayoutElement>() ?? rt.gameObject.AddComponent<LayoutElement>();
                le.ignoreLayout = true;

                var img = rt.GetComponent<Image>() ?? rt.gameObject.AddComponent<Image>();
                img.sprite = null;
                img.color = expectedColour;
                img.raycastTarget = false;

                UiKitTool.Mark(rt);
                UiKitTool.Mark(le);
                UiKitTool.Mark(img);
            }
            return 1;
        }

        static int EnsureStarPolish(RectTransform star, float angle, bool dryRun)
        {
            var outline = star.GetComponent<Outline>();
            var expectedColour = (Color)StarOutlineColour;
            var angleOk = Mathf.Abs(Mathf.DeltaAngle(star.localEulerAngles.z, angle)) < 0.05f;
            var outlineOk = outline != null
                && ColorsClose(outline.effectColor, expectedColour)
                && (outline.effectDistance - StarOutlineDistance).sqrMagnitude < 0.01f
                && outline.useGraphicAlpha;
            if (angleOk && outlineOk) return 0;

            if (!dryRun)
            {
                star.localEulerAngles = new Vector3(0f, 0f, angle);
                if (outline == null) outline = star.gameObject.AddComponent<Outline>();
                outline.effectColor = expectedColour;
                outline.effectDistance = StarOutlineDistance;
                outline.useGraphicAlpha = true;
                UiKitTool.Mark(star);
                UiKitTool.Mark(outline);
            }
            return 1;
        }

        static bool ColorsClose(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) < 0.005f && Mathf.Abs(a.g - b.g) < 0.005f
            && Mathf.Abs(a.b - b.b) < 0.005f && Mathf.Abs(a.a - b.a) < 0.005f;

        // D110: keep Hint banner body text cleanly inside the crumpled paper margins with auto-size + cream tape.
        static int PolishHintBanner(GameObject root, bool dryRun)
        {
            var changes = 0;
            var rootRt = (RectTransform)root.transform;
            changes += EnsureTape(rootRt, "TapeTop", new Vector2(0.5f, 1f), new Vector2(0f, 4f), new Vector2(116f, 28f), -2f, dryRun);

            var title = root.transform.Find("Title")?.GetComponent<TMPro.TMP_Text>();
            if (title != null)
            {
                var rt = title.rectTransform;
                var wantPos = new Vector2(0f, -24f);
                var wantSize = new Vector2(-80f, 54f);
                var ok = rt.anchorMin == new Vector2(0f, 1f) && rt.anchorMax == new Vector2(1f, 1f)
                    && rt.pivot == new Vector2(0.5f, 1f)
                    && (rt.anchoredPosition - wantPos).sqrMagnitude < 0.01f
                    && (rt.sizeDelta - wantSize).sqrMagnitude < 0.01f
                    && Mathf.Abs(title.fontSize - 44f) < 0.1f
                    && title.alignment == TMPro.TextAlignmentOptions.Center;
                if (!ok)
                {
                    if (!dryRun)
                    {
                        rt.anchorMin = new Vector2(0f, 1f);
                        rt.anchorMax = new Vector2(1f, 1f);
                        rt.pivot = new Vector2(0.5f, 1f);
                        rt.anchoredPosition = wantPos;
                        rt.sizeDelta = wantSize;
                        title.fontSize = 44f;
                        title.alignment = TMPro.TextAlignmentOptions.Center;
                        UiKitTool.Mark(rt);
                        UiKitTool.Mark(title);
                    }
                    changes++;
                }
            }

            var message = root.transform.Find("Message")?.GetComponent<TMPro.TMP_Text>();
            if (message != null)
            {
                var rt = message.rectTransform;
                var wantMin = new Vector2(44f, 28f);
                var wantMax = new Vector2(-44f, -84f);
                var ok = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one
                    && rt.pivot == new Vector2(0.5f, 0.5f)
                    && (rt.offsetMin - wantMin).sqrMagnitude < 0.01f
                    && (rt.offsetMax - wantMax).sqrMagnitude < 0.01f
                    && message.enableAutoSizing
                    && Mathf.Abs(message.fontSizeMin - 20f) < 0.1f
                    && Mathf.Abs(message.fontSizeMax - 31f) < 0.1f
                    && message.alignment == TMPro.TextAlignmentOptions.Center;
                if (!ok)
                {
                    if (!dryRun)
                    {
                        rt.anchorMin = Vector2.zero;
                        rt.anchorMax = Vector2.one;
                        rt.pivot = new Vector2(0.5f, 0.5f);
                        rt.offsetMin = wantMin;
                        rt.offsetMax = wantMax;
                        message.enableAutoSizing = true;
                        message.fontSizeMin = 20f;
                        message.fontSizeMax = 31f;
                        message.alignment = TMPro.TextAlignmentOptions.Center;
                        UiKitTool.Mark(rt);
                        UiKitTool.Mark(message);
                    }
                    changes++;
                }
            }

            return changes;
        }

        // D110: centre ScoreLabel and LevelLabel inside their kraft cardboard chips and hide the floating italic SettingLabel.
        static int PolishHudLabels(Gameplay.HudView hud, bool dryRun)
        {
            var changes = 0;
            var so = new SerializedObject(hud);
            var score = so.FindProperty("scoreLabel")?.objectReferenceValue as TMPro.TMP_Text;
            var level = so.FindProperty("levelLabel")?.objectReferenceValue as TMPro.TMP_Text;
            var settingProp = so.FindProperty("settingLabel");
            var hudRoot = hud.transform;

            if (score != null)
            {
                var chip = hudRoot.Find("ScoreLabelChip") as RectTransform;
                if (chip != null) changes += CenterLabelInChip(score, chip, 44f, 28f, 48f, dryRun);
            }
            if (level != null)
            {
                var chip = hudRoot.Find("LevelLabelChip") as RectTransform;
                if (chip != null) changes += CenterLabelInChip(level, chip, 36f, 28f, 48f, dryRun);
            }

            // Option B (developer choice, 18 Dec): remove the floating italic SettingLabel from the HUD (the loading card already names the setting).
            var settingObj = (settingProp?.objectReferenceValue as Component)?.gameObject
                ?? hudRoot.Find("SettingLabel")?.gameObject;
            var needsSettingOff = (settingProp != null && settingProp.objectReferenceValue != null)
                || (settingObj != null && settingObj.activeSelf);
            if (needsSettingOff)
            {
                if (!dryRun)
                {
                    if (settingProp != null && settingProp.objectReferenceValue != null)
                    {
                        settingProp.objectReferenceValue = null;
                        so.ApplyModifiedPropertiesWithoutUndo();
                        UiKitTool.Mark(hud);
                    }
                    if (settingObj != null && settingObj.activeSelf)
                    {
                        settingObj.SetActive(false);
                        UiKitTool.Mark(settingObj);
                    }
                }
                changes++;
            }

            return changes;
        }

        static int CenterLabelInChip(TMPro.TMP_Text label, RectTransform chip, float padX, float minFont, float maxFont, bool dryRun)
        {
            var rt = label.rectTransform;
            // Compute the chip's centre in anchored space regardless of chip pivot, lifted 3 px above the bottom cardboard lip.
            var chipCentre = chip.anchoredPosition + new Vector2(
                (0.5f - chip.pivot.x) * chip.sizeDelta.x,
                (0.5f - chip.pivot.y) * chip.sizeDelta.y + 3f);
            var wantSize = new Vector2(Mathf.Max(60f, chip.sizeDelta.x - padX), Mathf.Max(40f, chip.sizeDelta.y - 24f));

            var ok = rt.anchorMin == chip.anchorMin && rt.anchorMax == chip.anchorMax
                && rt.pivot == new Vector2(0.5f, 0.5f)
                && (rt.anchoredPosition - chipCentre).sqrMagnitude < 0.05f
                && (rt.sizeDelta - wantSize).sqrMagnitude < 0.05f
                && label.alignment == TMPro.TextAlignmentOptions.Center
                && label.enableAutoSizing
                && Mathf.Abs(label.fontSizeMin - minFont) < 0.1f
                && Mathf.Abs(label.fontSizeMax - maxFont) < 0.1f
                && label.textWrappingMode == TMPro.TextWrappingModes.NoWrap;
            if (ok) return 0;

            if (!dryRun)
            {
                rt.anchorMin = chip.anchorMin;
                rt.anchorMax = chip.anchorMax;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = chipCentre;
                rt.sizeDelta = wantSize;
                label.alignment = TMPro.TextAlignmentOptions.Center;
                label.enableAutoSizing = true;
                label.fontSizeMin = minFont;
                label.fontSizeMax = maxFont;
                label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
                UiKitTool.Mark(rt);
                UiKitTool.Mark(label);
            }
            return 1;
        }

        // D110: anchor HintBanner top-right clear of both LevelLabelChip (bottom -135) and FreezeButton + frost rim (left -157).
        static int PositionHintBanner(Gameplay.HintView hint, bool dryRun)
        {
            var rt = (RectTransform)hint.transform;
            var wantAnchor = new Vector2(1f, 1f);
            var wantPos = new Vector2(-456f, -286f);
            var ok = rt.anchorMin == wantAnchor && rt.anchorMax == wantAnchor
                && rt.pivot == new Vector2(0.5f, 0.5f)
                && (rt.anchoredPosition - wantPos).sqrMagnitude < 0.05f;
            if (ok) return 0;

            if (!dryRun)
            {
                rt.anchorMin = rt.anchorMax = wantAnchor;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = wantPos;
                UiKitTool.Mark(rt);
            }
            return 1;
        }
    }
}
