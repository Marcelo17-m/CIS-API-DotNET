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
    public class VotesControllerTests
    {
        private readonly Mock<IVoteService> _mockService = new();

        private static VotesController BuildControllerWithUser(IVoteService service, int userId)
        {
            var controller = new VotesController(service);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.NameIdentifier, userId.ToString())
                    ], "test"))
                }
            };
            return controller;
        }

        [Fact]
        public async Task GetVoteExample_WhenFound_ReturnsOk()
        {
            _mockService.Setup(s => s.GetVoteExampleAsync(1, 42))
                .ReturnsAsync(new VoteDto { IdeaId = 1, UserId = 42 });

            var controller = BuildControllerWithUser(_mockService.Object, 42);

            var result = await controller.GetVoteExample(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var vote = Assert.IsType<VoteDto>(ok.Value);
            Assert.Equal(1, vote.IdeaId);
        }

        [Fact]
        public async Task GetVoteExample_WhenNotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetVoteExampleAsync(99, 42))
                .ReturnsAsync((VoteDto?)null);

            var controller = BuildControllerWithUser(_mockService.Object, 42);

            var result = await controller.GetVoteExample(99);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
