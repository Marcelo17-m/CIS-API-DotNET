using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(TopicResponse), 201)]
        [ProducesResponseType(400)]                         
        [ProducesResponseType(401)]                         
        public async Task<ActionResult<TopicResponse>> CreateTopic([FromBody] TopicRequest request)
        {
            // Validar ModelState (ECIS-TOPIC-001, ECIS-TOPIC-002, ECIS-TOPIC-003)
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);
                return BadRequest(new { errors });
            }

            // TEMPORAL: Mientras no este la integración con la API de Java
            // En la Fase 2 completa, esto debe venir del token JWT
            int authorId = 1;

            var result = await _topicService.CreateTopicAsync(request, authorId);
            return CreatedAtAction(nameof(GetTopicExample), new { id = result.Id }, result);
        }
    }
}
