using UnityEngine;

namespace Project.Core
{
    /// <summary>
    /// Central game singleton. Manages global state and provides access to core systems.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public bool       IsPaused   { get; private set; }
        public SceneLoader SceneLoader { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneLoader = GetComponent<SceneLoader>();
        }

        public void PauseGame()
        {
            IsPaused       = true;
            Time.timeScale = 0f;
        }

        public void ResumeGame()
        {
            IsPaused       = false;
            Time.timeScale = 1f;
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
