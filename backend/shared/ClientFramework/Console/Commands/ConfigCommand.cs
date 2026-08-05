using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console.Commands
{
    using ProjectEclipse.ClientFramework.Console;

    public class ConfigCommand : ICommand
    {
        public string Name => "config";
        public string Description => "Get or set runtime configuration: config get <key> | config set <key> <value>";
        public string Category => "System";
        public string[] Aliases => new string[0];

        public Task<ConsoleCommandResult> ExecuteAsync(string[] args, IConsoleContext context)
        {
            if (args.Length == 0) return Task.FromResult(ConsoleCommandResult.Fail("Usage: config get <key> | config set <key> <value>"));
            var svc = context.RuntimeConfiguration;
            if (svc == null) return Task.FromResult(ConsoleCommandResult.Fail("RuntimeConfiguration service not available."));

            var op = args[0].ToLowerInvariant();
            if (op == "get" && args.Length == 2)
            {
                var val = svc.GetString(args[1]);
                return Task.FromResult(ConsoleCommandResult.Ok(val ?? "(null)"));
            }
            if (op == "set" && args.Length >= 3)
            {
                var key = args[1];
                var val = args[2];
                var dict = new System.Collections.Generic.Dictionary<string, string> { [key] = val };
                svc.SaveOverrides(dict);
                return Task.FromResult(ConsoleCommandResult.Ok($"Set {key} = {val}"));
            }

            return Task.FromResult(ConsoleCommandResult.Fail("Usage: config get <key> | config set <key> <value>"));
        }
    }
}
