using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace ProjectEclipse.Client.UI
{
    [RequireComponent(typeof(Canvas))]
    public class MainMenuController : MonoBehaviour
    {
        public Text VersionLabel;
        public Button StartButton;
        public Button SettingsButton;
        public Button ExitButton;
        public GameObject DeveloperPanelRoot; // assign in scene prefab

        [Inject]
        ProjectEclipse.ClientFramework.Version.IVersionService _versionService = null!;

        [Inject]
        ProjectEclipse.ClientFramework.Scene.ISceneService _sceneService = null!;

        private void Awake()
        {
            if (VersionLabel != null)
            {
                var ver = _versionService?.GetVersion() ?? "unknown";
                VersionLabel.text = $"Version: {ver}";
            }

            StartButton?.onClick.AddListener(OnStart);
            SettingsButton?.onClick.AddListener(OnSettings);
            ExitButton?.onClick.AddListener(OnExit);

            if (DeveloperPanelRoot != null)
            {
                var panel = DeveloperPanelRoot.GetComponent<ProjectEclipse.Client.UI.DeveloperBuildPanel>();
                if (panel != null) panel.Refresh();
            }
        }

        private void OnStart()
        {
            if (_sceneService != null)
            {
                _sceneService.LoadSceneAsync("GameScene");
            }
            else
            {
                Debug.Log("Start: SceneService not available.");
            }
        }

        private void OnSettings()
        {
            Debug.Log("Open Settings - not implemented (placeholder)");
        }

        private void OnExit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
