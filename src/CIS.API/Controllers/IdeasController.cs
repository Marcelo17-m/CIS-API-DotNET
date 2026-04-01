using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CIS.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class IdeasController : ControllerBase
    {
        private readonly IIdeaService _ideaService;

        public IdeasController(IIdeaService ideaService)
        {
            _ideaService = ideaService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IdeaDto>> GetIdeaExample(int id)
        {
            var result = await _ideaService.GetIdeaExampleAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
