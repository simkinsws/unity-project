using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console.Commands
{
    using ProjectEclipse.ClientFramework.Console;

    public class ClearCommand : ICommand
    {
        public string Name => "clear";
        public string Description => "Clear console output.";
        public string Category => "System";
        public string[] Aliases => new string[0];

        public Task<ConsoleCommandResult> ExecuteAsync(string[] args, IConsoleContext context)
        {
            return Task.FromResult(ConsoleCommandResult.Ok("__clear__"));
        }
    }
}
