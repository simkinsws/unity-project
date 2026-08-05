using System;

namespace ProjectEclipse.ClientFramework.Player
{
    /// <summary>
    /// Domain model representing a player profile. This model is independent of how it is persisted.
    /// </summary>
    public sealed class PlayerProfile
    {
        /// <summary>
        /// Schema version for the PlayerProfile. Increment when changing serialized layout.
        /// </summary>
        public int SchemaVersion { get; set; } = 1;

        public Guid PlayerId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public bool IsGuest { get; set; }
        public string? AccountId { get; set; }
        public string? AvatarId { get; set; }
        public string Language { get; set; } = "en-US";
        public string Region { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset LastLogin { get; set; }
        public string ClientVersion { get; set; } = string.Empty;

        public PlayerProfile() { }

        public static PlayerProfile CreateGuest(string displayName, string deviceId, string clientVersion)
        {
            var now = DateTimeOffset.UtcNow;
            return new PlayerProfile
            {
                SchemaVersion = 1,
                PlayerId = Guid.NewGuid(),
                DisplayName = displayName,
                IsGuest = true,
                AccountId = null,
                AvatarId = null,
                Language = "en-US",
                Region = string.Empty,
                DeviceId = deviceId,
                CreatedAt = now,
                LastLogin = now,
                ClientVersion = clientVersion
            };
        }

        public void TouchLogin(string clientVersion)
        {
            LastLogin = DateTimeOffset.UtcNow;
            ClientVersion = clientVersion;
        }
    }
}
