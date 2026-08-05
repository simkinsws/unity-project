using System;

namespace ProjectEclipse.ClientFramework.Preferences
{
    public sealed class PlayerPreferencesDto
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

        public PlayerPreferences ToDomain() => new PlayerPreferences
        {
            SchemaVersion = this.SchemaVersion,
            GraphicsQuality = this.GraphicsQuality,
            MusicVolume = this.MusicVolume,
            SfxVolume = this.SfxVolume,
            Vibration = this.Vibration,
            FpsLimit = this.FpsLimit,
            Language = this.Language,
            NotificationsEnabled = this.NotificationsEnabled,
            AccessibilityEnabled = this.AccessibilityEnabled,
            DarkMode = this.DarkMode
        };

        public static PlayerPreferencesDto FromDomain(PlayerPreferences p) => new PlayerPreferencesDto
        {
            SchemaVersion = p.SchemaVersion,
            GraphicsQuality = p.GraphicsQuality,
            MusicVolume = p.MusicVolume,
            SfxVolume = p.SfxVolume,
            Vibration = p.Vibration,
            FpsLimit = p.FpsLimit,
            Language = p.Language,
            NotificationsEnabled = p.NotificationsEnabled,
            AccessibilityEnabled = p.AccessibilityEnabled,
            DarkMode = p.DarkMode
        };
    }
}
