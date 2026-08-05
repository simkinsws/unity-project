using System;

namespace ProjectEclipse.ClientFramework.Preferences
{
    public class PreferencesService
    {
        private readonly IPreferencesRepository _repository;

        public PreferencesService(IPreferencesRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public PlayerPreferences GetPreferences()
        {
            var p = _repository.Load();
            if (p != null) return p;
            var defaults = PlayerPreferences.Defaults();
            _repository.Save(defaults);
            return defaults;
        }

        public void SavePreferences(PlayerPreferences prefs)
        {
            _repository.Save(prefs);
        }

        public void ResetToDefaults()
        {
            var d = PlayerPreferences.Defaults();
            _repository.Save(d);
        }
    }
}
