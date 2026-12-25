using UnityEngine;

namespace Recreo.Core
{
    /// Spawns the persistent Systems prefab before the first scene loads,
    /// so services exist no matter which scene Play is pressed in.
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            GraphicsSetting.Apply();
            var prefab = Resources.Load<GameObject>("Systems");
            if (prefab == null)
            {
                Debug.LogError("Resources/Systems.prefab not found; services are unavailable.");
                return;
            }

            var systems = Object.Instantiate(prefab);
            systems.name = "Systems";
            Object.DontDestroyOnLoad(systems);
        }
    }
}
