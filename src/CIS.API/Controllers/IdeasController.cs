using System.Security.Claims;
using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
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

        #region Get Logic

        /// <summary>
        /// Obtiene una idea por su identificador único.
        /// </summary>
        /// <param name="id">ID de la idea</param>
        /// <returns>Objeto IdeaDto si existe, o NotFound si no se encuentra</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<IdeaDto>> GetIdeaExample(int id)
        {
            var result = await _ideaService.GetIdeaExampleAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        #endregion

        #region Create Logic

        /// <summary>
        /// Crea una nueva idea asociada al usuario autenticado.
        /// </summary>
        /// <param name="request">Datos necesarios para crear la idea</param>
        /// <returns>La idea creada con código 201</returns>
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

            return CreatedAtAction(nameof(GetIdeaExample), new { id = result.Id }, result);
        }

        #endregion
    }
}
