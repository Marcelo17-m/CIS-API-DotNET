using CIS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly CisDbContext _context;

        public HealthController(CisDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                await _context.Database.CanConnectAsync();
                return Ok(new { status = "Healthy", database = "Connected" });
            }
            catch
            {
                return StatusCode(503, new { status = "Degraded", database = "Unreachable" });
            }
        }
    }
}
