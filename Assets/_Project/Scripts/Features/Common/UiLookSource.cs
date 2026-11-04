using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Common
{
    /// Where the menu helpers get the UiLookConfig (D59, D60). In Play: the service the Systems prefab registers. In Edit
    /// Mode there are no services, so the Editor finds the asset in the project instead (Editor only; this branch is not
    /// in builds), which lets the soft shadows show in the Scene and Game views without pressing Play.
    public static class UiLookSource
    {
        public static UiLookConfig Find()
        {
            if (Services.TryGet(out UiLookConfig look)) return look;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                var guids = UnityEditor.AssetDatabase.FindAssets("t:UiLookConfig");
                if (guids.Length > 0)
                    return UnityEditor.AssetDatabase.LoadAssetAtPath<UiLookConfig>(UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]));
            }
#endif
            return null;
        }
    }
}
