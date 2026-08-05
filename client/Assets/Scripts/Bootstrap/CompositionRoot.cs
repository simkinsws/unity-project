--- a/client/Assets/Scripts/Bootstrap/CompositionRoot.cs
+++ b/client/Assets/Scripts/Bootstrap/CompositionRoot.cs
@@
             _saveService = new ProjectEclipse.ClientFramework.Save.LocalFileSaveService(Application.persistentDataPath);
             _audioService = new ProjectEclipse.ClientFramework.Audio.JsonAudioService();
             _localizationService = new ProjectEclipse.ClientFramework.Localization.InMemoryLocalizationService();
 
             // Scene service adapter attaches to this GameObject
             var adapter = gameObject.AddComponent<SceneManagerAdapter>();
             _sceneService = adapter;
+
+            // Preferences service
+            var prefsRepo = new ProjectEclipse.ClientFramework.Preferences.LocalPreferencesRepository(_saveService);
+            var prefsService = new ProjectEclipse.ClientFramework.Preferences.PreferencesService(prefsRepo);
+            var prefs = prefsService.GetPreferences();
+            Debug.Log($"Preferences loaded: Graphics={prefs.GraphicsQuality} Music={prefs.MusicVolume}");
@@
             _stateMachine = new ProjectEclipse.ClientFramework.GameStateMachine();
             _stateMachine.OnStateChanged += OnStateChanged;
