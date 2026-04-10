using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CIS.Infrastructure.Repositories
{
    public class VoteRepository : Repository<Vote>, IVoteRepository
    {
        public VoteRepository(CisDbContext context) : base(context) { }

        public async Task<Vote?> GetByIdeaAndUserAsync(string userId,int ideaId) =>
            await _context.Votes
            .FirstOrDefaultAsync(v => v.UserId == userId && v.IdeaId == ideaId);

        public async Task<int> GetScoreByIdeaAsync(int ideaId) =>
            await _context.Votes
                .Where(v => v.IdeaId == ideaId)
                .SumAsync(v => (int?)v.Value) ?? 0;
    }
}
