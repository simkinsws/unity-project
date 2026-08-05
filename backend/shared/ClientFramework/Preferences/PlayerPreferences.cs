using System;

namespace ProjectEclipse.ClientFramework.Preferences
{
    public sealed class PlayerPreferences
    {
        public int SchemaVersion { get; set; } = 1;

        public string GraphicsQuality { get; set; } = "Medium";
        public float MusicVolume { get; set; } = 1.0f;
        public float SfxVolume { get; set; } = 1.0f;
        public bool Vibration { get; set; } = true;
        public int FpsLimit { get; set; } = 60;
        public string Language { get; set; } = "en-US";
        public bool NotificationsEnabled { get; set; } = true;
        public bool AccessibilityEnabled { get; set; } = false;
        public bool DarkMode { get; set; } = false;

        public PlayerPreferences() { }

        public static PlayerPreferences Defaults() => new PlayerPreferences();
    }
}
