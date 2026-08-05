using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console
{
    public interface ICommand
    {
        string Name { get; }
        string Description { get; }
        string Category { get; }
        string[] Aliases { get; }
        Task<ConsoleCommandResult> ExecuteAsync(string[] args, IConsoleContext context);
    }
}
