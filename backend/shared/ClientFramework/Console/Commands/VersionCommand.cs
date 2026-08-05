using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console.Commands
{
    using ProjectEclipse.ClientFramework.Console;

    public class VersionCommand : ICommand
    {
        public string Name => "version";
        public string Description => "Show build and version information.";
        public string Category => "System";
        public string[] Aliases => new[] { "ver" };

        public Task<ConsoleCommandResult> ExecuteAsync(string[] args, IConsoleContext context)
        {
            var rc = context.RuntimeConfiguration?.GetAll();
            var version = rc?.Version ?? "unknown";
            var outp = $"Version: {version}";
            return Task.FromResult(ConsoleCommandResult.Ok(outp));
        }
    }
}
