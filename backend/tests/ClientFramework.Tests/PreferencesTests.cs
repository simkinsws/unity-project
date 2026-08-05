using System;
using System.IO;
using ProjectEclipse.ClientFramework.Preferences;
using ProjectEclipse.ClientFramework.Save;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class PreferencesRepositoryTests
    {
        [Fact]
        public void Load_MissingFile_ReturnsNull()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalPreferencesRepository(save);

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
            File.WriteAllText(Path.Combine(temp, Save.SaveKeys.Preferences), "{ not json }");

            var repo = new LocalPreferencesRepository(save);
            var loaded = repo.Load();
            Assert.Null(loaded);

            Directory.Delete(temp, true);
        }
    }

    public class PreferencesServiceTests
    {
        [Fact]
        public void EnsurePreferences_CreatesDefaultsWhenMissing()
        {
            var temp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var repo = new LocalPreferencesRepository(save);
            var svc = new PreferencesService(repo);

            var p = svc.GetPreferences();
            Assert.NotNull(p);
            Assert.Equal("Medium", p.GraphicsQuality);
            Assert.Equal(1.0f, p.MusicVolume);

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
            var repo = new LocalPreferencesRepository(save);
            var svc = new PreferencesService(repo);

            var p = svc.GetPreferences();
            p.MusicVolume = 0.3f;
            svc.SavePreferences(p);

            var loaded = repo.Load();
            Assert.NotNull(loaded);
            Assert.Equal(0.3f, loaded!.MusicVolume);

            // cleanup
            repo.Delete();
            Directory.Delete(temp, true);
        }
    }
}
