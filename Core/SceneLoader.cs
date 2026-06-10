using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Core
{
    /// <summary>
    /// Manages scene loading and unloading, with support for additive loading.
    /// </summary>
    [RequireComponent(typeof(GameManager))]
    public class SceneLoader : MonoBehaviour
    {
        /// <summary>Loads a scene, replacing the currently active one.</summary>
        public void LoadScene(string sceneName) =>
            StartCoroutine(LoadRoutine(sceneName, LoadSceneMode.Single));

        /// <summary>Loads a scene additively without unloading the current one.</summary>
        public void LoadSceneAdditive(string sceneName) =>
            StartCoroutine(LoadRoutine(sceneName, LoadSceneMode.Additive));

        /// <summary>Unloads a scene previously loaded additively.</summary>
        public void UnloadScene(string sceneName)
        {
            if (SceneManager.GetSceneByName(sceneName).isLoaded)
                StartCoroutine(UnloadRoutine(sceneName));
            else
                Debug.LogWarning($"[SceneLoader] Scene '{sceneName}' is not loaded.");
        }

        private IEnumerator LoadRoutine(string sceneName, LoadSceneMode mode)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, mode);
            if (op == null)
            {
                Debug.LogError($"[SceneLoader] Scene '{sceneName}' not found in Build Settings.");
                yield break;
            }

            while (!op.isDone) yield return null;
        }

        private IEnumerator UnloadRoutine(string sceneName)
        {
            AsyncOperation op = SceneManager.UnloadSceneAsync(sceneName);
            while (!op.isDone) yield return null;
        }
    }
}
