using System;
using System.IO;
using System.Text;
using ProjectEclipse.ClientFramework.Player;
using ProjectEclipse.ClientFramework.Save;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class PlayerProfileTests
    {
        [Fact]
        public void CreateGuest_PersistsAndLoads()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var svc = new PlayerProfileService(save);

            var profile = svc.CreateGuest("Guest123", "device-1", "0.1.0");
            Assert.NotEqual(Guid.Empty, profile.PlayerId);
            Assert.True(profile.IsGuest);
            Assert.Equal("Guest123", profile.DisplayName);

            var loaded = svc.Load();
            Assert.NotNull(loaded);
            Assert.Equal(profile.PlayerId, loaded!.PlayerId);
            Assert.Equal("Guest123", loaded.DisplayName);

            // cleanup
            save.Delete("player_profile.json");
            Directory.Delete(temp, true);
        }

        [Fact]
        public void EnsureProfile_UpdatesLastLogin()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var svc = new PlayerProfileService(save);

            var profile = svc.CreateGuest("G1", "device-1", "0.1.0");
            var before = profile.LastLogin;

            System.Threading.Thread.Sleep(10);
            var ensured = svc.EnsureProfile("G1", "device-1", "0.1.1");
            Assert.Equal(profile.PlayerId, ensured.PlayerId);
            Assert.NotEqual(before, ensured.LastLogin);
            Assert.Equal("0.1.1", ensured.ClientVersion);

            // cleanup
            save.Delete("player_profile.json");
            Directory.Delete(temp, true);
        }
    }
}
