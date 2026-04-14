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
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new { errors });
            }

            string authorId = "4089ee92-08c2-4fef-8f43-c8e1d19b4e2c"; //temporary

            var result = await _topicService.CreateTopicAsync(request, authorId);

            return CreatedAtAction(nameof(GetTopicExample), new { id = result.Id }, result);
        }
    }
}