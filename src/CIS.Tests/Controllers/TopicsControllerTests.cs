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
    /// Validates behavior for topic retrieval and creation endpoints.
    /// </summary>
    public class TopicsControllerTests
    {
        private readonly Mock<ITopicService> _mockService = new();
        private readonly TopicsController _controller;

        /// <summary>
        /// Initializes a new instance of the TopicsControllerTests class.
        /// Sets up the service mock and the controller under test.
        /// </summary>
        public TopicsControllerTests()
        {
            _controller = new TopicsController(_mockService.Object);
        }

        /// <summary>
        /// Configures a mock authenticated user in the controller's context.
        /// </summary>
        /// <param name="userId">The identifier of the mock user.</param>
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
        /// Validates that GetTopicExample returns 200 OK when topic exists.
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
        /// Validates that GetTopicExample returns 404 Not Found when topic does not exist.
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
        /// Validates that CreateTopic returns 201 Created when request is valid and user is authenticated.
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
        /// Validates that CreateTopic returns 401 Unauthorized when user is missing from JWT context.
        /// </summary>
        [Fact]
        public async Task CreateTopic_WithoutUser_ReturnsUnauthorized()
        {
            var request = new TopicRequest
            {
                Title = "Test Topic"
            };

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
        /// Validates that GetTopics returns 200 OK with paginated content.
        /// </summary>
        [Fact]
        public async Task GetTopics_WithValidParams_ReturnsOkWithContent()
        {
            var pagedResponse = new TopicPagedResponse
            {
                Content = new List<TopicResponse> {new () { Id = 1, Title = "Test Topic" }},
                Page = 1,
                Size = 10,
                TotalElements = 1,
                TotalPages = 1,
                Last = true
            };

            _mockService
                .Setup(s => s.GetTopicsAsync(It.IsAny<TopicPagedRequest>()))
                .ReturnsAsync(pagedResponse);

            var result = await _controller.GetTopics(new TopicPagedRequest());

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<TopicPagedResponse>(ok.Value);
            Assert.Single(response.Content);
            Assert.Equal(1, response.TotalElements);
        }

        /// <summary>
        /// Validates that Get returns empty content when no topics match the criteria.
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

            _mockService
                .Setup(s => s.GetTopicsAsync(It.IsAny<TopicPagedRequest>()))
                .ReturnsAsync(pagedResponse);

            var result = await _controller.GetTopics(new TopicPagedRequest());

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<TopicPagedResponse>(ok.Value);
            Assert.Empty(response.Content);
        }

        /// <summary>
        /// Validates that GetTopics returns 400 Bad Request when pagination parameters are invalid.
        /// </summary>
        [Fact]
        public async Task GetTopics_InvalidParams_ReturnsBadRequest()
        {
            _mockService
                .Setup(s => s.GetTopicsAsync(It.IsAny<TopicPagedRequest>()))
                .ThrowsAsync(new ArgumentException("ECIS-TOPIC-003: Invalid pagination parameters."));

            var result = await _controller.GetTopics(new TopicPagedRequest { Page = -1, Size = 0 });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        #endregion

        #region TOP TOPICS TESTS

        /// <summary>
        /// Validates that GetTopTopics returns 200 OK with a ranked list.
        /// </summary>
        [Fact]
        public async Task GetTopTopics_ReturnsOkWithRankedList()
        {
            var rankedTopics = new List<TopicRankingDto>
            {
                new TopicRankingDto { Id = 1, Title = "Popular Topic", IdeaCount = 10 },
                new TopicRankingDto { Id = 2, Title = "Another Topic", IdeaCount = 5 }
            };

            _mockService
                .Setup(s => s.GetTopTopicsAsync(10))
                .ReturnsAsync(rankedTopics);

            var result = await _controller.GetTopTopics(10);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedTopics = Assert.IsType<List<TopicRankingDto>>(okResult.Value);
            Assert.Equal(2, returnedTopics.Count);
            Assert.Equal("Popular Topic", returnedTopics[0].Title);
        }

        #endregion
    }
}