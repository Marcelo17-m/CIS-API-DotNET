using CIS.Infrastructure.Persistence;
using CIS.WebAPI.Controllers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CIS.Tests.Controllers
{
    public class HealthControllerTests
    {
        private CisDbContext BuildInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<CisDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new CisDbContext(options);
        }

        [Fact]
        public async Task Get_WhenDbConnected_ReturnsHealthy()
        {
            using var context = BuildInMemoryContext("health_ok");
            var services = new ServiceCollection()
                .AddSingleton(context)
                .BuildServiceProvider();
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DatabaseProvider"] = "MySQL"
                })
                .Build();
            var controller = new HealthController(services, configuration);

            var result = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }
    }
}
