using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace ProjectEclipse.Gateway.Tests
{
    public class InfrastructureControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public InfrastructureControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetVersion_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var res = await client.GetAsync("/api/infra/version");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var json = await res.Content.ReadAsStringAsync();
            Assert.Contains("service", json);
        }

        [Fact]
        public async Task GetHealth_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var res = await client.GetAsync("/api/infra/health");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        }
    }
}
