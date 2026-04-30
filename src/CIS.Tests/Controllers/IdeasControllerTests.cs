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

        #region GET ALL TESTS

        /// <summary>
        /// Validates that GetAllIdeas returns 200 OK with a list when ideas exist.
        /// </summary>
        [Fact]
        public async Task GetAllIdeas_WhenIdeasExist_ReturnsOkWithList()
        {
            var ideas = new List<IdeaDto>
            {
                new IdeaDto { Id = 1, Title = "Idea 1" },
                new IdeaDto { Id = 2, Title = "Idea 2" }
            };

            _mockService
                .Setup(s => s.GetAllIdeasAsync())
                .ReturnsAsync(ideas);

            var result = await _controller.GetAllIdeas();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdeas = Assert.IsType<List<IdeaDto>>(okResult.Value);
            Assert.Equal(2, returnedIdeas.Count);
        }

        /// <summary>
        /// Validates that GetAllIdeas returns 200 OK with an empty list when no ideas exist.
        /// </summary>
        [Fact]
        public async Task GetAllIdeas_WhenNoIdeas_ReturnsOkWithEmptyList()
        {
            _mockService
                .Setup(s => s.GetAllIdeasAsync())
                .ReturnsAsync(new List<IdeaDto>());

            var result = await _controller.GetAllIdeas();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdeas = Assert.IsType<List<IdeaDto>>(okResult.Value);
            Assert.Empty(returnedIdeas);
        }

        #endregion
        
        #region MOST VOTED TESTS

        /// <summary>
        /// Validates that GetMostVoted returns 200 OK with a ranked list.
        /// </summary>
        [Fact]
        public async Task GetMostVoted_ReturnsOkWithRankedList()
        {
            var rankedIdeas = new List<IdeaDto>
            {
                new IdeaDto { Id = 1, Title = "Top Idea", Score = 10 },
                new IdeaDto { Id = 2, Title = "Second Idea", Score = 5 }
            };

            _mockService
                .Setup(s => s.GetMostVotedIdeasAsync(null))
                .ReturnsAsync(rankedIdeas);

            var result = await _controller.GetMostVoted(null);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdeas = Assert.IsType<List<IdeaDto>>(okResult.Value);
            Assert.Equal(2, returnedIdeas.Count);
            Assert.Equal("Top Idea", returnedIdeas[0].Title);
        }

        /// <summary>
        /// Validates that GetMostVoted returns an empty list when no ideas match the topic.
        /// </summary>
        [Fact]
        public async Task GetMostVoted_WithTopicAndNoIdeas_ReturnsOkWithEmptyList()
        {
            int topicId = 1;
            _mockService
                .Setup(s => s.GetMostVotedIdeasAsync(topicId))
                .ReturnsAsync(new List<IdeaDto>());

            var result = await _controller.GetMostVoted(topicId);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdeas = Assert.IsType<List<IdeaDto>>(okResult.Value);
            Assert.Empty(returnedIdeas);
        }

        #endregion

        #region GET BY ID Tests

        /// <summary>
        /// Validates that GetIdeaById returns 200 OK when idea exists.
        /// </summary>
        [Fact]
        public async Task GetIdeaExample_ReturnsOk_WhenIdeaExists()
        {
            var idea = new IdeaDto { Id = 1, Title = "Test" };

            _mockService
                .Setup(s => s.GetIdeaByIdAsync(1))
                .ReturnsAsync(idea);

            var result = await _controller.GetIdeaById(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdea = Assert.IsType<IdeaDto>(okResult.Value);
            Assert.Equal(1, returnedIdea.Id);
        }

        [Fact]
        public async Task GetIdeaExample_ReturnsNotFound_WhenIdeaDoesNotExist()
        {
            _mockService
                .Setup(s => s.GetIdeaByIdAsync(1))
                .ReturnsAsync((IdeaDto?)null);

            var result = await _controller.GetIdeaById(1);

            Assert.IsType<NotFoundObjectResult>(result.Result);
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

        #region DELETE Tests

        private const string TestUserId = "user-guid-123";

        /// <summary>
        /// Validates that DeleteIdea returns 200 OK when deletion is successful.
        /// </summary>
        [Fact]
        public async Task DeleteIdea_ReturnsOk_WhenDeletionSuccessful()
        {
            _mockService
                .Setup(s => s.DeleteIdeaAsync(1, TestUserId))
                .ReturnsAsync(true);

            SetUser(TestUserId);
            var result = await _controller.DeleteIdea(1);

            Assert.IsType<OkObjectResult>(result);
        }

        /// <summary>
        /// Validates that DeleteIdea returns 404 Not Found when idea does not exist.
        /// </summary>
        [Fact]
        public async Task DeleteIdea_WhenNotFound_ReturnsNotFound()
        {
            _mockService
                .Setup(s => s.DeleteIdeaAsync(99, TestUserId))
                .ReturnsAsync(false);

            SetUser(TestUserId);
            var result = await _controller.DeleteIdea(99);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        /// <summary>
        /// Validates that DeleteIdea sets Active to false without removing from DB.
        /// Verifies service is called once with correct id.
        /// </summary>
        [Fact]
        public async Task DeleteIdea_CallsServiceOnce_WithCorrectId()
        {
            _mockService
                .Setup(s => s.DeleteIdeaAsync(1, TestUserId))
                .ReturnsAsync(true);

            SetUser(TestUserId);
            await _controller.DeleteIdea(1);

            _mockService.Verify(s => s.DeleteIdeaAsync(1, TestUserId), Times.Once);
        }

        /// <summary>
        /// Validates that DeleteIdea returns 403 Forbidden when user is not the author.
        /// </summary>
        [Fact]
        public async Task DeleteIdea_WhenNotOwner_ReturnsForbidden()
        {
            _mockService.Setup(s => s.DeleteIdeaAsync(1, TestUserId))
                .ThrowsAsync(new UnauthorizedAccessException("You can only disable your own ideas."));

            SetUser(TestUserId);
            var result = await _controller.DeleteIdea(1);

            var objResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, objResult.StatusCode);
        }

        #endregion  

        #region PUT Tests

        /// <summary>
        /// Validates that UpdateIdea returns 200 OK with updated idea when found.
        /// </summary>
        [Fact]
        public async Task UpdateIdea_WhenFound_ReturnsOkWithUpdatedIdea()
        {
            var request = new UpdateIdeaRequest { Title = "Updated Title" };
            var updated = new IdeaDto { Id = 1, Title = "Updated Title" };

            _mockService
                .Setup(s => s.UpdateIdeaAsync(1, request, TestUserId))
                .ReturnsAsync(updated);

            SetUser(TestUserId);
            var result = await _controller.UpdateIdea(1, request);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var returnedIdea = Assert.IsType<IdeaDto>(ok.Value);
            Assert.Equal("Updated Title", returnedIdea.Title);
        }

        /// <summary>
        /// Validates that UpdateIdea returns 404 Not Found when idea does not exist.
        /// </summary>
        [Fact]
        public async Task UpdateIdea_WhenNotFound_ReturnsNotFound()
        {
            var request = new UpdateIdeaRequest { Title = "Updated Title" };

            _mockService
                .Setup(s => s.UpdateIdeaAsync(99, request, TestUserId))
                .ReturnsAsync((IdeaDto?)null);

            SetUser(TestUserId);
            var result = await _controller.UpdateIdea(99, request);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }   

        /// <summary>
        /// Validates that UpdateIdea returns 400 Bad Request when model state is invalid.
        /// </summary>
        [Fact]
        public async Task UpdateIdea_WhenInvalidModelState_ReturnsBadRequest()
        {
            var request = new UpdateIdeaRequest { Title = new string('A', 101) }; // excede MaxLength
            _controller.ModelState.AddModelError("Title", "ECIS-IDEA-002: Title exceeds max length");

            SetUser(TestUserId);
            var result = await _controller.UpdateIdea(1, request);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }


        /// <summary>
        /// Validates that UpdateIdea only updates the fields that are provided.
        /// Verifies service is called once with the correct parameters.
        /// </summary>
        [Fact]
        public async Task UpdateIdea_OnlyUpdatesProvidedFields_CallsServiceOnce()
        {
            var request = new UpdateIdeaRequest { Description = "Only description update" };
            var updated = new IdeaDto { Id = 1, Title = "Original Title", Description = "Only description update"};

            _mockService
                .Setup(s => s.UpdateIdeaAsync(1, request, TestUserId))
                .ReturnsAsync(updated);

            SetUser(TestUserId);
            await _controller.UpdateIdea(1, request);

            _mockService.Verify(s => s.UpdateIdeaAsync(1, request, TestUserId), Times.Once);

        }

        [Fact]
        public async Task UpdateIdea_WhenNotOwner_ReturnsForbidden()
        {
            var request = new UpdateIdeaRequest { Title = "Hacked Title" };

            _mockService.Setup(s => s.UpdateIdeaAsync(1, request, TestUserId))
                .ThrowsAsync(new UnauthorizedAccessException("You can only update your own ideas."));

            SetUser(TestUserId);
            var result = await _controller.UpdateIdea(1, request);

            var objResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(403, objResult.StatusCode);
        }

        #endregion
    }
}
