using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.Gateway.Controllers
{
    [ApiController]
    [Route("api/player")]
    public class PlayerProfileController : ControllerBase
    {
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            // skeleton: simply return placeholder until real persistence or cloud sync is implemented
            return Ok(new { status = "unimplemented", message = "Local profile endpoint - use client-side services" });
        }

        [HttpPost("profile")]
        public IActionResult SaveProfile([FromBody] object body)
        {
            return Ok(new { status = "ok" });
        }
    }
}
