using System;
using System.Text.Json;

namespace ProjectEclipse.ClientFramework.Player
{
    public class PlayerProfileService : IPlayerProfileService
    {
        private const string SaveKey = "player_profile.json";
        private readonly Save.ISaveService _saveService;

        public PlayerProfileService(Save.ISaveService saveService)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
        }

        public PlayerProfile? Load()
        {
            var data = _saveService.Load(SaveKey);
            if (data == null || data.Length == 0) return null;
            try
            {
                return JsonSerializer.Deserialize<PlayerProfile>(System.Text.Encoding.UTF8.GetString(data));
            }
            catch
            {
                return null;
            }
        }

        public void Save(PlayerProfile profile)
        {
            var json = JsonSerializer.Serialize(profile);
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);
            _saveService.Save(SaveKey, bytes);
        }

        public PlayerProfile CreateGuest(string displayName, string deviceId, string clientVersion)
        {
            var profile = PlayerProfile.CreateGuest(displayName, deviceId, clientVersion);
            Save(profile);
            return profile;
        }

        public PlayerProfile EnsureProfile(string displayName, string deviceId, string clientVersion)
        {
            var existing = Load();
            if (existing != null)
            {
                existing.TouchLogin(clientVersion);
                Save(existing);
                return existing;
            }

            return CreateGuest(displayName, deviceId, clientVersion);
        }
    }
}
