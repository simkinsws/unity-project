using System;
using System.Text.Json.Serialization;

namespace ProjectEclipse.ClientFramework.Player
{
    public sealed class PlayerProfile
    {
        public Guid PlayerId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public bool IsGuest { get; set; }
        public string? AccountId { get; set; }
        public string? AvatarId { get; set; }
        public string Language { get; set; } = "en-US";
        public string Region { get; set; } = "";
        public string DeviceId { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset LastLogin { get; set; }
        public string ClientVersion { get; set; } = string.Empty;

        [JsonConstructor]
        public PlayerProfile() { }

        public static PlayerProfile CreateGuest(string displayName, string deviceId, string clientVersion)
        {
            var now = DateTimeOffset.UtcNow;
            return new PlayerProfile
            {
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
