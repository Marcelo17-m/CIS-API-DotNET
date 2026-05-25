using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    public interface IIdeaService
    {
        Task<IEnumerable<IdeaDto>> GetAllIdeasAsync();
        /// <summary>
        /// Retrieves ideas ranked by net score (Positive - Negative votes).
        /// </summary>
        /// <param name="topicId">Optional topic ID to filter results.</param>
        Task<IEnumerable<IdeaDto>> GetMostVotedIdeasAsync(int? topicId = null);
        Task<IdeaDto?> GetIdeaByIdAsync(int id);
        Task<IdeaDto> CreateIdeaAsync(IdeaRequest request, string authorId);
        Task<IdeaDto?> UpdateIdeaAsync(int id, UpdateIdeaRequest request, string userId);
        Task<bool> DeleteIdeaAsync(int id, string userId);
    }
}
