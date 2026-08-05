using System;
using System.Collections.Generic;
using System.IO;
using ProjectEclipse.ClientFramework.Configuration;
using ProjectEclipse.ClientFramework.Save;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class RuntimeConfigurationTests
    {
        [Fact]
        public void MergeDefaultsAndOverrides_Workflow()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalConfigurationRepository(save);
            var svc = new RuntimeConfigurationService(repo);

            var defaults = new Dictionary<string, string> { ["feature.enableDebug"] = "false", ["game.maxPlayers"] = "4" };
            svc.MergeDefaults(defaults);

            Assert.Equal("false", svc.GetString("feature.enableDebug"));
            Assert.Equal("4", svc.GetString("game.maxPlayers"));

            // Save an override
            var overrides = new Dictionary<string, string> { ["feature.enableDebug"] = "true" };
            svc.SaveOverrides(overrides);

            Assert.Equal("true", svc.GetString("feature.enableDebug"));

            // Environment override
            Environment.SetEnvironmentVariable("game.maxPlayers", "8");
            svc.Reload();
            Assert.Equal("8", svc.GetString("game.maxPlayers"));

            // cleanup
            repo.Delete();
            Directory.Delete(temp, true);
        }
    }
}
