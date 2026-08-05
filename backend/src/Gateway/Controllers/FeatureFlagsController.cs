using Microsoft.AspNetCore.Mvc;

namespace ProjectEclipse.Gateway.Controllers
{
    [ApiController]
    [Route("api/featureflags")]
    public class FeatureFlagsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetFlags()
        {
            return Ok(new { flags = new string[0] });
        }
    }
}
