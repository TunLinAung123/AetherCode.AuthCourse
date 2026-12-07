using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers
{
    [Route("api/status")]
    [ApiController]
    public sealed class StatusController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Application = "AuthCourse.Api",
                Status = "Running"
            });
        }
    }
}
