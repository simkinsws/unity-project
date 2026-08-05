using System.Threading.Tasks;
using UnityEngine;
using System.Collections;

namespace ProjectEclipse.Client
{
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Load a scene asynchronously and return a Task that completes when the load finishes.
        /// </summary>
        public Task LoadSceneAsync(string sceneName)
        {
            var tcs = new TaskCompletionSource<bool>();
            StartCoroutine(LoadCoroutine(sceneName, tcs));
            return tcs.Task;
        }

        private IEnumerator LoadCoroutine(string sceneName, TaskCompletionSource<bool> tcs)
        {
            var op = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                tcs.SetException(new System.InvalidOperationException($"Scene '{sceneName}' could not be loaded."));
                yield break;
            }

            while (!op.isDone)
            {
                yield return null;
            }

            tcs.SetResult(true);
        }

        public Task UnloadSceneAsync(string sceneName)
        {
            var tcs = new TaskCompletionSource<bool>();
            StartCoroutine(UnloadCoroutine(sceneName, tcs));
            return tcs.Task;
        }

        private IEnumerator UnloadCoroutine(string sceneName, TaskCompletionSource<bool> tcs)
        {
            var op = UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneName);
            if (op == null)
            {
                tcs.SetException(new System.InvalidOperationException($"Scene '{sceneName}' could not be unloaded."));
                yield break;
            }

            while (!op.isDone) yield return null;
            tcs.SetResult(true);
        }
    }
}
