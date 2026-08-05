using System.Collections.Generic;

namespace ProjectEclipse.ClientFramework.Localization
{
    /// <summary>
    /// Simple in-memory localization provider with English defaults. Localization keys map to strings.
    /// Future work: load from Addressables/Text assets and support right-to-left locales.
    /// </summary>
    public sealed class InMemoryLocalizationService : ILocalizationService
    {
        private readonly Dictionary<string, string> _strings = new();
        public string CurrentLocale { get; private set; } = "en-US";

        public InMemoryLocalizationService()
        {
            // Default English strings (framework only)
            _strings["menu.play"] = "Play";
            _strings["menu.settings"] = "Settings";
            _strings["menu.quit"] = "Quit";
            _strings["loading.title"] = "Loading";
        }

        public void SetLocale(string locale)
        {
            CurrentLocale = locale;
        }

        public string Translate(string key)
        {
            if (_strings.TryGetValue(key, out var s)) return s;
            return key; // fallback to key if missing
        }
    }
}
