using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/ideas/{ideaId}/vote")]
    [Authorize]
    public class VotesController : ControllerBase
    {
        private readonly IVoteService _voteService;

        public VotesController(IVoteService voteService)
        {
            _voteService = voteService;
        }

        [HttpPost]
        public async Task<ActionResult<VoteResultDto>> CastVote(int ideaId, [FromBody] CastVoteDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Unauthorized();
            }

            try
            {
                var result = await _voteService.CastVoteAsync(ideaId, userId, dto.Value);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ex.Message);
            }
            catch (Exception)
            {
                // Log the exception (not implemented here)
                return StatusCode(500, "An error occurred while processing your vote.");
            }
        }
    }
}
