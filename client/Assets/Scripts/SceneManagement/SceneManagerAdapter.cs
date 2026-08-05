using System.Threading.Tasks;
using UnityEngine;

namespace ProjectEclipse.Client
{
    /// <summary>
    /// Unity adapter that implements the shared ISceneService contract using the SceneLoader MonoBehaviour.
    /// This keeps the shared library free of UnityEngine dependencies while allowing the client to provide
    /// a concrete implementation.
    /// </summary>
    public class SceneManagerAdapter : MonoBehaviour, ProjectEclipse.ClientFramework.ISceneService
    {
        public async Task LoadSceneAsync(string sceneName, bool additive = false)
        {
            // SceneLoader is a simple MonoBehaviour helper implemented earlier.
            if (SceneLoader.Instance == null)
            {
                Debug.LogWarning("SceneLoader instance not found. Creating temporary loader.");
                var go = new GameObject("SceneLoader");
                DontDestroyOnLoad(go);
                go.AddComponent<SceneLoader>();
            }

            var tcs = new TaskCompletionSource<bool>();
            // Start coroutine to load and set completion
            StartCoroutine(LoadCoroutine(sceneName, tcs));
            await tcs.Task.ConfigureAwait(false);
        }

        private System.Collections.IEnumerator LoadCoroutine(string sceneName, TaskCompletionSource<bool> tcs)
        {
            SceneLoader.Instance.LoadScene(sceneName);
            // Wait a short time for the loader to complete. SceneLoader provides no callback in this basic form.
            yield return new WaitForSeconds(0.5f);
            tcs.SetResult(true);
        }

        public Task UnloadSceneAsync(string sceneName)
        {
            // Unload behavior to be implemented when required. For now, return completed task.
            return Task.CompletedTask;
        }
    }
}
