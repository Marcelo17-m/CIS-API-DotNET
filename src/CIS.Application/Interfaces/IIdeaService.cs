using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    public interface IIdeaService
    {
        Task<IdeaDto?> GetIdeaExampleAsync(int id);
        
        Task<IdeaDto> CreateIdeaAsync(IdeaRequest request, string authorId);
    }
}
