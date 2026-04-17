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

            var result = await _ideaService.CreateIdeaAsync(request, authorId);

            return CreatedAtAction(nameof(GetIdeaById), new { id = result.Id }, result);
        }

        #endregion
    }
}
