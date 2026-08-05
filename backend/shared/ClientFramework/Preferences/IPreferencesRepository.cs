namespace ProjectEclipse.ClientFramework.Preferences
{
    public interface IPreferencesRepository
    {
        PlayerPreferences? Load();
        void Save(PlayerPreferences prefs);
        void Delete();
    }
}
