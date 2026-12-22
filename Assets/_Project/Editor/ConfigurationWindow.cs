using System.Collections.Generic;
using System.Linq;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEditor;
using UnityEngine;

namespace Recreo.EditorTools
{
    /// Recreo → Configuration: every number the developer may want to tune by hand, in one window (30 Oct 2026). It draws the
    /// normal Inspector of each tuning asset (PlayFieldConfig, VisualEffectsConfig since 3 Nov, the three levels,
    /// ChallengeConfig, ScoringConfig) and of
    /// the item and bin prefabs' animation settings, so it adds no rules of its own. The assets are the single place each value lives; the game reads them while it runs,
    /// so most changes made during Play Mode show at once and are kept when Play stops. Editor only: it is not part of
    /// a build.
    /// Called the Sandbox until 10 Dec 2026, when the developer asked for the name Configuration (D106).
    public class ConfigurationWindow : EditorWindow
    {
        const string DataFolder = "Assets/_Project/Data";
        const string ItemCardPrefab = "Assets/_Project/Prefabs/UI/UI_ItemCard.prefab";
        const string BinPrefab = "Assets/_Project/Prefabs/UI/UI_Bin.prefab";
        static readonly string[] MenuTownProfiles =
        {
            "Assets/_Project/Art/PostProcessing/DioramaPost_Menu.asset",  // the town's bloom, colour and Depth of Field
            "Assets/_Project/Art/PostProcessing/DioramaCalm_Menu.asset",  // the four menu screens' blur and wash
        };
        // Images dropped on a diorama's picture box from outside the project are copied here (10 Nov 2026).
        const string PhotosFolder = "Assets/_Project/Art/Dioramas/Photos";
        // The dioramas that have a picture frame (an object named Photo_* in their Blender scene).
        static readonly string[] PictureDioramas = { "Kitchen" };

        static readonly string[] Tabs = { "Items & 3D", "Visual Effects", "Levels", "Challenge", "Scoring", "Feel", "Menu Look", "Town" };

        readonly Dictionary<Object, Editor> editors = new();
        int tab;
        Vector2 scroll;
        List<PlayFieldConfig> playFields;
        List<VisualEffectsConfig> visualEffects;
        List<DioramaConfig> dioramas;
        List<UiLookConfig> uiLooks;
        List<LevelData> levels;
        List<ChallengeConfig> challenges;
        List<ScoringConfig> scorings;
        List<TownConfig> towns;
        DraggableItemView itemCard;
        BinView bin;

        [MenuItem("Recreo/Configuration (tuning)")]
        static void Open()
        {
            var window = GetWindow<ConfigurationWindow>("Recreo Configuration");
            window.minSize = new Vector2(560f, 480f);
        }

        void OnEnable() => Refresh();
        void OnFocus() => Refresh();
        void OnProjectChange() => Refresh();

        void OnDisable()
        {
            foreach (var editor in editors.Values)
                if (editor != null) DestroyImmediate(editor);
            editors.Clear();
        }

