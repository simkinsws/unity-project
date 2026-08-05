using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace ProjectEclipse.Gateway.Controllers
{
    [ApiController]
    [Route("api/infra")]
    public class InfrastructureController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public InfrastructureController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("version")]
        public IActionResult GetVersion()
        {
            var serviceName = _configuration["ServiceName"] ?? "Gateway";
            var version = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "0.0.0";
            return Ok(new { service = serviceName, version });
        }

        [HttpGet("configuration")]
        public IActionResult GetConfiguration()
        {
            // Return a sanitized subset of configuration for diagnostics. Avoid secrets.
            var env = _configuration["ASPNETCORE_ENVIRONMENT"] ?? "Production";
            var logging = new { level = _configuration["Serilog:MinimumLevel:Default"] };
            var values = new { environment = env, logging };
            return Ok(values);
        }

        [HttpGet("health")]
        public IActionResult Health() => Ok(new { status = "Healthy" });
    }
}
