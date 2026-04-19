using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    public interface IIdeaService
    {
        Task<IEnumerable<IdeaDto>> GetAllIdeasAsync();
        Task<IdeaDto?> GetIdeaByIdAsync(int id);
        Task<IdeaDto> CreateIdeaAsync(IdeaRequest request, string authorId);
        Task<bool> DeleteIdeaAsync(int id, string userId);
    }
}
