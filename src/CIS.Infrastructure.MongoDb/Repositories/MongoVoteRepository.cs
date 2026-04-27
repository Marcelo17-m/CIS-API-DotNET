using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.MongoDb.Persistence;
using MongoDB.Driver;

namespace CIS.Infrastructure.MongoDb.Repositories
{
    /// <summary>
    /// MongoDB implementation of IVoteRepository.
    /// Replaces the EF Core VoteRepository without touching any other layer.
    /// </summary>
    public class MongoVoteRepository : IVoteRepository
    {
        private readonly IMongoCollection<Vote> _votes;

        public MongoVoteRepository(MongoDbContext context)
        {
            _votes = context.GetCollection<Vote>("votes");
        }

        #region IRepository<Vote>

        public async Task<Vote?> GetByIdAsync(int id)
        {
            return await _votes.Find(v => v.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Vote>> GetAllAsync()
        {
            return await _votes.Find(_ => true).ToListAsync();
        }

        public async Task AddAsync(Vote vote)
        {
            if (vote.Id <= 0)
            {
                vote.Id = await GetNextIdAsync();
            }

            await _votes.InsertOneAsync(vote);
        }

        public async Task UpdateAsync(Vote vote)
        {
            await _votes.ReplaceOneAsync(v => v.Id == vote.Id, vote);
        }

        public async Task DeleteAsync(Vote vote)
        {
            await _votes.DeleteOneAsync(v => v.Id == vote.Id);
        }

        #endregion

        #region IVoteRepository specific

        public async Task<Vote?> GetByIdeaAndUserAsync(string userId, int ideaId)
        {
            return await _votes
                .Find(v => v.IdeaId == ideaId && v.UserId == userId)
                .FirstOrDefaultAsync();
        }

        public async Task<int> GetScoreByIdeaAsync(int ideaId)
        {
            var votes = await _votes
                .Find(v => v.IdeaId == ideaId)
                .ToListAsync();
            return votes.Sum(v => v.Value);
        }

        public async Task<(int Upvotes, int Downvotes)> GetCountsByIdeaAsync(int ideaId)
        {
            var votes = await _votes
                .Find(v => v.IdeaId == ideaId)
                .ToListAsync();
            int upvotes = votes.Count(v => v.Value > 0);
            int downvotes = votes.Count(v => v.Value < 0);
            return (upvotes, downvotes);
        }

        #endregion

        private async Task<int> GetNextIdAsync()
        {
            var lastVote = await _votes
                .Find(_ => true)
                .SortByDescending(v => v.Id)
                .Limit(1)
                .FirstOrDefaultAsync();

            return (lastVote?.Id ?? 0) + 1;
        }
    }
}
