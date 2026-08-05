using System;
using System.Collections.Generic;
using System.Text.Json;
using ProjectEclipse.ClientFramework.Save;

namespace ProjectEclipse.ClientFramework.FeatureFlags
{
    public sealed class FeatureFlag
    {
        public string Name { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public int RolloutPercent { get; set; } = 100; // 0-100
        public int SchemaVersion { get; set; } = 1;
    }

    public interface IFeatureFlagRepository
    {
        IEnumerable<FeatureFlag> LoadAll();
        void SaveAll(IEnumerable<FeatureFlag> flags);
    }

    public sealed class LocalFeatureFlagRepository : IFeatureFlagRepository
    {
        private readonly ISaveService _saveService;
        private const string Key = "feature_flags.json";

        public LocalFeatureFlagRepository(ISaveService saveService)
        {
            _saveService = saveService;
        }

        public IEnumerable<FeatureFlag> LoadAll()
        {
            try
            {
                var data = _saveService.Load(Key);
                if (data == null || data.Length == 0) return Array.Empty<FeatureFlag>();
                var json = System.Text.Encoding.UTF8.GetString(data);
                return JsonSerializer.Deserialize<List<FeatureFlag>>(json) ?? Array.Empty<FeatureFlag>();
            }
            catch
            {
                return Array.Empty<FeatureFlag>();
            }
        }

        public void SaveAll(IEnumerable<FeatureFlag> flags)
        {
            try
            {
                var json = JsonSerializer.Serialize(flags);
                var bytes = System.Text.Encoding.UTF8.GetBytes(json);
                _saveService.Save(Key, bytes);
            }
            catch
            {
            }
        }
    }

    public class FeatureFlagService
    {
        private readonly IFeatureFlagRepository _repository;

        public FeatureFlagService(IFeatureFlagRepository repository)
        {
            _repository = repository;
        }

        public bool IsEnabled(string flagName, Guid? playerId = null)
        {
            var flags = _repository.LoadAll();
            foreach (var f in flags)
            {
                if (string.Equals(f.Name, flagName, StringComparison.OrdinalIgnoreCase))
                {
                    if (!f.Enabled) return false;
                    if (f.RolloutPercent >= 100) return true;
                    if (playerId == null) return f.RolloutPercent > 0;
                    // simple percentage rollout based on playerId hash
                    var hash = Math.Abs(playerId.GetHashCode());
                    var mod = hash % 100;
                    return mod < f.RolloutPercent;
                }
            }
            return false;
        }
    }
}
