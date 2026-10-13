using UnityEngine;
using UnityEngine.SceneManagement;

namespace Recreo.Core
{
    public interface ISceneLoader
    {
        void Load(string sceneName);
    }

    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class SceneLoader : MonoBehaviour, ISceneLoader
    {
        void Awake() => Services.Register<ISceneLoader>(this);

        public void Load(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
