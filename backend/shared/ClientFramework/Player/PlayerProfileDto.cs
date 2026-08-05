using System;

namespace ProjectEclipse.ClientFramework.Player
{
    /// <summary>
    /// DTO used for serialization of PlayerProfile. Keeps persistence concerns separate from domain model.
    /// </summary>
    public sealed class PlayerProfileDto
    {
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

        public PlayerProfile ToDomain()
        {
            return new PlayerProfile
            {
                SchemaVersion = this.SchemaVersion,
                PlayerId = this.PlayerId,
                DisplayName = this.DisplayName,
                IsGuest = this.IsGuest,
                AccountId = this.AccountId,
                AvatarId = this.AvatarId,
                Language = this.Language,
                Region = this.Region,
                DeviceId = this.DeviceId,
                CreatedAt = this.CreatedAt,
                LastLogin = this.LastLogin,
                ClientVersion = this.ClientVersion
            };
        }

        public static PlayerProfileDto FromDomain(PlayerProfile p)
        {
            return new PlayerProfileDto
            {
                SchemaVersion = p.SchemaVersion,
                PlayerId = p.PlayerId,
                DisplayName = p.DisplayName,
                IsGuest = p.IsGuest,
                AccountId = p.AccountId,
                AvatarId = p.AvatarId,
                Language = p.Language,
                Region = p.Region,
                DeviceId = p.DeviceId,
                CreatedAt = p.CreatedAt,
                LastLogin = p.LastLogin,
                ClientVersion = p.ClientVersion
            };
        }
    }
}
