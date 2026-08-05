using System;
using System.Text.Json;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.Configuration
{
    public sealed class LocalConfigurationRepository : IConfigurationRepository
    {
        private readonly ISaveService _saveService;
        private const string Key = "configuration.json";

        public LocalConfigurationRepository(ISaveService saveService)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
        }

        public RuntimeConfiguration? Load()
        {
            try
            {
                var data = _saveService.Load(Key);
                if (data == null || data.Length == 0) return null;
                var json = System.Text.Encoding.UTF8.GetString(data);
                return JsonSerializer.Deserialize<RuntimeConfiguration>(json);
            }
            catch
            {
                return null;
            }
        }

        public void Save(RuntimeConfiguration config)
        {
            try
            {
                var json = JsonSerializer.Serialize(config);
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
