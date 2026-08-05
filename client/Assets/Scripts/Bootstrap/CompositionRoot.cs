using System.Threading.Tasks;
using UnityEngine;

namespace ProjectEclipse.Client
{
    public class CompositionRoot : MonoBehaviour
    {
        private ProjectEclipse.ClientFramework.GameStateMachine _stateMachine = null!;
        private ProjectEclipse.ClientFramework.EventBus _eventBus = null!;
        private ProjectEclipse.ClientFramework.Configuration.IConfigurationProvider _configProvider = null!;
        private ProjectEclipse.ClientFramework.ISaveService _saveService = null!;
        private ProjectEclipse.ClientFramework.Audio.IAudioService _audioService = null!;
        private ProjectEclipse.ClientFramework.Localization.ILocalizationService _localizationService = null!;
        private ProjectEclipse.ClientFramework.ISceneService _sceneService = null!;

        private async void Awake()
        {
            DontDestroyOnLoad(gameObject);

            // Basic service instances (replace with VContainer installers when VContainer is present)
            _eventBus = new ProjectEclipse.ClientFramework.EventBus();

            var configPath = System.IO.Path.Combine(Application.persistentDataPath, "config.json");
            _configProvider = new ProjectEclipse.ClientFramework.Configuration.JsonConfigurationProvider(configPath);

            _saveService = new ProjectEclipse.ClientFramework.Save.LocalFileSaveService(Application.persistentDataPath);
            _audioService = new ProjectEclipse.ClientFramework.Audio.JsonAudioService();
            _localizationService = new ProjectEclipse.ClientFramework.Localization.InMemoryLocalizationService();

            // Scene service adapter attaches to this GameObject
            var adapter = gameObject.AddComponent<SceneManagerAdapter>();
            _sceneService = adapter;

            VContainerInstaller.TryInstallServices(gameObject);

            _stateMachine = new ProjectEclipse.ClientFramework.GameStateMachine();
            _stateMachine.OnStateChanged += OnStateChanged;

            // Start bootstrap sequence
            await StartBootstrapAsync();
        }

        private async Task StartBootstrapAsync()
        {
            // Boot -> Loading
            await _stateMachine.TransitionToAsync(ProjectEclipse.ClientFramework.GameState.Loading);

            // Load configuration (already created provider), simulate Addressables init
            await InitializeAddressablesAsync();

            // Initialize Save System
            // (LocalFileSaveService already created)

            // Initialize Networking (placeholder)
            await Task.Delay(50);

            // Initialize Audio
            _audioService.SetMusicVolume(_audioService.GetMusicVolume());

            // Initialize Localization
            _localizationService.SetLocale(_localizationService.CurrentLocale);

            // Initialize Game State
            await _stateMachine.TransitionToAsync(ProjectEclipse.ClientFramework.GameState.MainMenu);

            // Load Main Menu scene
            try
            {
                await _sceneService.LoadSceneAsync("MainMenu");
            }
            catch (System.Exception ex)
            {
                Debug.LogError("Failed to load MainMenu scene: " + ex.Message);
            }
        }

        private async Task InitializeAddressablesAsync()
        {
            // Placeholder for Addressables initialization. In a real Unity runtime, initialize Addressables here.
            await Task.Delay(50);
        }

        private void OnStateChanged(ProjectEclipse.ClientFramework.GameState from, ProjectEclipse.ClientFramework.GameState to)
        {
            Debug.Log($"GameState: {from} -> {to}");
        }

        private void OnDestroy()
        {
            if (_stateMachine != null) _stateMachine.OnStateChanged -= OnStateChanged;
        }
    }
}
