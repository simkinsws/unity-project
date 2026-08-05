using UnityEngine;
using UnityEngine.UI;
using VContainer;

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

        [Inject]
        ProjectEclipse.ClientFramework.Version.IVersionService _versionService = null!;

        [Inject]
        ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService _runtimeConfig = null!;

        [Inject]
        ProjectEclipse.ClientFramework.FeatureFlags.IFeatureFlagRepository _flagRepo = null!;

        [Inject]
        ProjectEclipse.ClientFramework.Device.IDeviceInfoService _deviceInfo = null!;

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
            var env = _runtimeConfig?.GetString("environment");
            if (!string.IsNullOrEmpty(env) && env.Equals("QA", System.StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        public void Refresh()
        {
            var version = _versionService?.GetVersion() ?? "unknown";
            var build = _versionService?.GetBuildNumber() ?? "0";
            if (VersionText != null) VersionText.text = $"Version: {version} (Build {build})";

            if (GitCommitText != null) GitCommitText.text = $"Commit: {ProjectEclipse.Client.GitInfo.GetShortCommit()}";
            if (UnityVersionText != null) UnityVersionText.text = $"Unity: {Application.unityVersion}";
            if (PlatformText != null) PlatformText.text = $"Platform: {Application.platform}";

            var env = "Production";
            var envVal = _runtimeConfig?.GetString("environment");
            if (!string.IsNullOrEmpty(envVal)) env = envVal;
            if (EnvironmentText != null) EnvironmentText.text = $"Environment: {env}";

            // Active feature flags
            if (FeatureFlagsText != null && _flagRepo != null)
            {
                var flags = _flagRepo.LoadAll();
                FeatureFlagsText.text = string.Join(", ", System.Linq.Enumerable.Select(flags, f => $"{f.Name}={f.Enabled}"));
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
            if (VersionText != null) sb.AppendLine(VersionText.text);
            if (GitCommitText != null) sb.AppendLine(GitCommitText.text);
            if (UnityVersionText != null) sb.AppendLine(UnityVersionText.text);
            if (PlatformText != null) sb.AppendLine(PlatformText.text);
            if (EnvironmentText != null) sb.AppendLine(EnvironmentText.text);
            sb.AppendLine("-- Device Info --");
            var device = _deviceInfo?.GetDeviceInfo();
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
