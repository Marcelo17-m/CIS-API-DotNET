using CIS.Infrastructure.Persistence;
using CIS.Infrastructure.MongoDb.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;

        public HealthController(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var dbProvider = _configuration["DatabaseProvider"] ?? "MySQL";

                if (dbProvider.Equals("MongoDB", StringComparison.OrdinalIgnoreCase))
                {
                    var mongoContext = _serviceProvider.GetRequiredService<MongoDbContext>();
                    var canConnect = await mongoContext.CanConnectAsync();

                    return canConnect
                        ? Ok(new { status = "Healthy", database = "MongoDB Connected" })
                        : StatusCode(503, new { status = "Degraded", database = "MongoDB Unreachable" });
                }

                var dbContext = _serviceProvider.GetRequiredService<CisDbContext>();
                await dbContext.Database.CanConnectAsync();
                return Ok(new { status = "Healthy", database = "Connected" });
            }
            catch
            {
                return StatusCode(503, new { status = "Degraded", database = "Unreachable" });
            }
        }
    }
}
