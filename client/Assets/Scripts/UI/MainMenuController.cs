using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectEclipse.Client.UI
{
    public class MainMenuController : MonoBehaviour
    {
        public Text VersionLabel;
        public Button StartButton;
        public Button SettingsButton;
        public Button ExitButton;

        private void Awake()
        {
            if (VersionLabel != null)
            {
                var vm = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Version.IVersionService>();
                var ver = vm?.GetVersion() ?? "unknown";
                VersionLabel.text = $"Version: {ver}";
            }

            StartButton?.onClick.AddListener(OnStart);
            SettingsButton?.onClick.AddListener(OnSettings);
            ExitButton?.onClick.AddListener(OnExit);
        }

        private void OnStart()
        {
            // Load main game scene - placeholder: uses SceneService if available
            var sceneSvc = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Scene.ISceneService>();
            if (sceneSvc != null)
            {
                sceneSvc.LoadSceneAsync("GameScene");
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
