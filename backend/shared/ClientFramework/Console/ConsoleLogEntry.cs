using System;

namespace ProjectEclipse.ClientFramework.Console
{
    public enum ConsoleLogLevel
    {
        Info,
        Warning,
        Error,
        Success,
        Command
    }

    public sealed class ConsoleLogEntry
    {
        public ConsoleLogLevel Level { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Category { get; set; }
        public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    }
}
