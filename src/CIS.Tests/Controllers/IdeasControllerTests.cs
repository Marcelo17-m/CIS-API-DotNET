using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CIS.Tests.Controllers
{
    public class IdeasControllerTests
    {
        private readonly Mock<IIdeaService> _mockService = new();

        [Fact]
        public async Task GetIdeaExample_WhenFound_ReturnsOk()
        {
            _mockService.Setup(s => s.GetIdeaExampleAsync(1))
                .ReturnsAsync(new IdeaDto { Id = 1, Title = "Test Idea" });

            var controller = new IdeasController(_mockService.Object);

            var result = await controller.GetIdeaExample(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var idea = Assert.IsType<IdeaDto>(ok.Value);
            Assert.Equal(1, idea.Id);
        }

        [Fact]
        public async Task GetIdeaExample_WhenNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetIdeaExampleAsync(99))
                .ReturnsAsync((IdeaDto?)null);

            var controller = new IdeasController(_mockService.Object);

            var result = await controller.GetIdeaExample(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
