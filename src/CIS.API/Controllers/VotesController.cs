using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class VotesController : ControllerBase
    {
        private readonly IVoteService _voteService;

        public VotesController(IVoteService voteService)
        {
            _voteService = voteService;
        }

        [HttpGet("ideas/{ideaId}")]
        [Authorize]
        public async Task<ActionResult<VoteDto>> GetVoteExample(int ideaId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var result = await _voteService.GetVoteExampleAsync(ideaId, userId);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
