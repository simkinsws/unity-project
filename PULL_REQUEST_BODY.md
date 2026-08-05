# Pull Request: Sprint 002 — Core Framework

This pull request contains the complete implementation of Sprint 002 on the feature branch `feature/sprint-002-core-framework`.

Summary
-------
Sprint 002 transforms the repository from infrastructure-only into a functional core framework for the Unity client and the ASP.NET Core backend. No gameplay systems were implemented; everything added is reusable infrastructure.

Key additions (high level)
- Client bootstrap flow (CompositionRoot), Game State Machine, Scene management, Event Bus, Configuration, Save, Audio, Localization, UI frameworks (foundation only), Addressables initialization points, and VContainer integration guidance.
- Backend Gateway: CorrelationId middleware, Exception Handling middleware (ProblemDetails), API versioning, health/version/config endpoints, structured logging enhancements.
- Shared library: ProjectEclipse.ClientFramework with interfaces and implementations used by the client and tests.
- Unit tests: xUnit tests for GameStateMachine, EventBus, Configuration, Save, Audio, Localization; Gateway integration tests.
- Documentation: docs/Architecture/CoreFramework.md and sprint change log.

Notes & Checklist
-----------------
- All changes are on branch `feature/sprint-002-core-framework`. The default branch is `main`.
- CI workflows remain in `ci-workflows/` and must be moved into `.github/workflows/` by a repository maintainer to enable automated runs.
- VContainer is not forcibly added to the Unity manifest to avoid imposing package choices — instructions in docs explain how to add it via Unity Package Manager and how to add installers.

Acceptance criteria
-------------------
- Project builds and tests pass locally (backend). See `backend/tests` for test projects.
- Unity client bootstrap loads `Bootstrap.unity` and transitions to `MainMenu.unity`.
- Game State Machine, Event Bus, Configuration, and Save abstractions are present and tested.

Files changed
-------------
See the branch `feature/sprint-002-core-framework` for the full list of files and commits. Highlights include:
- backend/shared/ClientFramework/*
- backend/shared/Infrastructure/Middleware/*
- backend/src/Gateway/Controllers/InfrastructureController.cs
- backend/src/Gateway/Program.cs
- backend/tests/*
- client/Assets/Scripts/*
- client/Assets/Scenes/Bootstrap.unity
- client/Assets/Scenes/MainMenu.unity
- docs/Architecture/CoreFramework.md

Merging guidance
----------------
- This PR introduces Unity binary files and new NuGet package references for backend tests. Reviewers should confirm Unity scenes in the editor and run backend tests locally.
- To enable CI, a maintainer must move the `ci-workflows` files into `.github/workflows/`.

