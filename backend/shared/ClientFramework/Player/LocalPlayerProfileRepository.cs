using System;
using System.Text.Json;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.Player
{
    /// <summary>
    /// Local file-based implementation of IPlayerProfileRepository using ISaveService.
    /// This keeps persistence concerns isolated so a cloud repository can replace it later.
    /// </summary>
    public sealed class LocalPlayerProfileRepository : IPlayerProfileRepository
    {
        private readonly ISaveService _saveService;

        public LocalPlayerProfileRepository(ISaveService saveService)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
        }

        public PlayerProfile? Load()
        {
            try
            {
                var data = _saveService.Load(SaveKeys.PlayerProfile);
                if (data == null || data.Length == 0) return null;

                var json = System.Text.Encoding.UTF8.GetString(data);
                var dto = JsonSerializer.Deserialize<PlayerProfileDto>(json);
                if (dto == null) return null;

                // Simple migration point based on dto.SchemaVersion
                if (dto.SchemaVersion != 1)
                {
                    // Future migration logic would go here.
                }

                return dto.ToDomain();
            }
            catch
            {
                // If deserialization fails or other issues occur, return null to indicate no usable profile.
                return null;
            }
        }

        public void Save(PlayerProfile profile)
        {
            var dto = PlayerProfileDto.FromDomain(profile);
            var json = JsonSerializer.Serialize(dto);
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            _saveService.Save(SaveKeys.PlayerProfile, bytes);
        }

        public void Delete()
        {
            try
            {
                _saveService.Delete(SaveKeys.PlayerProfile);
            }
            catch
            {
                // ignore
            }
        }
    }
}
