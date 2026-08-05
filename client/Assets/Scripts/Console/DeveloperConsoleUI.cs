using System;
using System.Collections.Generic;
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
        private ProjectEclipse.ClientFramework.Console.CommandRegistry _registry = new ProjectEclipse.ClientFramework.Console.CommandRegistry();
        private ProjectEclipse.ClientFramework.Console.ConsoleEngine? _engine;
        private ProjectEclipse.ClientFramework.Console.ConsoleHistoryService? _historyService;

        private ProjectEclipse.ClientFramework.Console.IConsoleContext? _context;

        private void Awake()
        {
            // Setup registry and discovery
            _registry.RegisterAllFromAppDomain();

            _engine = new ProjectEclipse.ClientFramework.Console.ConsoleEngine(_registry);

            // Setup context (lightweight)
            _context = new SimpleConsoleContext
            {
                PlayerProfileService = new ProjectEclipse.ClientFramework.Player.PlayerProfileService(new ProjectEclipse.ClientFramework.Player.LocalPlayerProfileRepository(new ProjectEclipse.ClientFramework.Save.LocalFileSaveService(Application.persistentDataPath))),
                RuntimeConfiguration = null,
                SessionManager = ProjectEclipse.ClientFramework.Session.SessionManagerLocator.Current,
                SaveService = new ProjectEclipse.ClientFramework.Save.LocalFileSaveService(Application.persistentDataPath)
            };

            _historyService = new ProjectEclipse.ClientFramework.Console.ConsoleHistoryService(_context.SaveService);
            LoadHistoryToInput();

            if (ConsolePanel != null) ConsolePanel.SetActive(false);
        }

        private void Update()
        {
            if ((Input.GetKey(ModifierKey) || Input.GetKey(KeyCode.RightControl)) && Input.GetKeyDown(ToggleKey))
            {
                Toggle();
            }

            // Mobile three-finger tap handled elsewhere or via platform-specific input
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
            InputField.text = string.Empty;
            InputField.ActivateInputField();

            if (_engine == null || _context == null)
            {
                AppendOutput("Console not initialized.");
                return;
            }

            var entry = await _engine.ExecuteAsync(raw, _context);
            AppendOutput(entry.Message);
        }

        private void AppendOutput(string text)
        {
            if (OutputText == null) return;
            OutputText.text += text + "\n";
        }

        private void LoadHistoryToInput()
        {
            // not implemented: display history UI. We persist history via ConsoleHistoryService.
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
