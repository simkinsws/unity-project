using System;
using System.Collections.Generic;

namespace ProjectEclipse.ClientFramework.Configuration
{
    /// <summary>
    /// Runtime configuration service that merges ScriptableObject defaults (client), persisted JSON overrides, and environment overrides.
    /// Provides typed accessors and a Reload mechanism for hot-reload placeholder.
    /// </summary>
    public class RuntimeConfigurationService
    {
        private readonly IConfigurationRepository _repository;
        private readonly Dictionary<string, string> _defaults = new Dictionary<string, string>();
        private RuntimeConfiguration _config = new RuntimeConfiguration();

        public RuntimeConfigurationService(IConfigurationRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            // initialize with empty config
            _config = new RuntimeConfiguration();
        }

        /// <summary>
        /// Merge defaults (e.g., from ScriptableObject) into the base configuration.
        /// </summary>
        public void MergeDefaults(Dictionary<string, string> defaults)
        {
            _defaults.Clear();
            if (defaults != null)
            {
                foreach (var kv in defaults) _defaults[kv.Key] = kv.Value;
            }
            Reload();
        }

        /// <summary>
        /// Reload configuration from repository and re-apply defaults + env overrides.
        /// </summary>
        public void Reload()
        {
            // Start with defaults
            var merged = new Dictionary<string, string>(_defaults, StringComparer.OrdinalIgnoreCase);

            // Load persisted config
            var persisted = _repository.Load();
            if (persisted != null && persisted.Settings != null)
            {
                foreach (var kv in persisted.Settings)
                {
                    merged[kv.Key] = kv.Value;
                }
                _config = persisted;
            }
            else
            {
                _config = new RuntimeConfiguration { Settings = new Dictionary<string, string>(merged) };
            }

            // Apply environment overrides
            foreach (var key in new List<string>(merged.Keys))
            {
                try
                {
                    var env = Environment.GetEnvironmentVariable(key);
                    if (!string.IsNullOrEmpty(env)) merged[key] = env;
                }
                catch
                {
                    // ignore env access issues
                }
            }

            _config.Settings = merged;
        }

        public string? GetString(string key)
        {
            if (_config.Settings.TryGetValue(key, out var v)) return v;
            return null;
        }

        public int? GetInt(string key)
        {
            var s = GetString(key);
            if (int.TryParse(s, out var v)) return v;
            return null;
        }

        public float? GetFloat(string key)
        {
            var s = GetString(key);
            if (float.TryParse(s, out var v)) return v;
            return null;
        }

        public bool? GetBool(string key)
        {
            var s = GetString(key);
            if (bool.TryParse(s, out var v)) return v;
            return null;
        }

        public RuntimeConfiguration GetAll() => _config;

        public void SaveOverrides(Dictionary<string, string> overrides)
        {
            var rc = new RuntimeConfiguration { Settings = new Dictionary<string, string>(overrides) };
            _repository.Save(rc);
            Reload();
        }
    }
}
