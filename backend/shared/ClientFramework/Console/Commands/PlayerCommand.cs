using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console.Commands
{
    using ProjectEclipse.ClientFramework.Console;

    public class PlayerCommand : ICommand
    {
        public string Name => "player";
        public string Description => "Show current player profile.";
        public string Category => "Player";
        public string[] Aliases => new string[0];

        public Task<ConsoleCommandResult> ExecuteAsync(string[] args, IConsoleContext context)
        {
            var svc = context.PlayerProfileService;
            if (svc == null) return Task.FromResult(ConsoleCommandResult.Fail("PlayerProfileService not available."));
            var p = svc.Load();
            if (p == null) return Task.FromResult(ConsoleCommandResult.Ok("No player profile loaded."));
            var outp = $"PlayerId: {p.PlayerId}\nName: {p.DisplayName}\nGuest: {p.IsGuest}\nDevice: {p.DeviceId}\nClientVersion: {p.ClientVersion}";
            return Task.FromResult(ConsoleCommandResult.Ok(outp));
        }
    }
}
