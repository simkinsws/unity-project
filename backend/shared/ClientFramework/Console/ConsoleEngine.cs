using System;
using System.Threading.Tasks;

namespace ProjectEclipse.ClientFramework.Console
{
    public class ConsoleEngine
    {
        private readonly CommandRegistry _registry;

        public ConsoleEngine(CommandRegistry registry)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
        }

        public async Task<ConsoleLogEntry> ExecuteAsync(string input, IConsoleContext context)
        {
            try
            {
                var (cmdName, args) = CommandParser.Parse(input);
                if (string.IsNullOrWhiteSpace(cmdName))
                {
                    return new ConsoleLogEntry { Level = ConsoleLogLevel.Warning, Message = "No command entered." };
                }

                var cmd = _registry.Find(cmdName);
                if (cmd == null)
                {
                    var suggestion = string.Join(", ", _registry.SuggestClosest(cmdName));
                    var msg = $"Unknown command '{cmdName}'." + (string.IsNullOrEmpty(suggestion) ? string.Empty : $" Did you mean: {suggestion}?");
                    return new ConsoleLogEntry { Level = ConsoleLogLevel.Error, Message = msg };
                }

                var res = await cmd.ExecuteAsync(args, context).ConfigureAwait(false);
                var level = res.Success ? ConsoleLogLevel.Success : ConsoleLogLevel.Error;
                return new ConsoleLogEntry { Level = level, Message = res.Output, Category = cmd.Category };
            }
            catch (Exception ex)
            {
                return new ConsoleLogEntry { Level = ConsoleLogLevel.Error, Message = "Command execution failed: " + ex.Message };
            }
        }
    }
}
