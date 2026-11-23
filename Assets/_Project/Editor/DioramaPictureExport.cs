using System.Collections.Generic;
using System.IO;
using System.Linq;
using Recreo.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Recreo.EditorTools
{
    /// Recreo → Tools → Save diorama pictures (open scene) (14 Nov 2026): draws each switched-on diorama of the open
    /// scene once and saves its picture as a PNG in the project's Screenshots/Dioramas folder (outside Assets, ignored by
    /// Git). For UI mock-ups over the real background and for the report's figures. It reads the rig's saved texture,
    /// so the picture is the diorama camera's (fog, light, bloom), without the tilt-shift and colour softening that the
    /// on-screen picture adds. Since D71 B2 the main menu's town, which is drawn straight to the screen, is drawn once
    /// into a Full HD texture for this (with its Depth of Field, without the UI). Nothing in the scene or in any asset
    /// changes.
    public static class DioramaPictureExport
    {
        const string Folder = "Screenshots/Dioramas";

        [MenuItem("Recreo/Tools/Save diorama pictures (open scene)")]
        static void SaveMenu() => Debug.Log("Diorama pictures: " + SaveOpenScene());

        public static string SaveOpenScene()
        {
            if (RenderPipelineManager.currentPipeline == null)
                return "the render pipeline is not running yet: click the Game view once, then run this again";

            var rigs = EditorSceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(r => r.GetComponentsInChildren<DioramaRig>(true)).ToList();
            if (rigs.Count == 0) return "no diorama in the open scene";

            var folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, Folder);
            Directory.CreateDirectory(folder);
            var saved = new List<string>();
            var skipped = new List<string>();
            foreach (var rig in rigs)
            {
                if (!rig.gameObject.activeInHierarchy || (!rig.DrawsToScreen && rig.Texture == null))
                {
                    // A rig saved off (Gameplay keeps only Level 1's on) has nothing drawn in its texture.
                    skipped.Add(rig.name);
                    continue;
                }
                var file = Path.Combine(folder, rig.name + ".png");
                if (rig.DrawsToScreen)
                {
                    // D71 B2: the main menu's town has no picture of its own; draw it once, without the UI, into a
                    // Full HD texture of the same kind (half-float, linear) as the levels' pictures.
                    var once = RenderTexture.GetTemporary(1920, 1080, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear);
                    try
                    {
                        rig.RenderPictureInto(once);
                        File.WriteAllBytes(file, ToPng(once));
                    }
                    finally { RenderTexture.ReleaseTemporary(once); }
                }
                else
                {
                    rig.RenderNow();
                    File.WriteAllBytes(file, ToPng(rig.Texture));
                }
                saved.Add(Path.Combine(Folder, rig.name + ".png"));
            }

            var result = saved.Count == 0 ? "nothing saved" : "saved " + string.Join(", ", saved);
            if (skipped.Count > 0) result += $" (skipped, switched off in this scene: {string.Join(", ", skipped)})";
            return result;
        }

        /// The diorama picture is a linear, half-float texture. Copying it into an sRGB 8-bit texture first turns it into
        /// the colours the screen shows; reading the float texture straight into a PNG would make it far too dark.
        static byte[] ToPng(RenderTexture source)
        {
            var srgb = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            var previous = RenderTexture.active;
            var picture = new Texture2D(source.width, source.height, TextureFormat.RGB24, false, false);
            try
            {
                Graphics.Blit(source, srgb);
                RenderTexture.active = srgb;
                picture.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
                picture.Apply();
                return picture.EncodeToPNG();
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(srgb);
                Object.DestroyImmediate(picture);
            }
        }
    }
}
