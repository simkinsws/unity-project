using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.MailService.Controllers;

/// <summary>Placeholder controller confirming the service is reachable.</summary>
[ApiController]
[Route("api/[controller]")]
public sealed class MailServiceController : ControllerBase
{
    /// <summary>Returns a simple status payload. Real endpoints arrive in later sprints.</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { service = "MailService", status = "ok" });
}
