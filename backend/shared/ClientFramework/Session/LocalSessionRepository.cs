using System;
using System.Text.Json;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.Session
{
    public sealed class LocalSessionRepository : ISessionRepository
    {
        private readonly ISaveService _saveService;
        private const string Key = "session.json";

        public LocalSessionRepository(ISaveService saveService)
        {
            _saveService = saveService;
        }

        public Session? LoadLastSession()
        {
            try
            {
                var data = _saveService.Load(Key);
                if (data == null || data.Length == 0) return null;
                var json = System.Text.Encoding.UTF8.GetString(data);
                return JsonSerializer.Deserialize<Session>(json);
            }
            catch
            {
                return null;
            }
        }

        public void Save(Session session)
        {
            try
            {
                var json = JsonSerializer.Serialize(session);
                var bytes = System.Text.Encoding.UTF8.GetBytes(json);
                _saveService.Save(Key, bytes);
            }
            catch
            {
            }
        }

        public void Delete()
        {
            try
            {
                _saveService.Delete(Key);
            }
            catch
            {
            }
        }
    }
}
