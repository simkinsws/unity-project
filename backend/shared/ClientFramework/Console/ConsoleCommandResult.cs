namespace ProjectEclipse.ClientFramework.Console
{
    public sealed class ConsoleCommandResult
    {
        public bool Success { get; set; }
        public string Output { get; set; } = string.Empty;

        public static ConsoleCommandResult Ok(string output = "") => new ConsoleCommandResult { Success = true, Output = output };
        public static ConsoleCommandResult Fail(string output = "") => new ConsoleCommandResult { Success = false, Output = output };
    }
}
