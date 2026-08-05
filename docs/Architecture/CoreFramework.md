# Project Eclipse — Core Framework Architecture

This document describes the bootstrap and core framework implemented in Sprint 002. It is intended to be a living architectural reference for both the Unity client and the ASP.NET Core backend shared infrastructure.

## Startup flow (high level)

Client (Unity) startup sequence:
1. App Start
2. Bootstrap Scene (contains CompositionRoot MonoBehaviour)
3. Composition Root initializes VContainer (composition), registers services
4. Load configuration (ScriptableObject defaults -> JSON overrides -> env)
5. Initialize Addressables
6. Initialize Save System
7. Initialize Networking (placeholder)
8. Initialize Audio
9. Initialize Localization
10. Initialize Game State Machine
11. Open Main Menu Scene

Backend (Gateway) startup sequence:
1. Program.cs builds WebApplication
2. Serilog configured
3. Telemetry configured
4. DI services registered
5. Middleware pipeline: CorrelationId -> ExceptionHandling -> Routing
6. Controllers mapped
7. Health/version/config endpoints exposed

## Dependency graph (summary)

- Unity client composition root is responsible for wiring all runtime services using VContainer.
- Services depend on interfaces defined in ProjectEclipse.ClientFramework (shared library) to keep implementations testable.
- Backend services reuse ProjectEclipse.Core and ProjectEclipse.Infrastructure for logging and telemetry.

## Implemented systems

- Bootstrap system (CompositionRoot MonoBehaviour)
- Composition root scaffolding (interfaces + GameStateMachine)
- Scene loading (SceneLoader MonoBehaviour + shared ISceneLoader abstraction)
- Event Bus (typed EventBus)
- Configuration system (JsonConfigurationProvider for runtime overrides)
- Save system (ISaveService interface + LocalFileSaveService implementation)
- Audio framework (IAudioService interface + Json-backed AudioService stub)
- Localization framework (ILocalizationService with default English)
- UI framework (IWindow interface + sample base classes)
- Backend infrastructure endpoints (/api/infra/*), correlation id, exception middleware, API versioning
- Unit tests for GameStateMachine, EventBus, Configuration, and basic backend controllers

## Extension points

- Add concrete VContainer installers under client/Assets/Scripts/Installers to register platform-specific services.
- Implement asynchronous Addressables initialization in the CompositionRoot.
- Implement cloud-backed save providers by implementing ISaveService.
- Replace JsonConfigurationProvider with remote-enabled provider for dynamic configuration.

## Notes & decisions

- VContainer is chosen for Unity DI. The CompositionRoot is prepared to integrate VContainer; installing the package in the Unity editor will wire registrations correctly.
- No gameplay mechanics or domain logic were implemented in Sprint 002.
- All public service contracts are interfaces so they can be mocked in tests.

