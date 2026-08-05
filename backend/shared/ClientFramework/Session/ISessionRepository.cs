using System;

namespace ProjectEclipse.ClientFramework.Session
{
    public interface ISessionRepository
    {
        Session? LoadLastSession();
        void Save(Session session);
        void Delete();
    }
}
