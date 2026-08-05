using ProjectEclipse.ClientFramework.Player;
using ProjectEclipse.ClientFramework.Configuration;
using ProjectEclipse.ClientFramework.Session;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.Console
{
    public interface IConsoleContext
    {
        IPlayerProfileService? PlayerProfileService { get; }
        RuntimeConfigurationService? RuntimeConfiguration { get; }
        ISessionManager? SessionManager { get; }
        ProjectEclipse.ClientFramework.ISaveService? SaveService { get; }
        // Add other services as needed (VersionManager, Analytics, SceneService) — optional and may be null.
        object? GetService(string serviceName);
    }
}
