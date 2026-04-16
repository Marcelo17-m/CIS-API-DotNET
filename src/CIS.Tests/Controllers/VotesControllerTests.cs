using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.WebAPI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using Xunit;

namespace CIS.Tests.Controllers
{
    public class VotesControllerTests
    {
        private readonly Mock<IVoteService> _mockService = new();
        private const string TestUserId = "user-guid-123";

        private VotesController BuildControllerWithUser()
        {
            var controller = new VotesController(_mockService.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.NameIdentifier, TestUserId)
                    ], "test"))
                }
            };
            return controller;
        }

        [Fact]
        public async Task CastVote_WhenNew_ReturnsOkCreated()
        {
            var expected = new VoteResultDto { Action = "created", IdeaId = 1, AggregateScore = 1};
            _mockService.Setup(s => s.CastVoteAsync(1, TestUserId, 1))
                .ReturnsAsync(expected);

            var result = await BuildControllerWithUser().CastVote(1, new CastVoteDto { Value = 1 });

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, ok.Value);
        }

        [Fact]
        public async Task CastVote_SameVoteAgain_ReturnsOkRetracted()
        {
            var expected = new VoteResultDto { Action = "retracted", IdeaId = 1, AggregateScore = 0};
            _mockService.Setup(s => s.CastVoteAsync(1, TestUserId, 1))
                .ReturnsAsync(expected);

            var result = await BuildControllerWithUser().CastVote(1, new CastVoteDto { Value = 1 });

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, ok.Value);
        }

        [Fact]
        public async Task CastVote_DifferentVote_ReturnsOkCreated()
        {
            var expected = new VoteResultDto { Action = "updated", IdeaId = 1, AggregateScore = -1};
            _mockService.Setup(s => s.CastVoteAsync(1, TestUserId, -1))
                .ReturnsAsync(expected);

            var result = await BuildControllerWithUser().CastVote(1, new CastVoteDto { Value = -1 });

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, ok.Value);
        }

        [Fact]
        public async Task CastVote_InvalidValue_ReturnsBadRequest()
        {
            _mockService.Setup(s => s.CastVoteAsync(1, TestUserId, 5))
                .ThrowsAsync(new ArgumentException("Vote value must be either 1 or -1."));

            var result = await BuildControllerWithUser().CastVote(1, new CastVoteDto { Value = 5 });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetVoteSummary_ReturnsOkWithSummary()
        {
            var expected = new VoteSummaryDto { Upvotes = 5, Downvotes = 2 };
            _mockService.Setup(s => s.GetVoteSummaryAsync(1))
                .ReturnsAsync(expected);

            var result = await BuildControllerWithUser().GetVoteSummary(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, ok.Value);
        }

        [Fact]
        public async Task UpdateVote_ExistingVote_ReturnsOkUpdated()
        {
            var expected = new VoteResultDto { Action = "updated", IdeaId = 1, AggregateScore = -1 };
            _mockService.Setup(s => s.UpdateVoteAsync(1, TestUserId, -1))
                .ReturnsAsync(expected);

            var result = await BuildControllerWithUser().UpdateVote(1, new CastVoteDto { Value = -1 });

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(expected, ok.Value);
        }

        [Fact]
        public async Task UpdateVote_NoExistingVote_CreatesNew()
        {
            var expected = new VoteResultDto { Action = "created", IdeaId = 1, AggregateScore = 1 };
            _mockService.Setup(s => s.UpdateVoteAsync(1, TestUserId, 1))
                .ReturnsAsync(expected);

            var result = await BuildControllerWithUser().UpdateVote(1, new CastVoteDto { Value = 1 });

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal("created", ((VoteResultDto)ok.Value!).Action);
        }

        [Fact]
        public async Task UpdateVote_SameValue_ReturnsUnprocessableEntity()
        {
            _mockService.Setup(s => s.UpdateVoteAsync(1, TestUserId, 1))
                .ThrowsAsync(new InvalidOperationException("Vote already has that value."));

            var result = await BuildControllerWithUser().UpdateVote(1, new CastVoteDto { Value = 1 });

            Assert.IsType<UnprocessableEntityObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdateVote_InvalidValue_ReturnsBadRequest()
        {
            _mockService.Setup(s => s.UpdateVoteAsync(1, TestUserId, 5))
                .ThrowsAsync(new ArgumentException("Vote value must be either 1 or -1."));

            var result = await BuildControllerWithUser().UpdateVote(1, new CastVoteDto { Value = 5 });

            Assert.IsType<BadRequestObjectResult>(result.Result);
        }
    }
}
