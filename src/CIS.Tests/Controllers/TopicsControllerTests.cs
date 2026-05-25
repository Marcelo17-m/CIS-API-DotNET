using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace CIS.Tests.Controllers
{
    /// <summary>
    /// Unit tests for TopicsController.
    /// Validates behavior for topic retrieval, creation, update, and deletion endpoints.
    /// </summary>
    public class TopicsControllerTests
    {
        private readonly Mock<ITopicService> _mockService = new();
        private readonly TopicsController _controller;

        public TopicsControllerTests()
        {
            _controller = new TopicsController(_mockService.Object);
        }

        /// <summary>
        /// Helper to set an authenticated user in the controller's HttpContext.
        /// </summary>
        /// <param name="userId">The user login (NameIdentifier).</param>
        private void SetUser(string userId)
        {
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, userId)
                    }, "mock"))
                }
            };
        }

        #region GET BY ID TESTS

        /// <summary>
        /// Verifies that GetTopicExample returns 200 OK with the topic when it exists.
        /// </summary>
        [Fact]
        public async Task GetTopicExample_WhenFound_ReturnsOk()
        {
            _mockService.Setup(s => s.GetTopicExampleAsync(1))
                .ReturnsAsync(new TopicDto { Id = 1, Title = "Test Topic" });

            var result = await _controller.GetTopicExample(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var topic = Assert.IsType<TopicDto>(ok.Value);
            Assert.Equal(1, topic.Id);
        }

        /// <summary>
        /// Verifies that GetTopicExample returns 404 Not Found when the topic does not exist.
        /// </summary>
        [Fact]
        public async Task GetTopicExample_WhenNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetTopicExampleAsync(99))
                .ReturnsAsync((TopicDto?)null);

            var result = await _controller.GetTopicExample(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        #endregion

        #region POST TESTS

        /// <summary>
        /// Verifies that CreateTopic returns 201 Created with the new topic when the request is valid and the user is authenticated.
        /// </summary>
        [Fact]
        public async Task CreateTopic_WithValidRequest_ReturnsCreated()
        {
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

            SetUser("test-user-id");

            var result = await _controller.CreateTopic(request);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var topic = Assert.IsType<TopicResponse>(created.Value);
            Assert.Equal("Test Topic", topic.Title);
        }

        /// <summary>
        /// Verifies that CreateTopic returns 401 Unauthorized when the user is not authenticated.
        /// </summary>
        [Fact]
        public async Task CreateTopic_WithoutUser_ReturnsUnauthorized()
        {
            var request = new TopicRequest { Title = "Test Topic" };

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var result = await _controller.CreateTopic(request);

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }

        #endregion

        #region PAGINATED LIST TESTS

        /// <summary>
        /// Verifies that GetTopics returns 200 OK with paginated content when parameters are valid.
        /// </summary>
        [Fact]
        public async Task GetTopics_WithValidParams_ReturnsOkWithContent()
        {
            var pagedResponse = new TopicPagedResponse
            {
                Content = new List<TopicResponse> { new() { Id = 1, Title = "Test Topic" } },
                Page = 1,
                Size = 10,
                TotalElements = 1,
                TotalPages = 1,
                Last = true
            };

            _mockService.Setup(s => s.GetTopicsAsync(It.IsAny<TopicPagedRequest>()))
                .ReturnsAsync(pagedResponse);

            var result = await _controller.GetTopics(new TopicPagedRequest());

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<TopicPagedResponse>(ok.Value);
            Assert.Single(response.Content);
            Assert.Equal(1, response.TotalElements);
        }

        /// <summary>
        /// Verifies that GetTopics returns 200 OK with an empty content when there are no topics.
        /// </summary>
        [Fact]
        public async Task GetTopics_WhenNoTopics_ReturnsOkWithEmptyContent()
        {
            var pagedResponse = new TopicPagedResponse
            {
                Content = new List<TopicResponse>(),
                Page = 0,
                Size = 10,
                TotalElements = 0,
                TotalPages = 0,
                Last = true
            };

            _mockService.Setup(s => s.GetTopicsAsync(It.IsAny<TopicPagedRequest>()))
                .ReturnsAsync(pagedResponse);

            var result = await _controller.GetTopics(new TopicPagedRequest());

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<TopicPagedResponse>(ok.Value);
            Assert.Empty(response.Content);
        }

        /// <summary>
        /// Verifies that GetTopics returns 400 Bad Request when pagination parameters are invalid.
        /// </summary>
        [Fact]
        public async Task GetTopics_InvalidParams_ReturnsBadRequest()
        {
            _mockService.Setup(s => s.GetTopicsAsync(It.IsAny<TopicPagedRequest>()))
                .ThrowsAsync(new ArgumentException("ECIS-TOPIC-003: Invalid pagination parameters."));

            var result = await _controller.GetTopics(new TopicPagedRequest { Page = -1, Size = 0 });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        #endregion

        #region TOP TOPICS TESTS

        /// <summary>
        /// Verifies that GetTopTopics returns 200 OK with a ranked list of topics.
        /// </summary>
        [Fact]
        public async Task GetTopTopics_ReturnsOkWithRankedList()
        {
            var rankedTopics = new List<TopicRankingDto>
            {
                new() { Id = 1, Title = "Popular Topic", IdeaCount = 10 },
                new() { Id = 2, Title = "Another Topic", IdeaCount = 5 }
            };

            _mockService.Setup(s => s.GetTopTopicsAsync(10))
                .ReturnsAsync(rankedTopics);

            var result = await _controller.GetTopTopics(10);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTopics = Assert.IsType<List<TopicRankingDto>>(okResult.Value);
            Assert.Equal(2, returnedTopics.Count);
            Assert.Equal("Popular Topic", returnedTopics[0].Title);
        }

        #endregion

        #region UPDATE TOPIC TESTS

        /// <summary>
        /// Verifies that UpdateTopic returns 200 OK with the updated topic when the user is the author.
        /// </summary>
        [Fact]
        public async Task UpdateTopic_WhenValid_ReturnsOk()
        {
            var request = new TopicRequest { Title = "Updated Title", Description = "Updated Desc" };
            var response = new TopicResponse { Id = 1, Title = "Updated Title" };

            _mockService.Setup(s => s.UpdateTopicAsync(1, request, "test-user"))
                .ReturnsAsync(response);

            SetUser("test-user");

            var result = await _controller.UpdateTopic(1, request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var topic = Assert.IsType<TopicResponse>(okResult.Value);
            Assert.Equal("Updated Title", topic.Title);
        }

        /// <summary>
        /// Verifies that UpdateTopic returns 404 Not Found when the topic does not exist.
        /// </summary>
        [Fact]
        public async Task UpdateTopic_WhenNotFound_ReturnsNotFound()
        {
            var request = new TopicRequest { Title = "Updated Title" };

            _mockService.Setup(s => s.UpdateTopicAsync(1, request, "test-user"))
                .ReturnsAsync((TopicResponse?)null);

            SetUser("test-user");

            var result = await _controller.UpdateTopic(1, request);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        /// <summary>
        /// Verifies that UpdateTopic returns 403 Forbidden when the user is not the author.
        /// </summary>
        [Fact]
        public async Task UpdateTopic_WhenUnauthorized_ReturnsForbidden()
        {
            var request = new TopicRequest { Title = "Hacked" };

            _mockService.Setup(s => s.UpdateTopicAsync(1, request, "test-user"))
                .ThrowsAsync(new UnauthorizedAccessException("Not the author"));

            SetUser("test-user");

            var result = await _controller.UpdateTopic(1, request);

            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(403, statusCodeResult.StatusCode);
        }

        #endregion

        #region DELETE TOPIC TESTS

        /// <summary>
        /// Verifies that DeleteTopic returns 200 OK with a confirmation message when the topic is deleted successfully.
        /// </summary>
        [Fact]
        public async Task DeleteTopic_WhenExists_ReturnsOkWithMessage()
        {
            _mockService.Setup(s => s.DeleteTopicAsync(1, "test-user"))
                .ReturnsAsync(true);

            SetUser("test-user");

            var result = await _controller.DeleteTopic(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value!;
            var message = value.GetType().GetProperty("message")?.GetValue(value)?.ToString();
            Assert.Equal("Topic deleted successfully", message);
        }

        /// <summary>
        /// Verifies that DeleteTopic returns 404 Not Found when the topic does not exist or is already deleted.
        /// </summary>
        [Fact]
        public async Task DeleteTopic_WhenNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.DeleteTopicAsync(99, "test-user"))
                .ReturnsAsync(false);

            SetUser("test-user");

            var result = await _controller.DeleteTopic(99);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        /// <summary>
        /// Verifies that DeleteTopic returns 403 Forbidden when the user is not the author.
        /// </summary>
        [Fact]
        public async Task DeleteTopic_WhenUnauthorized_ReturnsForbidden()
        {
            _mockService.Setup(s => s.DeleteTopicAsync(1, "test-user"))
                .ThrowsAsync(new UnauthorizedAccessException("Not the author"));

            SetUser("test-user");

            var result = await _controller.DeleteTopic(1);

            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, statusCodeResult.StatusCode);
        }

        #endregion
    }
}