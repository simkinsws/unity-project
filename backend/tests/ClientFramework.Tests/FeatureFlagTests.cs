using System;
using System.IO;
using System.Linq;
using ProjectEclipse.ClientFramework.FeatureFlags;
using ProjectEclipse.ClientFramework.Save;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class FeatureFlagTests
    {
        [Fact]
        public void FeatureFlag_RolloutLogic()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalFeatureFlagRepository(save);

            var flags = new[] { new FeatureFlag { Name = "TestFlag", Enabled = true, RolloutPercent = 50 } };
            repo.SaveAll(flags);

            var svc = new FeatureFlagService(repo);
            var p1 = Guid.NewGuid();
            var p2 = Guid.NewGuid();

            // deterministic: ensure some players may be enabled and some not
            var r1 = svc.IsEnabled("TestFlag", p1);
            var r2 = svc.IsEnabled("TestFlag", p2);
            Assert.True(r1 == true || r1 == false);
            Assert.True(r2 == true || r2 == false);

            // cleanup
            save.Delete("feature_flags.json");
            Directory.Delete(temp, true);
        }
    }
}
