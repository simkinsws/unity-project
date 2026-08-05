using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectEclipse.Client.UI
{
    public class DeveloperBuildPanel : MonoBehaviour
    {
        public Text VersionText;
        public Text GitCommitText;
        public Text UnityVersionText;
        public Text PlatformText;
        public Text EnvironmentText;
        public Text FeatureFlagsText;

        public Button OpenConsoleButton;
        public Button ToggleDebugOverlayButton;
        public Button CopyDiagnosticsButton;

        private void Awake()
        {
            gameObject.SetActive(ShouldShowPanel());

            if (OpenConsoleButton != null)
                OpenConsoleButton.onClick.AddListener(OpenConsole);
            if (ToggleDebugOverlayButton != null)
                ToggleDebugOverlayButton.onClick.AddListener(ToggleDebugOverlay);
            if (CopyDiagnosticsButton != null)
                CopyDiagnosticsButton.onClick.AddListener(CopyDiagnostics);

            Refresh();
        }

        private bool ShouldShowPanel()
        {
            // Only show in Editor, Development builds, or when explicitly enabled via RuntimeConfiguration (QA)
            if (Application.isEditor) return true;
            if (Debug.isDebugBuild) return true;
            var rc = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService>();
            if (rc != null)
            {
                var env = rc.GetString("environment");
                if (!string.IsNullOrEmpty(env) && env.Equals("QA", StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public void Refresh()
        {
            var vm = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Version.IVersionService>();
            var version = vm?.GetVersion() ?? "unknown";
            var build = vm?.GetBuildNumber() ?? "0";
            VersionText.text = $"Version: {version} (Build {build})";

            GitCommitText.text = $"Commit: {ProjectEclipse.Client.GitInfo.GetShortCommit()}";
            UnityVersionText.text = $"Unity: {Application.unityVersion}";
            PlatformText.text = $"Platform: {Application.platform}";

            var env = "Production";
            var rc = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService>();
            if (rc != null)
            {
                var envVal = rc.GetString("environment");
                if (!string.IsNullOrEmpty(envVal)) env = envVal;
            }
            EnvironmentText.text = $"Environment: {env}";

            // Active feature flags
            var ffSvc = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.FeatureFlags.FeatureFlagService>();
            if (ffSvc != null)
            {
                // We don't have a list API; read repository directly
                var repo = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.FeatureFlags.IFeatureFlagRepository>();
                if (repo != null)
                {
                    var flags = repo.LoadAll();
                    FeatureFlagsText.text = string.Join(", ", System.Linq.Enumerable.Select(flags, f => $"{f.Name}={f.Enabled}"));
                }
            }
        }

        private void OpenConsole()
        {
            var console = UnityEngine.Object.FindObjectOfType<ProjectEclipse.Client.DeveloperConsoleUI>();
            if (console != null) console.Toggle();
        }

        private void ToggleDebugOverlay()
        {
            var overlay = UnityEngine.Object.FindObjectOfType<ProjectEclipse.Client.DebugOverlay>();
            if (overlay != null) overlay.Toggle();
        }

        private void CopyDiagnostics()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(VersionText.text);
            sb.AppendLine(GitCommitText.text);
            sb.AppendLine(UnityVersionText.text);
            sb.AppendLine(PlatformText.text);
            sb.AppendLine(EnvironmentText.text);
            sb.AppendLine("-- Device Info --");
            var device = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Device.IDeviceInfoService>()?.GetDeviceInfo();
            if (device != null)
            {
                sb.AppendLine($"OS: {device.OperatingSystem}");
                sb.AppendLine($"Resolution: {device.ScreenWidth}x{device.ScreenHeight} @{device.RefreshRate}Hz");
                sb.AppendLine($"DPI: {device.ScreenDpi}");
                sb.AppendLine($"MemoryMb: {device.MemorySizeMb}");
                sb.AppendLine($"GPU: {device.GraphicsDeviceName}");
                sb.AppendLine($"CPU: {device.CpuType}");
                sb.AppendLine($"Battery: {device.BatteryLevel}");
            }

            var diag = sb.ToString();
            GUIUtility.systemCopyBuffer = diag;
        }
    }
}
