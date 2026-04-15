using System.Security.Claims;
using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CIS.Tests.Controllers
{
    public class IdeasControllerTests
    {
        private readonly Mock<IIdeaService> _mockService;
        private readonly IdeasController _controller;

        public IdeasControllerTests()
        {
            _mockService = new Mock<IIdeaService>();
            _controller = new IdeasController(_mockService.Object);
        }

        #region GET TESTS

        [Fact]
        public async Task GetIdeaExample_ReturnsOk_WhenIdeaExists()
        {
            var idea = new IdeaDto { Id = 1, Title = "Test" };

            _mockService
                .Setup(s => s.GetIdeaExampleAsync(1))
                .ReturnsAsync(idea);

            var result = await _controller.GetIdeaExample(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdea = Assert.IsType<IdeaDto>(okResult.Value);
            Assert.Equal(1, returnedIdea.Id);
        }

        [Fact]
        public async Task GetIdeaExample_ReturnsNotFound_WhenIdeaDoesNotExist()
        {
            _mockService
                .Setup(s => s.GetIdeaExampleAsync(1))
                .ReturnsAsync((IdeaDto?)null);

            var result = await _controller.GetIdeaExample(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion

        #region POST TESTS

        [Fact]
        public async Task CreateIdea_ReturnsCreated_WhenValidRequest()
        {
            var request = new IdeaRequest
            {
                Title = "Test Idea",
                Description = "Test Desc",
                TopicId = 1
            };

            var response = new IdeaDto
            {
                Id = 1,
                Title = request.Title
            };

            _mockService
                .Setup(s => s.CreateIdeaAsync(request, "user-1"))
                .ReturnsAsync(response);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "user-1")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            var result = await _controller.CreateIdea(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedIdea = Assert.IsType<IdeaDto>(createdResult.Value);

            Assert.Equal(1, returnedIdea.Id);
        }

        [Fact]
        public async Task CreateIdea_ReturnsBadRequest_WhenModelStateInvalid()
        {
            var request = new IdeaRequest();

            _controller.ModelState.AddModelError("Title", "Required");

            var result = await _controller.CreateIdea(request);

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreateIdea_UsesUserFromClaims()
        {
            var request = new IdeaRequest
            {
                Title = "Idea",
                Description = "Desc",
                TopicId = 1
            };

            var userId = "user-123";

            _mockService
                .Setup(s => s.CreateIdeaAsync(request, userId))
                .ReturnsAsync(new IdeaDto { Id = 1 });

            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            await _controller.CreateIdea(request);

            _mockService.Verify(s => s.CreateIdeaAsync(request, userId), Times.Once);
        }

        #endregion
    }
}
