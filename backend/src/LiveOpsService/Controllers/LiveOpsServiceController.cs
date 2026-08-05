using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.LiveOpsService.Controllers;

/// <summary>Placeholder controller confirming the service is reachable.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class LiveOpsServiceController : ControllerBase
{
    /// <summary>Returns a simple status payload. Real endpoints arrive in later sprints.</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "LiveOpsService", status = "ok" });
}
