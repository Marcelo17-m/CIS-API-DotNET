using System.Security.Claims;
using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CIS.WebAPI.Controllers
{
    /// <summary>
    /// Handles idea retrieval and creation operations.
    /// All endpoints require a valid JWT token.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class IdeasController : ControllerBase
    {
        private readonly IIdeaService _ideaService;

        public IdeasController(IIdeaService ideaService)
        {
            _ideaService = ideaService;
        }

        #region Query Logic

        /// <summary>
        /// Returns the complete list of active ideas.
        /// </summary>
        /// <returns>200 OK with list of ideas, or 401 if not authenticated.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<IdeaDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<IdeaDto>>> GetAllIdeas()
        {
            var result = await _ideaService.GetAllIdeasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Returns the list of most voted ideas, optionally filtered by topic.
        /// Results are ranked by Net Score (Upvotes - Downvotes) and then by Creation Date.
        /// </summary>
        /// <param name="topicId">Optional topic identifier for filtering.</param>
        /// <returns>200 OK with ranked list of ideas, or 401 if not authenticated.</returns>
        [HttpGet("most-voted")]
        [Authorize]
        [ProducesResponseType(typeof(IEnumerable<IdeaDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<IdeaDto>>> GetMostVoted([FromQuery] int? topicId)
        {
            var result = await _ideaService.GetMostVotedIdeasAsync(topicId);
            return Ok(result);
        }

        /// <summary>
        /// Returns a single idea by its unique identifier.
        /// </summary>
        /// <param name="id">Idea identifier.</param>
        /// <returns>200 OK with idea, 404 if not found, or 401 if not authenticated.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IdeaDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IdeaDto>> GetIdeaById(int id)
        {
            var result = await _ideaService.GetIdeaByIdAsync(id);
            if (result == null) return NotFound(new {error = "Idea not Found"});
            return Ok(result);
        }

        #endregion

        #region Command Logic

        /// <summary>
        /// Creates a new idea associated with the authenticated user.
        /// </summary>
        /// <param name="request">Idea creation payload.</param>
        /// <returns>201 Created with the new idea, 400 if invalid, 401 if not authenticated.</returns>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(IdeaDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IdeaDto>> CreateIdea([FromBody] IdeaRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return BadRequest(new { errors });
            }

            string authorId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new InvalidOperationException("User ID claim is missing.");

            try
            {
                var result = await _ideaService.CreateIdeaAsync(request, authorId);
                return CreatedAtAction(nameof(GetIdeaById), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Soft-deletes an idea by setting its active field to false.
        /// The record remains in the database but becomes invisible on the platform.
        /// </summary>
        /// <param name="id">Idea identifier.</param>
        /// <returns>
        /// 200 OK with confirmation message if successful.
        /// 404 Not Found if idea does not exist.
        /// 401 Unauthorized if token is missing or invalid.
        /// </returns>
        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> DeleteIdea(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try
            {
                var deleted = await _ideaService.DeleteIdeaAsync(id, userId);
                if (!deleted) return NotFound(new { error = "Idea not found" });
                return Ok(new { message = "Idea deleted successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Partially updates an existing idea.
        /// Only the fields included in the request body are modified.
        /// </summary>
        /// <param name="id">Idea identifier.</param>
        /// <param name="request">Update payload — title, description and/or topicId are optional.</param>
        /// <returns>
        /// 200 OK with the updated idea object if successful.
        /// 404 Not Found if the idea does not exist or is inactive.
        /// 400 Bad Request if validation fails.
        /// 401 Unauthorized if token is missing or invalid.
        /// </returns>
        [HttpPatch("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(IdeaDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<IdeaDto>> UpdateIdea(int id, [FromBody] UpdateIdeaRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return BadRequest(new { errors });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            try {
            var result = await _ideaService.UpdateIdeaAsync(id, request, userId);
            if (result == null) return NotFound(new { error = "Idea not found" });
            return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { error = ex.Message });
            }

            
        }

        #endregion
    }
}
