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

        public async Task<(int Upvotes, int Downvotes)> GetCountsByIdeaAsync(int ideaId)
        {
            var votes = await _context.Votes
                .Where(v => v.IdeaId == ideaId)
                .GroupBy(v => v.Value)
                .Select(g => new { Value = g.Key, Count = g.Count() })
                .ToListAsync();

            int upvotes = votes.FirstOrDefault(v => v.Value == 1)?.Count ?? 0;
            int downvotes = votes.FirstOrDefault(v => v.Value == -1)?.Count ?? 0;

            return (upvotes, downvotes);
        }
    }
}
