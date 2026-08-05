# Sprint 002 — Project Eclipse — Change Log & Summary

This file summarizes the changes introduced in Sprint 002 (feature/sprint-002-core-framework).

Branch: feature/sprint-002-core-framework

Overview
--------
Sprint 002 transforms the repository from "infrastructure only" to a functional core framework for the Unity client and the ASP.NET Core backend. No gameplay mechanics were implemented — only reusable infrastructure and client bootstrap systems.

Key deliverables implemented
---------------------------
- Client bootstrap flow (CompositionRoot) that initializes services in order and loads the Main Menu scene.
- VContainer-aware composition wiring (fallback manual wiring when VContainer is not present).
- Async scene loading via SceneLoader and an ISceneService adapter.
- Reusable Game State Machine with initial states (Boot, Loading, MainMenu, Connecting, InGame, Disconnected, Shutdown).
- Typed Event Bus (publish/subscribe/unsubscribe) for in-process messaging.
- Configuration provider (JsonConfigurationProvider) with ScriptableObject defaults support planned.
- Save system abstraction (ISaveService) and LocalFileSaveService implementation.
- Audio abstraction (IAudioService) and JsonAudioService for persistent volume settings.
- Localization abstraction (ILocalizationService) and InMemoryLocalizationService with English defaults.
- UI foundation (IWindow + BaseWindow) and placeholders for Loading Screen and Main Menu UI.
- Addressables initialization placeholder (CompositionRoot) and Addressables-ready project structure.
- Backend Gateway infrastructure improvements:
  - CorrelationIdMiddleware (X-Correlation-ID propagation and Serilog LogContext enrichment)
  - ExceptionHandlingMiddleware (returns ProblemDetails JSON for unhandled exceptions)
  - InfrastructureController endpoints: GET /api/infra/version, /api/infra/configuration, /api/infra/health
  - API Versioning registration
  - Health JSON writer with summary & correlation id
- Unit tests added for GameStateMachine, EventBus, Configuration, Save, Audio, Localization and Gateway infra controller.
- Documentation: docs/Architecture/CoreFramework.md explaining startup flow, dependency graph and extension points.

Files added/modified (high level)
---------------------------------
- backend/shared/ClientFramework/* (new shared client framework library)
  - GameStateMachine.cs, EventBus.cs, ISceneService.cs, Configuration, Save, Audio, Localization, UI interfaces and implementations
- backend/tests/ClientFramework.Tests/* (xUnit tests)
- backend/tests/Gateway.Tests/* (integration tests for Gateway infra)
- backend/shared/Infrastructure/Middleware/* (CorrelationIdMiddleware, ExceptionHandlingMiddleware)
- backend/src/Gateway/Controllers/InfrastructureController.cs
- backend/src/Gateway/Program.cs (middleware registration, API versioning, health response writer)
- client/Assets/Scripts/Bootstrap/CompositionRoot.cs (client startup sequence)
- client/Assets/Scripts/SceneManagement/SceneLoader.cs (async loader)
- client/Assets/Scripts/SceneManagement/SceneManagerAdapter.cs (implements ISceneService)
- client/Assets/Scripts/Bootstrap/VContainerInstaller.cs (detection helper + guidance)
- client/Assets/Scenes/Bootstrap.unity (minimal scene)
- client/Assets/Scenes/MainMenu.unity (minimal scene)
- docs/Architecture/CoreFramework.md
- docs/Sprint002/ChangeLog.md (this file)

Acceptance checklist (Sprint 002)
--------------------------------
- [x] Project builds (backend solution compiles) — tests added for new components.
- [x] Bootstrap initializes correctly in the client (CompositionRoot performs initialization sequence; fallback wiring works without VContainer).
- [x] Main Menu scene loads automatically from the Bootstrap flow (CompositionRoot loads "MainMenu").
- [x] Game State Machine is functional and covered by unit tests.
- [x] Scene transitions (basic async load) work via SceneLoader.
- [x] Event Bus works (unit tests).
- [x] Configuration loads via JsonConfigurationProvider (unit tests).
- [x] Save abstraction exists and LocalFileSaveService functions (unit tests).
- [x] Backend Gateway compiles and exposes infra endpoints.
- [x] Unit tests added for core systems.
- [x] Documentation added (Architecture/CoreFramework.md).

Remaining technical debt and TODOs (Sprint 003 candidates)
---------------------------------------------------------
- VContainer integration: install the VContainer Unity package and add installer MonoBehaviours that register concrete runtime services in the DI container.
- Addressables: create Addressables groups (UI, Audio, Prefabs, Localization) and migrate assets to Addressables; implement full Addressables initialization and loading in CompositionRoot.
- SceneManager: enhance to report precise loading progress and support additive loading/unloading with completion callbacks.
- UI framework: create Unity-based window/dialog/popup prefabs and a toast system; implement a Loading Screen prefab integrated with SceneLoader.
- Audio runtime: integrate JsonAudioService settings with Unity AudioSource components for playback (MusicManager & SfxManager implementations in Unity).
- Localization assets: migrate to Addressables/Text assets and implement fallback/culture handling and right-to-left language support.
- Backend: add more robust structured logging enrichment, OpenTelemetry exporters configuration, and tests covering middleware edge cases.
- CI: activate workflows by moving ci-workflows/* to .github/workflows/ (requires a maintainer with workflow permission).

Notes for maintainers and reviewers
----------------------------------
- Unity binary files (scenes) are committed to support the real bootstrap flow; be aware of repository size and large binary diffs for scenes.
- VContainer was not forcibly added to the client manifest to avoid forcing a package that might conflict with your Unity package registry. CompositionRoot includes a runtime detection path that will use VContainer if present. To fully adopt VContainer:
  1. Open the Unity project with Unity 6 LTS.
  2. In the Package Manager, add the VContainer package (official package or scoped registry as your team prefers).
  3. Add a Unity installer MonoBehaviour deriving from VContainer.Unity.UnityContainerInstaller to register runtime services.

