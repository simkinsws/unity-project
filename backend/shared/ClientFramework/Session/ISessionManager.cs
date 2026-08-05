using System;

namespace ProjectEclipse.ClientFramework.Session
{
    public interface ISessionManager
    {
        Session? CurrentSession { get; }
        void StartSession(Guid playerId);
        void EndSession();
        void Pause();
        void Resume();
        TimeSpan GetPlayTime();
    }
}
