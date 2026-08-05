using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.PlayerService.Controllers;

/// <summary>Placeholder controller confirming the service is reachable.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class PlayerServiceController : ControllerBase
{
    /// <summary>Returns a simple status payload. Real endpoints arrive in later sprints.</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "PlayerService", status = "ok" });
}
