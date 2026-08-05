using System.IO;
using ProjectEclipse.ClientFramework.Configuration;
using Xunit;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class ConfigurationTests
    {
        [Fact]
        public void JsonProviderLoadsValues()
        {
            var temp = Path.GetTempFileName();
            File.WriteAllText(temp, "{\"setting\": \"value\", \"number\": 123}");

            var provider = new JsonConfigurationProvider(temp);
            Assert.True(provider.TryGetValue<string>("setting", out var s));
            Assert.Equal("value", s);

            Assert.True(provider.TryGetValue<int>("number", out var n));
            Assert.Equal(123, n);

            File.Delete(temp);
        }
    }
}
