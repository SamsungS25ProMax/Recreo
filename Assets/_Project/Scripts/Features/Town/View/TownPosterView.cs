using Recreo.Data;
using UnityEngine;

namespace Recreo.Town
{
    /// The bus shelter's poster at Campus Bus Stop (28 Nov 2026, the developer: "Add an option in sandbox tuning for
    /// adding an image to this poster placeholder at bus stop"). The poster is its own quad in Town_Walk.fbx
    /// (Poster_BusStop) on its own material (Art/Materials/Town/TOWN_BusPoster, the Diorama shader). This puts
    /// TownConfig → Bus Stop Poster into the material's picture, cropped to fill the poster without stretching (the
    /// kitchen frame's rule, DioramaLook.PictureTiling), or the placeholder when the config has none. It runs in Edit
    /// Mode too, so a picture dropped in Recreo → Configuration → Town shows at once in the Scene view and is saved with the
    /// material.
    [ExecuteAlways]
    [RequireComponent(typeof(Renderer))]
    public class TownPosterView : MonoBehaviour
    {
        static readonly int PictureId = Shader.PropertyToID("_BaseMap");

        [Tooltip("Where the picture comes from (TownConfig → Bus stop poster).")]
        [SerializeField] TownConfig config;
        [Tooltip("Shown when the config has no picture (PH_BusStopPoster).")]
        [SerializeField] Texture2D fallback;

        Texture shown;
        float shownZoom = -1f;
        Vector2 shownOffset;

        void OnEnable() => Apply();

        void Update()
        {
            if (config == null) return;
            var wanted = config.BusStopPoster != null ? config.BusStopPoster : fallback;
            if (wanted != shown || !Mathf.Approximately(config.PosterZoom, shownZoom) || config.PosterOffset != shownOffset)
                Apply();
        }

        /// Puts the picture on the material now (TownTool calls it after placing the poster).
        public void Apply()
        {
            var r = GetComponent<Renderer>();
            var material = r != null ? r.sharedMaterial : null;
            if (material == null || !material.HasProperty(PictureId)) return;
            var picture = config != null && config.BusStopPoster != null ? config.BusStopPoster : fallback;
            var zoom = config != null ? config.PosterZoom : 1f;
            var offset = config != null ? config.PosterOffset : Vector2.zero;
            material.SetTexture(PictureId, picture);
            if (picture != null)
            {
                // the poster stands upright: its width is along whichever way it faces, its height is the world's up
                var size = r.bounds.size;
                var frameAspect = Mathf.Max(size.x, size.z) / Mathf.Max(0.001f, size.y);
                var imageAspect = (float)picture.width / Mathf.Max(1, picture.height);
                var tiling = DioramaLook.PictureTiling(imageAspect, frameAspect, zoom, offset);
                material.SetTextureScale(PictureId, new Vector2(tiling.x, tiling.y));
                material.SetTextureOffset(PictureId, new Vector2(tiling.z, tiling.w));
            }
            shown = picture;
            shownZoom = zoom;
            shownOffset = offset;
#if UNITY_EDITOR
            if (!Application.isPlaying) UnityEditor.EditorUtility.SetDirty(material);
#endif
        }
    }
}
