using System;

namespace ProjectEclipse.ClientFramework.Player
{
    public interface IPlayerProfileService
    {
        PlayerProfile? Load();
        void Save(PlayerProfile profile);
        PlayerProfile CreateGuest(string displayName, string deviceId, string clientVersion);
        PlayerProfile EnsureProfile(string displayName, string deviceId, string clientVersion);
    }
}
