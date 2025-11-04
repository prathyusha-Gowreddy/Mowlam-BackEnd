using Microsoft.AspNetCore.Mvc;

namespace MowlamBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "healthy",
                message = "Server is running",
                timestamp = DateTime.UtcNow
            });
        }
    }
}

