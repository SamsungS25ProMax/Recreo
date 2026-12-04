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
    ///  - TapArea_SignBoard and TapArea_SignPole: the sign's board (2.0–2.8 m up) and its pole (a 0.3 m square from the
    ///    ground to the board, in the middle of the sign's base plate);
    ///  - Marker/TapArea: the bobbing "!" (it moves with it).
    /// The last three go in TownSpotView → More Tap Areas. All are triggers on the Diorama3D layer; the walking area is
    /// baked from render meshes, so they don't change where the player can walk.
    /// Recreo → Tools → Town → Fit spot tap areas (MainMenu, open scene). Safe to run again: it measures the models each
    /// time, so run it after a pile or sign model changes. TownTool's Build town calls Fit for each spot it builds.
    public static class TownTapAreaTool
    {
        const float BoardSplit = 1.9f;     // sign vertices higher than this (above the spot's root) are the board
        const float BoardPad = 0.06f;
        const float BoardMinDepth = 0.3f;  // the board is 0.16 m thick: a little deeper is easier to hit
        const float PoleWidth = 0.3f;      // the pole is 0.17 m thick: 0.3 m is easier to tap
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
            var sign = root.Find("Sign");
            if (sign != null && sign.TryGetComponent<MeshFilter>(out var signMesh) && signMesh.sharedMesh != null &&
                LocalBounds(root, signMesh, v => v.y > BoardSplit, out var board))
            {
                var bmin = board.min - Vector3.one * BoardPad;
                var bmax = board.max + Vector3.one * BoardPad;
                Widen(ref bmin.z, ref bmax.z, BoardMinDepth);
                var boardBox = Box(root, BoardName, layer, bmin, bmax);
                more.Add(boardBox);
                report.Add("board " + Describe(boardBox));
                // The pole's mesh has vertices only at its ends (on the base plate, 0.09 m up, and inside the board), so its
                // place is read from the base plate below the board: the pole stands in the plate's middle.
                if (LocalBounds(root, signMesh, v => v.y <= BoardSplit, out var plate))
                {
                    var mid = plate.center;
                    var pmin = new Vector3(mid.x - PoleWidth * 0.5f, 0f, mid.z - PoleWidth * 0.5f);
                    var pmax = new Vector3(mid.x + PoleWidth * 0.5f, bmin.y, mid.z + PoleWidth * 0.5f);
                    var poleBox = Box(root, PoleName, layer, pmin, pmax);
                    more.Add(poleBox);
                    report.Add("pole " + Describe(poleBox));
                }
            }
            else report.Add("NO sign mesh");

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

        static void Widen(ref float min, ref float max, float atLeast)
        {
            if (max - min >= atLeast) return;
            var mid = (min + max) * 0.5f;
            min = mid - atLeast * 0.5f;
            max = mid + atLeast * 0.5f;
        }

        // The box round a mesh's vertices that pass `keep`, in the spot root's space (x, y = height above the root, z).
        static bool LocalBounds(Transform root, MeshFilter filter, System.Func<Vector3, bool> keep, out Bounds bounds)
        {
            bounds = default;
            var found = false;
            foreach (var v in filter.sharedMesh.vertices)
            {
                var local = root.InverseTransformPoint(filter.transform.TransformPoint(v));
                if (!keep(local)) continue;
                if (!found) { bounds = new Bounds(local, Vector3.zero); found = true; }
                else bounds.Encapsulate(local);
            }
            return found;
        }

        // A trigger box child of the spot's root (made, or reused when the tool runs again).
        static BoxCollider Box(Transform root, string name, int layer, Vector3 min, Vector3 max)
        {
            var tr = root.Find(name);
            var go = tr != null ? tr.gameObject : new GameObject(name);
            go.layer = layer;
            go.transform.SetParent(root, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            if (!go.TryGetComponent<BoxCollider>(out var box)) box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = (min + max) * 0.5f;
            box.size = max - min;
            return box;
        }

        static string Describe(BoxCollider box) =>
            $"{box.size.x:0.00} × {box.size.y:0.00} × {box.size.z:0.00} m";
    }
}
