using UnityEngine;

namespace ProjectEclipse.Client
{
    public class DebugOverlay : MonoBehaviour
    {
        private bool _visible = false;
        private float _deltaTime = 0.0f;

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

            var device = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Device.IDeviceInfoService>()?.GetDeviceInfo();
            var ver = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Version.IVersionService>()?.GetVersion() ?? "unknown";
            var player = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Player.IPlayerProfileService>()?.Load();
            var sceneSvc = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Scene.ISceneService>();
            var sceneName = sceneSvc != null ? "(scene)" : "unknown";

            string text = string.Format("{0:0.0} ms ({1:0.} fps)\nVersion: {2}\nPlayerId: {3}\nScene: {4}\nDevice: {5} {6}x{7} @{8}Hz\nMemoryMB: {9}",
                msec, fps, ver, player?.PlayerId.ToString() ?? "(none)", sceneName,
                device?.Platform ?? "n/a", device?.ScreenWidth ?? 0, device?.ScreenHeight ?? 0, device?.RefreshRate ?? 0, device?.MemorySizeMb ?? 0);

            GUI.Box(rect, text, style);
        }
    }
}
