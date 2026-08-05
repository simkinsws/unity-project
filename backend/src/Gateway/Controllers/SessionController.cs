using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.Gateway.Controllers
{
    [ApiController]
    [Route("api/session")]
    public class SessionController : ControllerBase
    {
        [HttpPost("start")]
        public IActionResult StartSession([FromBody] object body)
        {
            return Ok(new { status = "ok" });
        }

        [HttpPost("end")]
        public IActionResult EndSession([FromBody] object body)
        {
            return Ok(new { status = "ok" });
        }
    }
}
