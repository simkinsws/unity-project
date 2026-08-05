using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace ProjectEclipse.ClientFramework.Configuration
{
    public interface IConfigurationProvider
    {
        T? GetValue<T>(string key);
        bool TryGetValue<T>(string key, out T? value);
    }

    public sealed class JsonConfigurationProvider : IConfigurationProvider
    {
        private readonly Dictionary<string, JsonElement> _values = new();

        public JsonConfigurationProvider(string jsonFilePath)
        {
            if (!File.Exists(jsonFilePath)) return;
            var text = File.ReadAllText(jsonFilePath);
            using var doc = JsonDocument.Parse(text);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return;

            foreach (var prop in doc.RootElement.EnumerateObject())
            {
                _values[prop.Name] = prop.Value;
            }
        }

        public T? GetValue<T>(string key)
        {
            if (TryGetValue<T>(key, out var value)) return value;
            return default;
        }

        public bool TryGetValue<T>(string key, out T? value)
        {
            value = default;
            if (!_values.TryGetValue(key, out var element)) return false;

            try
            {
                value = JsonSerializer.Deserialize<T>(element.GetRawText());
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