        void Refresh()
        {
            playFields = Find<PlayFieldConfig>();
            visualEffects = Find<VisualEffectsConfig>();
            dioramas = Find<DioramaConfig>();
            uiLooks = Find<UiLookConfig>();
            levels = Find<LevelData>().OrderBy(l => l.LevelNumber).ToList();
            challenges = Find<ChallengeConfig>();
            scorings = Find<ScoringConfig>();
            towns = Find<TownConfig>();
            var cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ItemCardPrefab);
            itemCard = cardPrefab != null ? cardPrefab.GetComponent<DraggableItemView>() : null;
            var binPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BinPrefab);
            bin = binPrefab != null ? binPrefab.GetComponent<BinView>() : null;
        }

        static List<T> Find<T>() where T : Object =>
            AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { DataFolder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToList();

        void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Changes are saved in the assets (also while playing) and can be undone with Ctrl+Z. " +
                "Press Save to write them to disk now. Hover over a field for what it does.",
                MessageType.Info);

            using (new EditorGUILayout.HorizontalScope())
            {
                tab = GUILayout.Toolbar(tab, Tabs);
                if (GUILayout.Button("Save", GUILayout.Width(60))) AssetDatabase.SaveAssets();
            }

            scroll = EditorGUILayout.BeginScrollView(scroll, GUIStyle.none, GUI.skin.verticalScrollbar);
            switch (tab)
            {
                case 0:
                    Help("Item size and spacing, the timer outline and its colours, the 3D items and bins, the lids, the " +
                         "clock warning and the pause before the results. Shared by the levels and Challenge. In Play Mode: " +
                         "spin, outline colours, lids and the clock apply at once; item size, spacing and outline width to " +
                         "the next item; texture sizes and bin framing when the scene starts again.");
                    foreach (var asset in playFields) DrawAsset(asset, true);
                    break;
                case 1:
                    Help("How the 3D items and bins look (D58). Each effect has its own switch: Toon shading (flat bands " +
                         "of light, a rim, a crisp highlight), Studio lighting (a back light and a soft studio reflection on " +
                         "shiny materials), Sharper pictures (each model drawn bigger, then scaled down) and Soft shadows " +
                         "(a soft dark copy behind each item and bin). Play a level or Challenge and switch them to compare: " +
                         "everything applies at once, except Sharper pictures, which reaches the next item (and the bins when " +
                         "the scene starts again). Only the play field has 3D, so the menus don't change.");
                    foreach (var asset in visualEffects)
                    {
                        DrawStyleSettings(asset);
                        DrawAsset(asset, true);
                    }
                    Help("3D backgrounds (dioramas, D66): how often they are drawn at each graphics quality (Pc = High, Medium, Light = Low), bloom and " +
                         "shadows, their motion, and the tilt-shift blur and softening of the picture. Each scene's own " +
                         "colours, haze and lighting are on its materials (Art/Materials/Dioramas/<Name>/), its Sun and its " +
                         "Volume profile (Art/PostProcessing/DioramaPost_<Name>). Applies at once in Play Mode. " +
                         "Fan Speed turns the kitchen's ceiling fan. The kitchen's picture frame takes any image: drop it " +
                         "on the box below.");
                    foreach (var asset in dioramas)
                    {
                        DrawPictureDrop(asset);
                        DrawAsset(asset, true);
                    }
                    // D71 B2 (21 Nov 2026): the main menu draws its town directly, so its tilt-shift, blur and wash are
                    // post-processing on the town's camera instead of the picture's settings above.
                    Help("Main menu town (D71 B2): drawn live, so the tilt-shift above no longer applies to it. Its " +
                         "blur is the Depth of Field in DioramaPost_Menu (Gaussian = lighter, blurs what is far; " +
                         "Bokeh = blurs both near and far, heavier on phones). The blur and cream wash behind Recycling " +
                         "Guide, Achievements, Leaderboard and Settings are DioramaCalm_Menu, faded in with the screen. " +
                         "Changes show at once in Play Mode and in the Game view.");
                    foreach (var path in MenuTownProfiles)
                    {
                        var profile = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.VolumeProfile>(path);
                        if (profile != null) DrawAsset(profile, false); else Help(path + " not found (Recreo → Tools → Rebuild diorama rigs with MainMenu open).");
                    }
                    break;
                case 2:
                    Help("Each level's bins, items, time limit, how many items at once, how long each item lasts before " +
                         "it disappears (Item Lifetime Seconds) and the gap between items. These are the report's numbers " +
                         "(Table 3.2): if you change one on purpose, update ContentTests and DEVELOPMENT_LOG.md too.");
                    foreach (var asset in levels) DrawAsset(asset, false);
                    break;
                case 3:
                    Help("Challenge mode: start time, lives, points, how long items last at the start and at the hardest " +
                         "(Start / Min Lifetime Seconds), the steps, the combo, golden items and how much shorter their " +
                         "life is (Golden Lifetime Factor).");
                    foreach (var asset in challenges) DrawAsset(asset, false);
                    break;
                case 4:
                    Help("Points by attempt, the time bonus and the star thresholds (the report's scoring rules).");
                    foreach (var asset in scorings) DrawAsset(asset, false);
                    break;
                case 5:
                    Help("How an item and a bin move: the grow on hover and drag, the glide back, the shrink into the bin, " +
                         "a missed item's pause and flight, the name bubble, the golden sparkle; the bin's hover size and its " +
                         "points text (rise, time, colours). These live on the two prefabs (UI_ItemCard, UI_Bin), so a change " +
                         "reaches the next item, or the bins when the scene starts again. Leave the Parts references alone.");
                    if (itemCard != null) DrawAsset(itemCard, false); else Help("UI_ItemCard.prefab not found.");
                    if (bin != null) DrawAsset(bin, false); else Help("UI_Bin.prefab not found.");
                    break;
                case 6:
                    Help("How the menu screens look (D59): soft shadows under buttons, cards, rows and titles; a vignette " +
                         "and gradient over the background; the main menu's live 3D bins; and post-processing. Each has its " +
                         "own switch and applies at once in Play Mode (open a menu screen). The post-processing effects " +
                         "themselves (colour adjustments, bloom, vignette) are in the profile below, each with its own " +
                         "checkbox. After rebuilding a menu screen with new art, run Recreo → Tools → Apply menu look to " +
                         "open scene to add the effects to it.");
                    foreach (var asset in uiLooks)
                    {
                        DrawAsset(asset, true);
                        if (asset.PostProfile != null) DrawAsset(asset.PostProfile, false);
                    }
                    break;
                case 7:
                    // 28 Nov 2026: the walkable town (D76, D78), with its border fog (the developer: "make it so I can
                    // adjust the fog in sandbox mode")
                    Help("The walkable town (Play → Journey): walking, the camera, when a spot counts as clean, the bus shelter's poster (drop an image on the box) and the " +
                         "border fog that closes the world (Border fog: Half Length along the street, Near Edge toward " +
                         "the camera, Fade, Strength). The fog changes at once in Play Mode with the town open; in Edit " +
                         "Mode, tick Preview In Edit Mode on Dioramas/Diorama_Menu/Town → TownBorderFog (MainMenu scene) " +
                         "to see it in the Scene view. The camera's numbers apply the next time the town opens.");
                    foreach (var asset in towns)
                    {
                        DrawPosterDrop(asset);
                        DrawAsset(asset, true);
                    }
                    break;
            }
            EditorGUILayout.EndScrollView();
        }

        static void Help(string text) => EditorGUILayout.HelpBox(text, MessageType.None);

        // A drop box for each diorama that has a picture frame (10 Nov 2026): drop an image from the Project window, or
        // a file from a Windows folder (it is copied into Art/Dioramas/Photos first). The image goes into that
        // diorama's look (DioramaConfig → Each diorama's look → Picture); the rig crops it to fill the frame.
        void DrawPictureDrop(DioramaConfig config)
        {
            var so = new SerializedObject(config);
            var looks = so.FindProperty("looks");
            for (var i = 0; i < looks.arraySize; i++)
            {
                var look = looks.GetArrayElementAtIndex(i);
                var diorama = look.FindPropertyRelative("diorama").stringValue;
                if (!PictureDioramas.Contains(diorama)) continue;
                var picture = look.FindPropertyRelative("picture");

                EditorGUILayout.Space(6);
                EditorGUILayout.LabelField($"{diorama}: the picture in the frame", EditorStyles.boldLabel);
                var box = GUILayoutUtility.GetRect(0f, 52f, GUILayout.ExpandWidth(true));
                var current = picture.objectReferenceValue;
                GUI.Box(box, current != null
                    ? $"Showing \"{current.name}\". Drop another image here to replace it."
                    : "Drop an image here (from the Project window, or a file from a Windows folder). Empty = the painted landscape.",
                    EditorStyles.helpBox);

                var evt = Event.current;
                if ((evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform) && box.Contains(evt.mousePosition))
                {
                    var texture = DragAndDrop.objectReferences.OfType<Texture2D>().FirstOrDefault();
                    var file = texture == null ? DragAndDrop.paths.FirstOrDefault(IsImage) : null;
                    if (texture != null || file != null)
                    {
                        DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                        if (evt.type == EventType.DragPerform)
                        {
                            DragAndDrop.AcceptDrag();
                            if (texture == null) texture = ImportPhoto(file);
                            if (texture != null) picture.objectReferenceValue = texture;
                        }
                        evt.Use();
                    }
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.PropertyField(picture);
                    if (GUILayout.Button("Clear", GUILayout.Width(60))) picture.objectReferenceValue = null;
                }
                EditorGUILayout.PropertyField(look.FindPropertyRelative("pictureZoom"));
                EditorGUILayout.PropertyField(look.FindPropertyRelative("pictureOffset"));
            }
            so.ApplyModifiedProperties();
        }

        // A drop box for the bus shelter's poster in the walkable town (28 Nov 2026, the developer: "Add an option in
        // sandbox tuning for adding an image to this poster placeholder at bus stop"): TownConfig → Bus Stop Poster,
        // shown by TownPosterView on Town_Walk/Poster_BusStop. Same rules as the kitchen's frame above.
        void DrawPosterDrop(TownConfig config)
        {
            var so = new SerializedObject(config);
            var picture = so.FindProperty("busStopPoster");
            if (picture == null) return;
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Campus Bus Stop: the poster on the bus shelter", EditorStyles.boldLabel);
            var box = GUILayoutUtility.GetRect(0f, 52f, GUILayout.ExpandWidth(true));
            var current = picture.objectReferenceValue;
            GUI.Box(box, current != null
                ? $"Showing \"{current.name}\". Drop another image here to replace it."
                : "Drop an image here (from the Project window, or a file from a Windows folder). Empty = the placeholder poster.",
                EditorStyles.helpBox);
            var evt = Event.current;
            if ((evt.type == EventType.DragUpdated || evt.type == EventType.DragPerform) && box.Contains(evt.mousePosition))
            {
                var texture = DragAndDrop.objectReferences.OfType<Texture2D>().FirstOrDefault();
                var file = texture == null ? DragAndDrop.paths.FirstOrDefault(IsImage) : null;
                if (texture != null || file != null)
                {
                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();
                        if (texture == null) texture = ImportPhoto(file);
                        if (texture != null) picture.objectReferenceValue = texture;
                    }
                    evt.Use();
                }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.PropertyField(picture);
                if (GUILayout.Button("Clear", GUILayout.Width(60))) picture.objectReferenceValue = null;
            }
            EditorGUILayout.PropertyField(so.FindProperty("posterZoom"));
            EditorGUILayout.PropertyField(so.FindProperty("posterOffset"));
            so.ApplyModifiedProperties();
        }

        static bool IsImage(string path)
        {
            var extension = System.IO.Path.GetExtension(path).ToLowerInvariant();
            return extension is ".png" or ".jpg" or ".jpeg";
        }

        // An image already in the project is used where it is; a file from outside is copied into the photos folder.
        static Texture2D ImportPhoto(string file)
        {
            var path = file.Replace('\\', '/');
            if (!path.StartsWith("Assets/"))
            {
                if (!AssetDatabase.IsValidFolder("Assets/_Project/Art/Dioramas")) AssetDatabase.CreateFolder("Assets/_Project/Art", "Dioramas");
                if (!AssetDatabase.IsValidFolder(PhotosFolder)) AssetDatabase.CreateFolder("Assets/_Project/Art/Dioramas", "Photos");
                var target = AssetDatabase.GenerateUniqueAssetPath($"{PhotosFolder}/{System.IO.Path.GetFileName(path)}");
                System.IO.File.Copy(file, target);
                AssetDatabase.ImportAsset(target);
                path = target;
            }
            // The crop slides inside the image, so its edges must not repeat.
            if (AssetImporter.GetAtPath(path) is TextureImporter importer && importer.wrapMode != TextureWrapMode.Clamp)
            {
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        // The selected toon style's own settings (4 Nov 2026), at the top of the Visual Effects tab: its Pixel Size
        // and every value of its shader, drawn by the template material's own Inspector. A change reaches every model
        // at once in Play Mode (ModelStage.RefreshStyles makes fresh copies of the template); it is saved in the
        // template material (Art/Materials/ToonStyles/), like every other Configuration change.
        void DrawStyleSettings(VisualEffectsConfig config)
        {
            var style = config.SelectedStyle;
            if (style == null) return;

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField($"Selected style settings: {style.Name}", EditorStyles.boldLabel);
            Help("The style picked in Selected Style below. Pick another style there to see its settings. Recreo Toon's " +
                 "bands, rim and highlight are under Toon shading. Changes show at once in Play Mode and are kept.");

            var so = new SerializedObject(config);
            var pixel = so.FindProperty("styles")?.GetArrayElementAtIndex(config.SelectedStyleIndex)?.FindPropertyRelative("pixelSize");
            if (pixel != null)
            {
                so.Update();
                EditorGUILayout.PropertyField(pixel, new GUIContent("Pixel Size",
                    "The intentional low resolution: blocks this many texels of a normal-size picture wide. 1 = off " +
                    "(smooth). Lower = less pixelated."));
                so.ApplyModifiedProperties();
            }

            var template = style.Template;
            if (template == null)
            {
                Help("This style has no template material: the models keep their own materials.");
                return;
            }
            if (!editors.TryGetValue(template, out var editor) || editor == null)
            {
                editor = Editor.CreateEditor(template);
                editors[template] = editor;
            }
            if (editor is not MaterialEditor materialEditor) return;

            // The shader's values as a plain list (the material's full Inspector, with its header and preview, doesn't
            // draw inside this window's scroll view). Hidden and per-renderer values (the picture) are left out.
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField($"{template.name} ({template.shader.name})", EditorStyles.miniBoldLabel);
                if (GUILayout.Button("Select", GUILayout.Width(60)))
                {
                    Selection.activeObject = template;
                    EditorGUIUtility.PingObject(template);
                }
            }
            EditorGUI.BeginChangeCheck();
            materialEditor.SetDefaultGUIWidths();
            // Values each model puts in its own copy (its picture and colour, and for this project's shaders every
            // URP Lit value, e.g. smoothness and the see-through settings) would change nothing here, so they are hidden.
            var perModel = new HashSet<string>(style.TextureProperties);
            perModel.UnionWith(style.ColorProperties);
            if (style.CopyAllProperties)
                perModel.UnionWith(new[] { "_BaseMap", "_BaseColor", "_Smoothness", "_Cutoff", "_AlphaClip", "_Surface",
                    "_SrcBlend", "_DstBlend", "_SrcBlendAlpha", "_DstBlendAlpha", "_ZWrite", "_Cull" });
            foreach (var property in MaterialEditor.GetMaterialProperties(new Object[] { template }))
            {
                if ((property.propertyFlags & (UnityEngine.Rendering.ShaderPropertyFlags.HideInInspector |
                                               UnityEngine.Rendering.ShaderPropertyFlags.PerRendererData)) != 0) continue;
                if (perModel.Contains(property.name)) continue;
                materialEditor.ShaderProperty(property, property.displayName);
            }
            EditorGUIUtility.labelWidth = 0f;
            EditorGUIUtility.fieldWidth = 0f;
            if (EditorGUI.EndChangeCheck()) ModelStage.RefreshStyles();
        }

        void DrawAsset(Object asset, bool canReset)
        {
            EditorGUILayout.Space(6);
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(asset is Component ? $"{asset.name} ({asset.GetType().Name})" : asset.name,
                    EditorStyles.boldLabel);
                if (GUILayout.Button("Select", GUILayout.Width(60)))
                {
                    Selection.activeObject = asset;
                    EditorGUIUtility.PingObject(asset);
                }
                // Only for assets whose defaults in code are the shipped values (PlayFieldConfig, VisualEffectsConfig);
                // a level's defaults would wipe its item list.
                if (canReset && GUILayout.Button("Reset to defaults", GUILayout.Width(120)) &&
                    EditorUtility.DisplayDialog("Reset to defaults",
                        $"Put every value in {asset.name} back to the values the game shipped with?", "Reset", "Cancel"))
                {
                    ResetToDefaults(asset);
                }
            }

            if (!editors.TryGetValue(asset, out var editor) || editor == null)
            {
                editor = Editor.CreateEditor(asset);
                editors[asset] = editor;
            }
            editor.OnInspectorGUI();
        }

        static void ResetToDefaults(Object asset)
        {
            var defaults = CreateInstance(asset.GetType());
            var assetName = asset.name; // CopySerialized also copies the (empty) name, which must match the file
            // An asset reference has no default in code (the toon shader, the menus' post profile), so it is kept.
            var toonShader = asset is VisualEffectsConfig look ? look.ToonShader : null;
            var postProfile = asset is UiLookConfig ui ? ui.PostProfile : null;
            Undo.RecordObject(asset, "Reset to defaults");
            EditorUtility.CopySerialized(defaults, asset);
            asset.name = assetName;
            if (toonShader != null || postProfile != null)
            {
                var so = new SerializedObject(asset);
                if (toonShader != null) so.FindProperty("toonShader").objectReferenceValue = toonShader;
                if (postProfile != null) so.FindProperty("postProfile").objectReferenceValue = postProfile;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            DestroyImmediate(defaults);
            EditorUtility.SetDirty(asset);
        }
    }
}
