using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/ideas/{ideaId}/vote")]
    public class VotesController : ControllerBase
    {
        private readonly IVoteService _voteService;

        public VotesController(IVoteService voteService)
        {
            _voteService = voteService;
        }

        [HttpGet]
        public async Task<ActionResult<VoteSummaryDto>> GetVoteSummary(int ideaId)
        {
            var summary = await _voteService.GetVoteSummaryAsync(ideaId);
            return Ok(summary);
        }

        [HttpPost]
        [Authorize]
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

        [HttpPut]
        [Authorize]
        public async Task<ActionResult<VoteResultDto>> UpdateVote(int ideaId, [FromBody] CastVoteDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
            {
                return Unauthorized();
            }

            try
            {
                var result = await _voteService.UpdateVoteAsync(ideaId, userId, dto.Value);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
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
