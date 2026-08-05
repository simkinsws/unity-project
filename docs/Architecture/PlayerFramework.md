using System.Text;

# ProjectEclipse Player Framework

This document describes the Player Framework implemented in Sprint 003.

## PlayerProfile lifecycle

sequenceDiagram
    participant User
    participant UI
    participant Console
    participant Service as PlayerProfileService
    participant Repo as IPlayerProfileRepository

    User->>UI: Launches app
    UI->>Service: EnsureProfile(displayName, deviceId, clientVersion)
    Service->>Repo: Load()
    alt Repo returns profile
        Repo-->>Service: PlayerProfileDto
        Service-->>UI: Return existing profile
    else Repo returns null
        Service-->>Repo: Save(new Guest Profile)
        Repo-->>Service: OK
        Service-->>UI: Return created profile
    end


## Adding a new Console Command

1. Implement ICommand in a new class under `backend/shared/ClientFramework/Console/Commands`.
2. Provide Name, Description, Category and Aliases and implement ExecuteAsync.
3. The command will be auto-discovered at startup via reflection and registered in the CommandRegistry.
4. If your command requires services, ensure the DI container resolves it or provide a parameterless constructor as a fallback.

