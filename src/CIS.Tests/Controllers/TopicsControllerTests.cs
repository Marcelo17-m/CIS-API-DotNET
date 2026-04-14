using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace CIS.Tests.Controllers
{
    public class TopicsControllerTests
    {
        private readonly Mock<ITopicService> _mockService = new();

        [Fact]
        public async Task GetTopicExample_WhenFound_ReturnsOk()
        {
            _mockService.Setup(s => s.GetTopicExampleAsync(1))
                .ReturnsAsync(new TopicDto { Id = 1, Title = "Test Topic" });

            var controller = new TopicsController(_mockService.Object);

            var result = await controller.GetTopicExample(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var topic = Assert.IsType<TopicDto>(ok.Value);
            Assert.Equal(1, topic.Id);
        }

        [Fact]
        public async Task GetTopicExample_WhenNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetTopicExampleAsync(99))
                .ReturnsAsync((TopicDto?)null);

            var controller = new TopicsController(_mockService.Object);

            var result = await controller.GetTopicExample(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateTopic_WithValidRequest_ReturnsCreated()
        {
            // Arrange
            var request = new TopicRequest
            {
                Title = "Test Topic",
                Description = "Test Description"
            };

            var response = new TopicResponse
            {
                Id = 1,
                Title = request.Title,
                Description = request.Description,
                AuthorId = "test-user-id"
            };

            _mockService.Setup(s => s.CreateTopicAsync(request, "test-user-id"))
                .ReturnsAsync(response);

            var controller = new TopicsController(_mockService.Object);

            // Simular usuario autenticado (JWT)
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "test-user-id")
            }, "mock"));

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = user
                }
            };

            // Act
            var result = await controller.CreateTopic(request);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var topic = Assert.IsType<TopicResponse>(created.Value);
            Assert.Equal("Test Topic", topic.Title);
        }

        [Fact]
        public async Task CreateTopic_WithoutUser_ReturnsUnauthorized()
        {
            var controller = new TopicsController(_mockService.Object);

            var request = new TopicRequest
            {
                Title = "Test Topic"
            };

            // Sin usuario en el contexto
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext()
            };

            var result = await controller.CreateTopic(request);

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }
    }
}