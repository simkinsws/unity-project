using System.Collections.Generic;

namespace ProjectEclipse.ClientFramework.Configuration
{
    /// <summary>
    /// Simple runtime configuration model. Stores key/value settings as strings for flexibility.
    /// </summary>
    public sealed class RuntimeConfiguration
    {
        public int SchemaVersion { get; set; } = 1;
        public string Version { get; set; } = "1.0";
        public Dictionary<string, string> Settings { get; set; } = new Dictionary<string, string>();
    }
}
