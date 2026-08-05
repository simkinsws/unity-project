using Xunit;
using ProjectEclipse.ClientFramework.Audio;
using System.IO;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class AudioTests
    {
        [Fact]
        public void JsonAudioServicePersistsSettings()
        {
            var temp = Path.Combine(Path.GetTempPath(), "audio-test.json");
            if (File.Exists(temp)) File.Delete(temp);
            var svc = new JsonAudioService(temp);
            svc.SetMusicVolume(0.3f);
            svc.SetSfxVolume(0.6f);

            var svc2 = new JsonAudioService(temp);
            Assert.Equal(0.3f, svc2.GetMusicVolume());
            Assert.Equal(0.6f, svc2.GetSfxVolume());

            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
