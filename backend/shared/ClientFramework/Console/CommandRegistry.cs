using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ProjectEclipse.ClientFramework.Console
{
    public class CommandRegistry
    {
        private readonly Dictionary<string, ICommand> _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyCollection<ICommand> Commands => _commands.Values;

        public CommandRegistry()
        {
        }

        public void Register(ICommand cmd)
        {
            if (cmd == null) return;
            if (!_commands.ContainsKey(cmd.Name)) _commands[cmd.Name] = cmd;
            foreach (var a in cmd.Aliases ?? Array.Empty<string>())
            {
                if (!_commands.ContainsKey(a)) _commands[a] = cmd;
            }
        }

        public void RegisterAllFromAssembly(Assembly assembly)
        {
            var types = assembly.GetTypes().Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
            foreach (var t in types)
            {
                try
                {
                    var inst = Activator.CreateInstance(t) as ICommand;
                    if (inst != null) Register(inst);
                }
                catch
                {
                    // ignore types we can't instantiate via parameterless constructor
                }
            }
        }

        public void RegisterAllFromAppDomain()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    RegisterAllFromAssembly(asm);
                }
                catch { }
            }
        }

        public ICommand? Find(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            _commands.TryGetValue(name, out var cmd);
            return cmd;
        }

        public IEnumerable<string> GetCompletions(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix)) return _commands.Keys.Distinct().OrderBy(k => k);
            return _commands.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Distinct().OrderBy(k => k);
        }

        public IEnumerable<ICommand> GetCommandsByCategory(string category)
        {
            return _commands.Values.Where(c => string.Equals(c.Category, category, StringComparison.OrdinalIgnoreCase)).Distinct();
        }

        public IEnumerable<string> SuggestClosest(string input, int max = 5)
        {
            // simple Levenshtein distance could be added; for now use startswith and contains, then alphabetical
            var suggestions = _commands.Keys
                .Where(k => k.Contains(input, StringComparison.OrdinalIgnoreCase) || k.StartsWith(input, StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .OrderBy(k => k)
                .Take(max);
            return suggestions;
        }
    }
}
