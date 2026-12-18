using System.Collections.Generic;
using System.Linq;
using Recreo.Town;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Recreo.EditorTools
{
    /// The tap areas of the walkable town's spots (2 Dec 2026, Iteration 65). Until then each spot had one invisible box,
    /// 3.6 m wide and 1.9 m tall, round its pile and sign. The town camera looks down at a slant, so a tap on the paving
    /// just behind a pile passed through the top of that box first and walked the player to the front of the pile (the
    /// developer's bug report). Now each spot has small boxes round what can be seen:
    ///  - TapArea_Pile: a convex mesh collider made from the litter pile's own mesh (its convex hull, the heap's shape
    ///    with the hollows filled), so a tap on paving that can be seen behind the heap misses it. A box round the
    ///    pile was tried first: its top corners stood above the heap's sloping edges and still hid about a metre of
    ///    paving behind it (TownSpotView → Tap Area; switched off once the spot is clean);
    ///  - Marker/TapArea: the bobbing "!" (it moves with it), in TownSpotView → More Tap Areas.
    /// Until D91 (9 Dec 2026) the sign's board and pole had two more (TapArea_SignBoard, TapArea_SignPole); the signs
    /// were removed (the names are on the town screen's chips, which walk the player to the spot themselves), and Fit
    /// removes any left. All are triggers on the Diorama3D layer; the walking area is baked from render meshes, so they
    /// don't change where the player can walk.
    /// Recreo → Tools → Town → Fit spot tap areas (MainMenu, open scene). Safe to run again: it measures the models each
    /// time, so run it after a pile model changes. TownTool's Build town calls Fit for each spot it builds.
    public static class TownTapAreaTool
    {
        static readonly Vector3 MarkerSize = new(0.6f, 1.05f, 0.35f); // metres, round the "!"

        public const string PileName = "TapArea_Pile";
        public const string BoardName = "TapArea_SignBoard";
        public const string PoleName = "TapArea_SignPole";
        public const string MarkerName = "TapArea";

        [MenuItem("Recreo/Tools/Town/Fit spot tap areas (MainMenu, open scene)")]
        static void Menu() => Debug.Log("Spot tap areas: " + FitAll(true));

        public static string FitAll(bool save)
        {
            var spots = Object.FindObjectsByType<TownSpotView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (spots.Length == 0) return "no TownSpotView in the open scene (open MainMenu)";
            var notes = spots.OrderBy(s => s.name).Select(s => s.name + ": " + Fit(s)).ToList();
            if (save)
            {
                var scene = spots[0].gameObject.scene;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            return string.Join("; ", notes) + (save ? "; scene saved" : "");
        }

        /// Fits one spot's tap areas and wires them to its TownSpotView. Returns a short report.
        internal static string Fit(TownSpotView view)
        {
            var root = view.transform;
            var layer = view.gameObject.layer;
            // the old single box on the spot's root (Iteration 50) is replaced
            foreach (var old in root.GetComponents<BoxCollider>()) Object.DestroyImmediate(old);

            var report = new List<string>();
            MeshCollider pile = null;
            var mess = root.Find("Mess");
            if (mess != null && mess.TryGetComponent<MeshFilter>(out var messMesh) && messMesh.sharedMesh != null)
            {
                pile = Hull(root, mess, messMesh.sharedMesh, layer);
                var size = messMesh.sharedMesh.bounds.size;
                size.Scale(mess.lossyScale);
                report.Add($"pile hull {size.x:0.00} × {size.y:0.00} × {size.z:0.00} m");
            }
            else report.Add("NO pile mesh (Mess)");

            var more = new List<Collider>();
            // D91 (9 Dec 2026): the signposts are gone, and with them the board's and pole's tap areas
            foreach (var gone in new[] { BoardName, PoleName })
            {
                var left = root.Find(gone);
                if (left == null) continue;
                Object.DestroyImmediate(left.gameObject);
                report.Add("removed " + gone);
            }

            var marker = root.Find("Marker");
            if (marker != null)
            {
                var old = marker.Find(MarkerName);
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var go = new GameObject(MarkerName) { layer = layer };
                go.transform.SetParent(marker, false);
                var box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                var scale = marker.lossyScale;
                box.size = new Vector3(MarkerSize.x / Safe(scale.x), MarkerSize.y / Safe(scale.y), MarkerSize.z / Safe(scale.z));
                // centred on the glyph (the text's mesh), so it covers the "!" whatever the text's alignment
                if (marker.TryGetComponent<Renderer>(out var glyph) && glyph.bounds.size.sqrMagnitude > 0f)
                    box.center = go.transform.InverseTransformPoint(glyph.bounds.center);
                more.Add(box);
                report.Add("marker");
            }

            var so = new SerializedObject(view);
            so.FindProperty("tapArea").objectReferenceValue = pile;
            var list = so.FindProperty("moreTapAreas");
            list.arraySize = more.Count;
            for (var i = 0; i < more.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = more[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return string.Join(", ", report);
        }

        // A convex trigger made from the pile's mesh, on a child of the spot's root placed exactly where Mess is (not on
        // Mess itself, so the pile model stays a plain model). Convex because Unity's triggers must be convex.
        static MeshCollider Hull(Transform root, Transform mess, Mesh mesh, int layer)
        {
            var tr = root.Find(PileName);
            var go = tr != null ? tr.gameObject : new GameObject(PileName);
            go.layer = layer;
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(mess.position, mess.rotation);
            var rs = root.lossyScale;
            var ms = mess.lossyScale;
            go.transform.localScale = new Vector3(ms.x / Safe(rs.x), ms.y / Safe(rs.y), ms.z / Safe(rs.z));
            foreach (var old in go.GetComponents<BoxCollider>()) Object.DestroyImmediate(old); // the first try's box
            if (!go.TryGetComponent<MeshCollider>(out var hull)) hull = go.AddComponent<MeshCollider>();
            hull.sharedMesh = mesh;
            hull.convex = true;
            hull.isTrigger = true;
            return hull;
        }

        static float Safe(float v) => Mathf.Max(0.001f, Mathf.Abs(v));
    }
}
