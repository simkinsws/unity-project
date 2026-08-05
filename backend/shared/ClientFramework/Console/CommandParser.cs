using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectEclipse.ClientFramework.Console
{
    public sealed class CommandParser
    {
        // Parses a command line into command name and args. Supports quoted args.
        public static (string command, string[] args) Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return (string.Empty, Array.Empty<string>());

            var parts = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < input.Length; i++)
            {
                var c = input[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (char.IsWhiteSpace(c) && !inQuotes)
                {
                    if (sb.Length > 0)
                    {
                        parts.Add(sb.ToString());
                        sb.Clear();
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }

            if (sb.Length > 0) parts.Add(sb.ToString());
            if (parts.Count == 0) return (string.Empty, Array.Empty<string>());

            var cmd = parts[0];
            var args = parts.Count > 1 ? parts.GetRange(1, parts.Count - 1).ToArray() : Array.Empty<string>();
            return (cmd, args);
        }
    }
}
