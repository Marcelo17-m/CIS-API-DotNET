using CIS.Application.DTOs;
using CIS.Application.Interfaces;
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

        public Task<IdeaDto?> GetIdeaExampleAsync(int id) => throw new NotImplementedException();
    }
}
