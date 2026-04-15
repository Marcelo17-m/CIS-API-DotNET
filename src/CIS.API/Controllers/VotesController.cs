using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CIS.WebAPI.Controllers
{
    /// <summary>
    /// Handles voting operations on published ideas.
    /// Requires JWT authentication for all operations.
    /// </summary>
    [ApiController]
    [Route("api/v1/ideas/{ideaId}/vote")]
    public class VotesController : ControllerBase
    {
        #region Constructor
        private readonly IVoteService _voteService;

        public VotesController(IVoteService voteService)
        {
            _voteService = voteService;
        }

        #endregion

        #region Get Vote Summary (GET)

        /// <summary>
        /// Retrieves the voting summary for a specific idea.
        /// Provides the total count of upvotes and downvotes.
        /// </summary>
        /// <param name="ideaId">The ID of the idea to get the summary for.</param>
        /// <returns>
        /// 200 OK with a <see cref="VoteSummaryDto"/> containing upvote and downvote counts.
        /// 404 if the idea is not found (handled by service or returns empty counts).
        /// </returns>
        [HttpGet]
        public async Task<ActionResult<VoteSummaryDto>> GetVoteSummary(int ideaId)
        {
            var summary = await _voteService.GetVoteSummaryAsync(ideaId);
            return Ok(summary);
        }

        #endregion

        #region Cast Vote (POST)

        /// <summary>
        /// Casts a vote on a published idea.
        /// Creates the vote if none exists, retracts it if the same value is sent again,
        /// or updates it if a different value is provided.
        /// </summary>
        /// <param name="ideaId">The ID of the idea to vote on.</param>
        /// <param name="dto">The vote payload containing value (+1 or -1).</param>
        /// <returns>
        /// 200 OK with action ("created" | "updated" | "retracted") and updated aggregate score.
        /// 400 if value is not +1 or -1.
        /// 401 if the user is not authenticated.
        /// 404 if the idea does not exist.
        /// 422 if the idea is not in Published state.
        /// </returns>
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

<<<<<<< HEAD
        #endregion

        #region Update Vote (PUT)

        /// <summary>
        /// Updates an existing vote on a published idea.
        /// If no prior vote exists for this user and idea, delegates to vote creation.
        /// Throws if the new value matches the current vote (use POST to retract instead).
        /// </summary>
        /// <param name="ideaId">The ID of the idea whose vote is being updated.</param>
        /// <param name="dto">The vote payload containing the new value (+1 or -1).</param>
        /// <returns>
        /// 200 OK with action ("updated" | "created") and updated aggregate score.
        /// 400 if value is not +1 or -1.
        /// 401 if the user is not authenticated.
        /// 404 if the idea does not exist.
        /// 422 if the vote already has the same value.
        /// </returns>
=======
>>>>>>> 4e60fd18fb6e67d2e40d196e5fa92df8fa8c7878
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
<<<<<<< HEAD
        #endregion
=======
>>>>>>> 4e60fd18fb6e67d2e40d196e5fa92df8fa8c7878
    }
}
