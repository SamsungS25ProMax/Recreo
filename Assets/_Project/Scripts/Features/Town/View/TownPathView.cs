using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Recreo.Town
{
    /// A dotted line on the ground from the player to the next spot to clean (28 Nov 2026, Iteration 51), so a new player
    /// knows where to walk first. It follows the walking area (NavMesh.CalculatePath), round bins, benches and trees,
    /// and its dots drift slowly toward the spot. The LineRenderer is a saved scene object (Town/NextPath, with the
    /// TOWN_PathDots material); only its points change at run time, because they depend on where the player stands.
    /// The town controller says which spot to point at (TownRules.NextSpot) and hides it while a spot's card is open.
    public class TownPathView : MonoBehaviour
    {
        static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");

        [Tooltip("The line drawn along the path (texture mode Tile, a dot texture).")]
        [SerializeField] LineRenderer line;
        [Tooltip("Height of the dots above the walking area, in metres (clears the paving and its grooves).")]
        [Range(0f, 0.3f)] [SerializeField] float lift = 0.05f;
        [Tooltip("Seconds between path updates while the player walks.")]
        [Range(0.05f, 1f)] [SerializeField] float refreshSeconds = 0.2f;
        [Tooltip("The line stops this many metres before the spot's stand point (so it ends at the ring, not under the player's feet there).")]
        [Range(0f, 3f)] [SerializeField] float stopShort = 0.6f;
        [Tooltip("The line hides while the player is closer than this to the spot, in metres.")]
        [Range(0f, 5f)] [SerializeField] float hideWithin = 1.8f;
        [Tooltip("How fast the dots drift toward the spot (texture repeats per second). 0 = still.")]
        [Range(0f, 4f)] [SerializeField] float scrollSpeed = 1.2f;

        readonly List<Vector3> points = new();
        NavMeshPath path;
        MaterialPropertyBlock block;
        Transform walker;
        Vector3 target;
        bool guiding;
        float nextRefresh;

        /// Points the line from the walker to `to` and keeps it up to date while they move.
        public void Guide(Transform from, Vector3 to)
        {
            walker = from;
            target = to;
            guiding = from != null;
            nextRefresh = 0f;
            if (!guiding) Hide();
        }

        public void Hide()
        {
            guiding = false;
            if (line == null) return;
            line.positionCount = 0;
            line.enabled = false;
        }

        void Update()
        {
            if (!guiding || line == null || walker == null) return;
            var now = Time.unscaledTime;
            if (now >= nextRefresh)
            {
                nextRefresh = now + refreshSeconds;
                Rebuild();
            }
            if (line.enabled && scrollSpeed > 0f)
            {
                if (block == null) block = new MaterialPropertyBlock();
                line.GetPropertyBlock(block);
                block.SetVector(BaseMapST, new Vector4(1f, 1f, -(now * scrollSpeed) % 1f, 0f));
                line.SetPropertyBlock(block);
            }
        }

        void Rebuild()
        {
            var from = walker.position;
            var flat = target - from;
            flat.y = 0f;
            if (flat.magnitude < hideWithin)
            {
                line.enabled = false;
                return;
            }
            if (path == null) path = new NavMeshPath();
            if (NavMesh.SamplePosition(from, out var start, 1.5f, NavMesh.AllAreas)) from = start.position; // sitting on the bench (D126)
            if (!NavMesh.SamplePosition(target, out var end, 2.5f, NavMesh.AllAreas) ||
                !NavMesh.CalculatePath(from, end.position, NavMesh.AllAreas, path) ||
                path.status == NavMeshPathStatus.PathInvalid || path.corners.Length < 2)
            {
                line.enabled = false;
                return;
            }

            // the corners, minus the last `stopShort` metres
            var corners = path.corners;
            var left = 0f;
            for (var i = 1; i < corners.Length; i++) left += Vector3.Distance(corners[i - 1], corners[i]);
            var keep = Mathf.Max(0f, left - stopShort);
            points.Clear();
            points.Add(corners[0] + Vector3.up * lift);
            var walked = 0f;
            for (var i = 1; i < corners.Length && walked < keep; i++)
            {
                var step = Vector3.Distance(corners[i - 1], corners[i]);
                var p = walked + step <= keep ? corners[i] : Vector3.Lerp(corners[i - 1], corners[i], (keep - walked) / step);
                points.Add(p + Vector3.up * lift);
                walked += step;
            }
            if (points.Count < 2)
            {
                line.enabled = false;
                return;
            }
            line.positionCount = points.Count;
            for (var i = 0; i < points.Count; i++) line.SetPosition(i, points[i]);
            line.enabled = true;
        }

        void Reset() => line = GetComponent<LineRenderer>();
    }
}
