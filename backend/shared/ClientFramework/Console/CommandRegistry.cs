using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ProjectEclipse.ClientFramework.Console
{
    public class CommandRegistry
    {
        private readonly Dictionary<string, ICommand> _commands = new Dictionary<string, ICommand>(StringComparer.OrdinalIgnoreCase);
        private readonly IServiceProvider? _serviceProvider;

        public IReadOnlyCollection<ICommand> Commands => _commands.Values;

        public CommandRegistry() { }

        public CommandRegistry(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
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
                    ICommand? inst = null;
                    if (_serviceProvider != null)
                    {
                        try
                        {
                            var srv = _serviceProvider.GetService(t);
                            if (srv is ICommand cmd) inst = cmd;
                        }
                        catch { }
                    }

                    if (inst == null)
                    {
                        // try parameterless constructor fallback
                        inst = Activator.CreateInstance(t) as ICommand;
                    }

                    if (inst != null) Register(inst);
                }
                catch
                {
                    // ignore types we can't instantiate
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
            // simple suggestion logic: startswith, contains, then fallback to closest by length similarity
            var suggestions = _commands.Keys
                .Where(k => k.Contains(input, StringComparison.OrdinalIgnoreCase) || k.StartsWith(input, StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .OrderBy(k => k)
                .Take(max)
                .ToList();

            if (suggestions.Count > 0) return suggestions;

            // fallback: order by Levenshtein distance (smallest first)
            var ranked = _commands.Keys
                .Select(k => new { Key = k, D = LevenshteinDistance(k, input) })
                .OrderBy(x => x.D)
                .ThenBy(x => x.Key)
                .Take(max)
                .Select(x => x.Key);
            return ranked;
        }

        private static int LevenshteinDistance(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return b.Length;
            if (string.IsNullOrEmpty(b)) return a.Length;

            var costs = new int[b.Length + 1];
            for (int j = 0; j <= b.Length; j++) costs[j] = j;
            for (int i = 1; i <= a.Length; i++)
            {
                costs[0] = i;
                int prev = i - 1;
                for (int j = 1; j <= b.Length; j++)
                {
                    int current = costs[j];
                    int add = prev + (a[i - 1] == b[j - 1] ? 0 : 1);
                    int replace = prev + 1;
                    int delete = current + 1;
                    prev = current;
                    costs[j] = Math.Min(Math.Min(add, replace), delete);
                }
            }
            return costs[b.Length];
        }
    }
}
