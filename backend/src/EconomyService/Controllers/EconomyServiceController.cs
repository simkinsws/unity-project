using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.EconomyService.Controllers;

/// <summary>Placeholder controller confirming the service is reachable.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class EconomyServiceController : ControllerBase
{
    /// <summary>Returns a simple status payload. Real endpoints arrive in later sprints.</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "EconomyService", status = "ok" });
}
