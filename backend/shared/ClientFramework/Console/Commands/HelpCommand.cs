using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console.Commands
{
    using ProjectEclipse.ClientFramework.Console;

    public class HelpCommand : ICommand
    {
        public string Name => "help";
        public string Description => "Show help for commands or a specific category.";
        public string Category => "System";
        public string[] Aliases => new[] { "h", "?" };

        public Task<ConsoleCommandResult> ExecuteAsync(string[] args, IConsoleContext context)
        {
            var registry = context.GetService("CommandRegistry") as CommandRegistry;
            if (registry == null)
            {
                return Task.FromResult(ConsoleCommandResult.Ok("Command registry not available in context."));
            }

            if (args.Length == 0)
            {
                var groups = new System.Text.StringBuilder();
                foreach (var c in registry.Commands)
                {
                    groups.AppendLine($"{c.Name} - {c.Description} [{c.Category}]");
                }
                return Task.FromResult(ConsoleCommandResult.Ok(groups.ToString()));
            }

            var category = args[0];
            var list = registry.GetCommandsByCategory(category);
            var sb = new System.Text.StringBuilder();
            foreach (var c in list)
            {
                sb.AppendLine($"{c.Name} - {c.Description}");
            }
            if (sb.Length == 0) sb.AppendLine($"No commands found in category '{category}'.");
            return Task.FromResult(ConsoleCommandResult.Ok(sb.ToString()));
        }
    }
}
