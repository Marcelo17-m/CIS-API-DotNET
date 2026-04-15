using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Entities;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    public class IdeaService : IIdeaService
    {
        private readonly IIdeaRepository _ideaRepo;

        public IdeaService(IIdeaRepository ideaRepo)
        {
            _ideaRepo = ideaRepo;
        }

        #region Get Logic

        /// <summary>
        /// Obtiene una idea por su ID.
        /// </summary>
        /// <param name="id">Identificador de la idea</param>
        /// <returns>IdeaDto si existe, o null si no se encuentra</returns>
        public Task<IdeaDto?> GetIdeaExampleAsync(int id)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Create Logic

        /// <summary>
        /// Crea una nueva idea en el sistema.
        /// </summary>
        /// <param name="request">Datos de la idea a crear</param>
        /// <param name="authorId">ID del usuario creador</param>
        /// <returns>La idea creada como DTO</returns>
        public async Task<IdeaDto> CreateIdeaAsync(IdeaRequest request, string authorId)
        {
            var idea = new Idea
            {
                Title = request.Title,
                Description = request.Description,
                TopicId = request.TopicId,
                AuthorId = authorId,
                CreatedAt = DateTime.UtcNow,
                Votes = new List<Vote>()
            };

            await _ideaRepo.addAsync(idea);

            return new IdeaDto
            {
                Id = idea.Id,
                Title = idea.Title,
                Description = idea.Description,
                TopicId = idea.TopicId,
                AuthorName = authorId,
                VoteCount = idea.Votes.Count,
                CreatedAt = idea.CreatedAt
            };
        }

        #endregion
    }
}
