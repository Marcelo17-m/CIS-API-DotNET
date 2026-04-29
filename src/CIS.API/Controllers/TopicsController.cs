using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CIS.WebAPI.Controllers
{
    /// <summary>
    /// Controller responsible for managing Topics operations.
    /// Provides endpoints for retrieving and creating topics.
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TopicsController : ControllerBase
    {
        private readonly ITopicService _topicService;

        /// <summary>
        /// Initializes a new instance of the TopicsController.
        /// </summary>
        /// <param name="topicService">Service used to handle topic business logic.</param>
        public TopicsController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        #region Queries

        /// <summary>
        /// Retrieves a topic by its unique identifier.
        /// </summary>
        /// <param name="id">Topic identifier.</param>
        /// <returns>
        /// Returns 200 OK with the topic if found, otherwise 404 Not Found.
        /// </returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TopicDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<TopicDto>> GetTopicExample(int id)
        {
            var result = await _topicService.GetTopicExampleAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a paginated and sorted list of active topics.
        /// </summary>
        /// <param name="request">Query parameters: page (0-based), size, sort field.</param>
        /// <returns>
        /// 200 OK with paginated topics and metadata.
        /// 400 Bad Request if pagination parameters are invalid (ECIS-TOPIC-003).
        /// </returns>
        [HttpGet]
        [ProducesResponseType(typeof(TopicPagedResponse), 200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<TopicPagedResponse>> GetTopics([FromQuery] TopicPagedRequest request)
        {
            try
            {
                var result = await _topicService.GetTopicsAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves the top topics ranked by the number of associated ideas.
        /// Access is restricted to authenticated users.
        /// </summary>
        /// <param name="limit">Maximum number of topics to return (default 10).</param>
        /// <returns>A ranked list of topics with their idea counts.</returns>
        [HttpGet("top")]
        [Authorize]
        [ProducesResponseType(typeof(IEnumerable<TopicRankingDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<IEnumerable<TopicRankingDto>>> GetTopTopics([FromQuery] int limit = 10)
        {
            var result = await _topicService.GetTopTopicsAsync(limit);
            return Ok(result);
        }

        #endregion

        #region Commands

        /// <summary>
        /// Creates a new topic for the authenticated user.
        /// The author is extracted from the JWT "sub" claim.
        /// </summary>
        /// <param name="request">Topic creation payload containing title and description.</param>
        /// <returns>
        /// Returns 201 Created with the created topic, or 400/401 in case of validation or authentication errors.
        /// </returns>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(TopicResponse), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<TopicResponse>> CreateTopic([FromBody] TopicRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new { errors });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid or missing token" });
            }

            try
            {
                var result = await _topicService.CreateTopicAsync(request, userId);
                return CreatedAtAction(nameof(GetTopicExample), new { id = result.Id }, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Updates an existing topic. Only the author can update.
        /// </summary>
        /// <param name="id">Topic ID.</param>
        /// <param name="request">Updated title (required) and description (optional).</param>
        /// <returns>Updated topic or error.</returns>
        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(TopicResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<TopicResponse>> UpdateTopic(int id, [FromBody] TopicRequest request)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return BadRequest(new { errors });
            }

            var login = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(login))
                return Unauthorized(new { message = "Invalid token" });

            try
            {
                var result = await _topicService.UpdateTopicAsync(id, request, login);
                if (result == null)
                    return NotFound(new { error = "ECIS-TOPIC-004: Topic not found or already deleted" });
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Soft deletes a topic. Only the author can delete.
        /// </summary>
        /// <param name="id">Topic ID.</param>
        /// <returns>200 OK with confirmation message, or error.</returns>
        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteTopic(int id)
        {
            var login = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(login))
                return Unauthorized(new { message = "Invalid token" });

            try
            {
                var deleted = await _topicService.DeleteTopicAsync(id, login);
                if (!deleted)
                    return NotFound(new { error = "ECIS-TOPIC-004: Topic not found or already deleted" });
                return Ok(new { message = "Topic deleted successfully" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        #endregion
    }
}