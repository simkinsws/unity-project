using System;
using System.Text.Json;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.Preferences
{
    public sealed class LocalPreferencesRepository : IPreferencesRepository
    {
        private readonly ProjectEclipse.ClientFramework.Save.ISaveService _saveService;

        public LocalPreferencesRepository(ProjectEclipse.ClientFramework.Save.ISaveService saveService)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
        }

        public PlayerPreferences? Load()
        {
            try
            {
                var data = _saveService.Load(Save.SaveKeys.Preferences);
                if (data == null || data.Length == 0) return null;
                var json = System.Text.Encoding.UTF8.GetString(data);
                var dto = JsonSerializer.Deserialize<PlayerPreferencesDto>(json);
                if (dto == null) return null;
                if (dto.SchemaVersion != 1)
                {
                    // migration placeholder
                }
                return dto.ToDomain();
            }
            catch
            {
                return null;
            }
        }

        public void Save(PlayerPreferences prefs)
        {
            var dto = PlayerPreferencesDto.FromDomain(prefs);
            var json = JsonSerializer.Serialize(dto);
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            _saveService.Save(Save.SaveKeys.Preferences, bytes);
        }

        public void Delete()
        {
            try
            {
                _saveService.Delete(Save.SaveKeys.Preferences);
            }
            catch
            {
            }
        }
    }
}
