using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Recreo.Tools
{
    /// D111: Bakes lightweight contact & crevice ambient occlusion into diorama FBX vertex colours at import time
    /// (0.00 ms runtime cost). Reversible by removing this postprocessor and reimporting Art/Models/Dioramas/*.fbx.
    public sealed class DioramaVertexAoPostprocessor : AssetPostprocessor
    {
        const string DioramaFolder = "Assets/_Project/Art/Models/Dioramas/";
        const float CellSize = 0.45f;
        const float InvCell = 1f / CellSize;
        const float MaxDarken = 0.30f; // floor/corner vertices darken at most 30%

        void OnPostprocessModel(GameObject root)
        {
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith(DioramaFolder, StringComparison.OrdinalIgnoreCase))
                return;

            var filters = root.GetComponentsInChildren<MeshFilter>(true);
            if (filters.Length == 0) return;

            var rootInv = root.transform.worldToLocalMatrix;
            var occupied = new HashSet<long>(65536);

            // Pass 1: mark occupied 3D grid cells for solid diorama geometry (skip sky/clouds/photos).
            foreach (var mf in filters)
            {
                if (ShouldSkip(mf)) continue;
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                var verts = mesh.vertices;
                var toRoot = rootInv * mf.transform.localToWorldMatrix;
                for (int i = 0; i < verts.Length; i++)
                {
                    var p = toRoot.MultiplyPoint3x4(verts[i]);
                    if (p.y < -1.5f || p.y > 18f) continue;
                    occupied.Add(Pack(p));
                }
            }

            if (occupied.Count == 0) return;

            // Pass 2: darken vertices near the ground seam or enclosed by neighbouring occupied cells.
            foreach (var mf in filters)
            {
                if (ShouldSkip(mf)) continue;
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                var verts = mesh.vertices;
                var norms = mesh.normals;
                var cols = mesh.colors;
                if (verts.Length == 0 || norms.Length != verts.Length) continue;
                if (cols == null || cols.Length != verts.Length)
                {
                    cols = new Color[verts.Length];
                    for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                }

                var toRoot = rootInv * mf.transform.localToWorldMatrix;
                var normMat = toRoot.inverse.transpose;

                for (int i = 0; i < verts.Length; i++)
                {
                    // Leave clear/see-through glass/plastic vertices untouched.
                    if (cols[i].a < 0.99f) continue;

                    var p = toRoot.MultiplyPoint3x4(verts[i]);
                    if (p.y < -1.5f || p.y > 18f) continue;

                    var n = normMat.MultiplyVector(norms[i]).normalized;
                    var t = Mathf.Abs(n.y) < 0.9f ? Vector3.Cross(n, Vector3.up).normalized : Vector3.right;
                    var b = Vector3.Cross(n, t);

                    // 5 hemisphere probes at ~0.55 m to catch wall corners, under-eaves, awnings and tight prop seams.
                    float hits = 0f;
                    if (occupied.Contains(Pack(p + n * 0.55f))) hits += 1f;
                    if (occupied.Contains(Pack(p + (n + t) * 0.42f))) hits += 0.75f;
                    if (occupied.Contains(Pack(p + (n - t) * 0.42f))) hits += 0.75f;
                    if (occupied.Contains(Pack(p + (n + b) * 0.42f))) hits += 0.75f;
                    if (occupied.Contains(Pack(p + (n - b) * 0.42f))) hits += 0.75f;
                    float cornerAo = Mathf.Clamp01(hits * 0.25f);

                    // Ground-contact AO along floor/street seams for vertical walls, bases, bins and curbs.
                    float groundProx = 1f - Mathf.Clamp01(Mathf.Abs(p.y) / 0.50f);
                    float groundAo = groundProx * (1f - Mathf.Clamp01(Mathf.Abs(n.y) * 1.25f)) * 0.65f;

                    float ao = Mathf.Clamp01(Mathf.Max(cornerAo, groundAo));
                    float shade = 1f - ao * MaxDarken;

                    var c = cols[i];
                    cols[i] = new Color(c.r * shade, c.g * shade, c.b * shade, c.a);
                }

                mesh.colors = cols;
            }
        }

        static bool ShouldSkip(MeshFilter mf)
        {
            var n = mf.name;
            if (n.IndexOf("Sky", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("Cloud", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.StartsWith("Drift_", StringComparison.OrdinalIgnoreCase)) return true;
            if (n.StartsWith("Photo_", StringComparison.OrdinalIgnoreCase)) return true;
            var r = mf.GetComponent<Renderer>();
            if (r != null)
            {
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null) continue;
                    if (m.name.IndexOf("Glow", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                    if (m.name.IndexOf("Sky", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                    if (m.name.IndexOf("Clear", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                }
            }
            return false;
        }

        static long Pack(Vector3 p)
        {
            long x = (long)Mathf.FloorToInt(p.x * InvCell) + 524288L;
            long y = (long)Mathf.FloorToInt(p.y * InvCell) + 524288L;
            long z = (long)Mathf.FloorToInt(p.z * InvCell) + 524288L;
            return (x & 0xFFFFFL) | ((y & 0xFFFFFL) << 20) | ((z & 0xFFFFFL) << 40);
        }
    }
}
