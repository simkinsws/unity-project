using Xunit;
using ProjectEclipse.ClientFramework.Localization;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class LocalizationTests
    {
        [Fact]
        public void InMemoryLocalizationProvidesDefaults()
        {
            var svc = new InMemoryLocalizationService();
            Assert.Equal("Play", svc.Translate("menu.play"));
            Assert.Equal("loading.title", svc.Translate("loading.title.missing"));
        }
    }
}
