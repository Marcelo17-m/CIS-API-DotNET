using CIS.Application.DTOs;
using CIS.Application.Interfaces;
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
    }
}
