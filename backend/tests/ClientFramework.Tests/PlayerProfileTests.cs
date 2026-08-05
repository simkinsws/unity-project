using System;
using System.IO;
using System.Text;
using ProjectEclipse.ClientFramework.Player;
using ProjectEclipse.ClientFramework.Save;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class PlayerProfileRepositoryTests
    {
        [Fact]
        public void Load_MissingFile_ReturnsNull()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalPlayerProfileRepository(save);

            var loaded = repo.Load();
            Assert.Null(loaded);

            Directory.Delete(temp, true);
        }

        [Fact]
        public void Load_CorruptedJson_ReturnsNull()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            // write corrupted content
            File.WriteAllText(Path.Combine(temp, SaveKeys.PlayerProfile), "{ this is not json }");

            var repo = new LocalPlayerProfileRepository(save);
            var loaded = repo.Load();
            Assert.Null(loaded);

            Directory.Delete(temp, true);
        }

        [Fact]
        public void Load_InvalidJson_Recovery()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            // write invalid json (e.g., truncated)
            File.WriteAllText(Path.Combine(temp, SaveKeys.PlayerProfile), "{\"PlayerId\": \"not-a-guid\"");

            var repo = new LocalPlayerProfileRepository(save);
            var loaded = repo.Load();
            Assert.Null(loaded);

            Directory.Delete(temp, true);
        }
    }

    public class PlayerProfileServiceTests
    {
        [Fact]
        public void EnsureProfile_CreatesGuestWhenMissing()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalPlayerProfileRepository(save);
            var svc = new PlayerProfileService(repo);

            var p = svc.EnsureProfile("G1", "device-1", "0.1.0");
            Assert.NotNull(p);
            Assert.True(p.IsGuest);

            // cleanup
            repo.Delete();
            Directory.Delete(temp, true);
        }

        [Fact]
        public void SaveAndLoad_Roundtrip()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalPlayerProfileRepository(save);
            var svc = new PlayerProfileService(repo);

            var created = svc.CreateGuest("G2", "device-2", "0.1.0");
            var loaded = svc.Load();
            Assert.NotNull(loaded);
            Assert.Equal(created.PlayerId, loaded!.PlayerId);

            // cleanup
            repo.Delete();
            Directory.Delete(temp, true);
        }
    }
}
