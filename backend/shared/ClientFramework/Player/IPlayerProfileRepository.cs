using System;

namespace ProjectEclipse.ClientFramework.Player
{
    /// <summary>
    /// Persistence abstraction for player profiles. Implementations may store locally or in the cloud.
    /// </summary>
    public interface IPlayerProfileRepository
    {
        /// <summary>
        /// Load the persisted profile, or null if not present or unreadable.
        /// </summary>
        PlayerProfile? Load();

        /// <summary>
        /// Persist the profile.
        /// </summary>
        void Save(PlayerProfile profile);

        /// <summary>
        /// Delete the persisted profile if present.
        /// </summary>
        void Delete();
    }
}
