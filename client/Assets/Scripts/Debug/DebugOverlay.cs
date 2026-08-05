using UnityEngine;
using VContainer;

namespace ProjectEclipse.Client
{
    public class DebugOverlay : MonoBehaviour
    {
        private bool _visible = false;
        private float _deltaTime = 0.0f;

        [Inject]
        ProjectEclipse.ClientFramework.Device.IDeviceInfoService _deviceInfoService = null!;

        [Inject]
        ProjectEclipse.ClientFramework.Version.IVersionService _versionService = null!;

        [Inject]
        ProjectEclipse.ClientFramework.Player.IPlayerProfileService _playerService = null!;

        [Inject]
        ProjectEclipse.ClientFramework.Scene.ISceneService _sceneService = null!;

        public void Toggle()
        {
            _visible = !_visible;
        }

        private void Update()
        {
            _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        }

        private void OnGUI()
        {
            if (!_visible) return;

            int w = Screen.width, h = Screen.height;

            GUIStyle style = new GUIStyle();
            Rect rect = new Rect(10, 10, w, h * 0.2f);
            style.alignment = TextAnchor.UpperLeft;
            style.fontSize = Mathf.Clamp((int)(Screen.width / 80f), 12, 18);
            style.normal.textColor = Color.white;

            float msec = _deltaTime * 1000.0f;
            float fps = 1.0f / _deltaTime;

            var device = _deviceInfoService?.GetDeviceInfo();
            var ver = _versionService?.GetVersion() ?? "unknown";
            var player = _playerService?.Load();
            var sceneName = _sceneService != null ? _sceneService.GetActiveSceneName() : "unknown";

            string text = string.Format("{0:0.0} ms ({1:0.} fps)\nVersion: {2}\nPlayerId: {3}\nScene: {4}\nDevice: {5} {6}x{7} @{8}Hz\nMemoryMB: {9}",
                msec, fps, ver, player?.PlayerId.ToString() ?? "(none)", sceneName,
                device?.Platform ?? "n/a", device?.ScreenWidth ?? 0, device?.ScreenHeight ?? 0, device?.RefreshRate ?? 0, device?.MemorySizeMb ?? 0);

            GUI.Box(rect, text, style);
        }
    }
}
