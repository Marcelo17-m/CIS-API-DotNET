using CIS.Domain.Entities;

namespace CIS.Domain.Interfaces
{
    public interface IVoteRepository : IRepository<Vote>
    {
        Task<Vote?> GetByIdeaAndUserAsync(string userId, int ideaId);
        Task<int> GetScoreByIdeaAsync(int ideaId);
        Task<(int Upvotes, int Downvotes)> GetCountsByIdeaAsync(int ideaId);
    }
}
