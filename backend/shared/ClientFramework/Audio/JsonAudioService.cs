using System.IO;
using System.Text.Json;

namespace ProjectEclipse.ClientFramework.Audio
{
    /// <summary>
    /// Minimal audio service that persists volume settings to a local JSON file.
    /// Playback is not implemented here (this is a runtime adapter point for Unity AudioSource-based implementations).
    /// </summary>
    public sealed class JsonAudioService : IAudioService
    {
        private readonly string _path;
        private float _musicVolume = 1.0f;
        private float _sfxVolume = 1.0f;

        private sealed class Settings { public float Music { get; set; } = 1.0f; public float Sfx { get; set; } = 1.0f; }

        public JsonAudioService(string? path = null)
        {
            _path = path ?? Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "ProjectEclipse", "audio.json");
            Load();
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(_path)) return;
                var json = File.ReadAllText(_path);
                var s = JsonSerializer.Deserialize<Settings>(json);
                if (s != null)
                {
                    _musicVolume = s.Music;
                    _sfxVolume = s.Sfx;
                }
            }
            catch
            {
                // ignore corrupt settings
            }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path) ?? string.Empty);
                var s = new Settings { Music = _musicVolume, Sfx = _sfxVolume };
                File.WriteAllText(_path, JsonSerializer.Serialize(s));
            }
            catch
            {
            }
        }

        public void SetMusicVolume(float value)
        {
            _musicVolume = Clamp01(value);
            SaveSettings();
        }

        public void SetSfxVolume(float value)
        {
            _sfxVolume = Clamp01(value);
            SaveSettings();
        }

        public float GetMusicVolume() => _musicVolume;
        public float GetSfxVolume() => _sfxVolume;

        public void PlayMusic(string musicId)
        {
            // runtime integration point - implement via Unity AudioSources in client composition root.
        }

        public void StopMusic() { }
        public void PlaySfx(string sfxId) { }

        private static float Clamp01(float v) => v < 0 ? 0 : (v > 1 ? 1 : v);
    }
}
