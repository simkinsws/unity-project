namespace ProjectEclipse.ClientFramework.Localization
{
    public interface ILocalizationService
    {
        string CurrentLocale { get; }
        void SetLocale(string locale);
        string Translate(string key);
    }
}
