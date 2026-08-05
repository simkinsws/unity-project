using System;

namespace ProjectEclipse.ClientFramework.Version
{
    public interface IVersionService
    {
        string GetVersion();
        string GetBuildNumber();
        string GetSemanticVersion();
        bool IsSupported(string version);
    }

    public class VersionService : IVersionService
    {
        private readonly string _version = "0.1.0";
        private readonly string _build = "0";
        private readonly string _minSupported = "0.1.0";

        public string GetVersion() => _version;
        public string GetBuildNumber() => _build;
        public string GetSemanticVersion() => _version;
        public bool IsSupported(string version) => true; // placeholder
    }
}
