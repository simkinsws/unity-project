using System;

namespace ProjectEclipse.ClientFramework.Player
{
    public class PlayerProfileService : IPlayerProfileService
    {
        private readonly IPlayerProfileRepository _repository;

        public PlayerProfileService(IPlayerProfileRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public PlayerProfile? Load() => _repository.Load();

        public void Save(PlayerProfile profile) => _repository.Save(profile);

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
