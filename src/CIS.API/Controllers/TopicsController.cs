using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TopicsController : ControllerBase
    {
        private readonly ITopicService _topicService;

        public TopicsController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TopicDto>> GetTopicExample(int id)
        {
            var result = await _topicService.GetTopicExampleAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(TopicResponse), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<ActionResult<TopicResponse>> CreateTopic([FromBody] TopicRequest request)
        {
            // Validación de modelo
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new { errors });
            }

            // Obtener usuario desde JWT (claim "sub")
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Invalid or missing token" });
            }

            // Crear topic con usuario autenticado
            var result = await _topicService.CreateTopicAsync(request, userId);

            return CreatedAtAction(nameof(GetTopicExample), new { id = result.Id }, result);
        }
    }
}