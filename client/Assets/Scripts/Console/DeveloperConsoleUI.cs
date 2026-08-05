using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectEclipse.Client
{
    [RequireComponent(typeof(Canvas))]
    public class DeveloperConsoleUI : MonoBehaviour
    {
        public KeyCode ToggleKey = KeyCode.BackQuote; // ` key
        public KeyCode ModifierKey = KeyCode.LeftControl;
        public GameObject ConsolePanel;
        public InputField InputField;
        public Text OutputText;

        private bool _isOpen = false;
        private ProjectEclipse.ClientFramework.Console.CommandRegistry _registry;
        private ProjectEclipse.ClientFramework.Console.ConsoleEngine _engine;
        private ProjectEclipse.ClientFramework.Console.ConsoleHistoryService _historyService;

        private ProjectEclipse.ClientFramework.Console.IConsoleContext _context;

        private System.Collections.Generic.List<string> _historyList = new System.Collections.Generic.List<string>();
        private int _historyIndex = -1;

        private float _threeFingerTapDebounce = 0f;
        private const float ThreeFingerTapCooldown = 0.5f;

        private void Awake()
        {
            // Resolve CommandRegistry from the DI container (no fallback)
            _registry = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Console.CommandRegistry>();
            if (_registry == null)
            {
                Debug.LogError("CommandRegistry not available from DI container. Developer Console disabled.");
                this.enabled = false;
                return;
            }

            _engine = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Console.ConsoleEngine>();
            if (_engine == null)
            {
                Debug.LogError("ConsoleEngine not available from DI container. Developer Console disabled.");
                this.enabled = false;
                return;
            }

            // Setup context (resolve services from DI)
            _context = new SimpleConsoleContext
            {
                PlayerProfileService = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Player.IPlayerProfileService>(),
                RuntimeConfiguration = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService>(),
                SessionManager = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Session.ISessionManager>(),
                SaveService = ProjectEclipse.Client.AppContainer.Resolve<ProjectEclipse.ClientFramework.Save.ISaveService>()
            };

            _historyService = new ProjectEclipse.ClientFramework.Console.ConsoleHistoryService(_context.SaveService);
            LoadHistoryToMemory();

            if (ConsolePanel != null) ConsolePanel.SetActive(false);
        }

        private void Update()
        {
            // Desktop toggle
            if ((Input.GetKey(ModifierKey) || Input.GetKey(KeyCode.RightControl)) && Input.GetKeyDown(ToggleKey))
            {
                Toggle();
            }

            // Mobile three-finger tap to toggle
            HandleThreeFingerTap();

            if (!_isOpen) return;

            HandleHistoryNavigation();
            HandleTabCompletion();
        }

        private void HandleThreeFingerTap()
        {
            if (Time.time < _threeFingerTapDebounce) return;
            if (Input.touchCount == 3)
            {
                _threeFingerTapDebounce = Time.time + ThreeFingerTapCooldown;
                Toggle();
            }
        }

        private void HandleHistoryNavigation()
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (_historyList.Count == 0) return;
                _historyIndex = Mathf.Clamp(_historyIndex + 1, 0, _historyList.Count - 1);
                if (InputField != null) InputField.text = _historyList[_historyIndex];
                InputField?.ActivateInputField();
            }
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (_historyList.Count == 0) return;
                _historyIndex = Mathf.Clamp(_historyIndex - 1, -1, _historyList.Count - 1);
                if (_historyIndex == -1) InputField.text = string.Empty;
                else InputField.text = _historyList[_historyIndex];
                InputField?.ActivateInputField();
            }
        }

        private void HandleTabCompletion()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (InputField == null) return;
                var current = InputField.text ?? string.Empty;
                var parts = current.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                var prefix = parts.Length > 0 ? parts[0] : string.Empty;
                var completions = _registry.GetCompletions(prefix);
                var first = System.Linq.Enumerable.FirstOrDefault(completions);
                if (!string.IsNullOrEmpty(first))
                {
                    var rest = parts.Length > 1 ? string.Join(' ', parts[1..]) : string.Empty;
                    InputField.text = string.IsNullOrEmpty(rest) ? first + " " : first + " " + rest;
                    InputField.caretPosition = InputField.text.Length;
                }
            }
        }

        public void Toggle()
        {
            _isOpen = !_isOpen;
            if (ConsolePanel != null) ConsolePanel.SetActive(_isOpen);
            if (_isOpen)
            {
                InputField?.ActivateInputField();
            }
        }

        public async void OnSubmit()
        {
            var raw = InputField?.text;
            if (string.IsNullOrWhiteSpace(raw)) return;
            AppendOutput($"> {raw}");
            _historyService?.Add(raw);
            _historyList.Insert(0, raw);
            if (_historyList.Count > 100) _historyList.RemoveAt(_historyList.Count - 1);
            _historyIndex = -1;
            InputField.text = string.Empty;
            InputField.ActivateInputField();

            var entry = await _engine.ExecuteAsync(raw, _context).ConfigureAwait(false);
            AppendOutput(entry.Message);
        }

        private void AppendOutput(string text)
        {
            if (OutputText == null) return;
            OutputText.text += text + "\n";
        }

        private void LoadHistoryToMemory()
        {
            _historyList.Clear();
            var h = _historyService?.GetHistory();
            if (h != null)
            {
                foreach (var item in h) _historyList.Add(item);
            }
        }

        private class SimpleConsoleContext : ProjectEclipse.ClientFramework.Console.IConsoleContext
        {
            public ProjectEclipse.ClientFramework.Player.IPlayerProfileService? PlayerProfileService { get; set; }
            public ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService? RuntimeConfiguration { get; set; }
            public ProjectEclipse.ClientFramework.Session.ISessionManager? SessionManager { get; set; }
            public ProjectEclipse.ClientFramework.Save.ISaveService? SaveService { get; set; }
            public object? GetService(string serviceName) => null;
        }
    }
}
