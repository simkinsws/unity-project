%%{init: { 'theme': 'default' }}%%

# Bootstrap Flow

```mermaid
sequenceDiagram
    participant Editor
    participant Bootstrap
    participant CompositionRoot
    participant Services
    Editor->>Bootstrap: Open project / Play
    Bootstrap->>CompositionRoot: Initialize
    CompositionRoot->>Services: Register services (DI)
    CompositionRoot-->>Bootstrap: DI container ready
    Bootstrap->>SceneManager: Load MainMenu
    SceneManager->>MainMenu: Start
```

# Player Lifecycle

```mermaid
sequenceDiagram
    participant UI
    participant PlayerService
    participant PlayerRepo
    UI->>PlayerService: EnsureProfile(displayName, deviceId)
    PlayerService->>PlayerRepo: Load()
    alt profile exists
        PlayerRepo-->>PlayerService: PlayerProfileDto
        PlayerService-->>UI: return domain profile
    else
        PlayerService->>PlayerRepo: Save(new guest profile)
        PlayerRepo-->>PlayerService: ok
        PlayerService-->>UI: return created profile
    end
```

# Session Lifecycle

```mermaid
sequenceDiagram
    participant App
    participant SessionManager
    participant SessionRepo
    App->>SessionManager: StartSession(playerId)
    SessionManager->>SessionRepo: Save(session)
    App->>SessionManager: Pause()
    SessionManager->>SessionRepo: Save(updated playtime)
    App->>SessionManager: Resume()
    App->>SessionManager: EndSession()
    SessionManager->>SessionRepo: Save(end time)
```

# Dependency Injection (CompositionRoot)

```mermaid
sequenceDiagram
    participant CompositionRoot
    participant DIContainer
    participant Services
    CompositionRoot->>DIContainer: Register(ServiceA, ServiceB, ...)
    DIContainer-->>CompositionRoot: Container ready
    App->>DIContainer: Resolve(Service)
    DIContainer-->>App: Service instance
```

# Developer Console Execution

```mermaid
sequenceDiagram
    participant UI
    participant ConsoleEngine
    participant CommandRegistry
    participant Command
    participant Services
    UI->>ConsoleEngine: Submit(raw input)
    ConsoleEngine->>CommandRegistry: Parse & Find(command)
    ConsoleEngine->>Command: Execute(args, context)
    Command->>Services: Perform actions (e.g., config, player)
    Command-->>ConsoleEngine: Result
    ConsoleEngine-->>UI: ConsoleLogEntry
```

# Feature Flag Resolution

```mermaid
sequenceDiagram
    participant Service
    participant Repo
    participant Player
    Player->>Service: IsEnabled(flag, playerId)
    Service->>Repo: LoadAll()
    Repo-->>Service: Flags
    Service->>Service: Evaluate(enabled + rollout)
    Service-->>Player: True/False
```
