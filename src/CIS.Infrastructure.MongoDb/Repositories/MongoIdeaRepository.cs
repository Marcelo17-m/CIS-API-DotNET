using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.MongoDb.Persistence;
using MongoDB.Driver;

namespace CIS.Infrastructure.MongoDb.Repositories
{
     /// <summary>
    /// MongoDB implementation of IIdeaRepository.
    /// </summary>
    public class MongoIdeaRepository : IIdeaRepository
    {
        private readonly IMongoCollection<Idea> _ideas;
        private readonly IMongoCollection<User> _users;
        private readonly IMongoCollection<Vote> _votes;

        public MongoIdeaRepository(MongoDbContext context)
        {
            _ideas = context.GetCollection<Idea>(MongoDbContext.IdeasCollection);
            _users = context.GetCollection<User>(MongoDbContext.UsersCollection);
            _votes = context.GetCollection<Vote>(MongoDbContext.VotesCollection);
        }

        #region IRepository<Idea>

        public async Task<Idea?> GetByIdAsync(int id)
        {
            var idea = await _ideas.Find(i => i.Id == id).FirstOrDefaultAsync();
            return await HydrateAsync(idea);
        }

        public async Task<IEnumerable<Idea>> GetAllAsync()
        {
            return await _ideas.Find(_ => true).ToListAsync();
        }

        public async Task AddAsync(Idea idea)
        {
            if (idea.Id <= 0)
            {
                idea.Id = await GetNextIdAsync();
            }

            await _ideas.InsertOneAsync(idea);
        }

        public async Task UpdateAsync(Idea idea)
        {
            await _ideas.ReplaceOneAsync(i => i.Id == idea.Id, idea);
        }

        public async Task DeleteAsync(Idea idea)
        {
            await _ideas.DeleteOneAsync(i => i.Id == idea.Id);
        }

        #endregion

        #region IIdeaRepository specific

        /// <summary>
        /// Returns all active ideas ordered by creation date descending.
        /// </summary>
        public async Task<IEnumerable<Idea>> GetAllActiveAsync()
        {
            var ideas = await _ideas
                .Find(i => i.Active)
                .SortByDescending(i => i.CreatedAt)
                .ToListAsync();

            return await HydrateAsync(ideas);
        }

        #endregion

        private async Task<Idea?> HydrateAsync(Idea? idea)
        {
            if (idea is null) return null;

            idea.Author = await _users.Find(u => u.Id == idea.AuthorId).FirstOrDefaultAsync();
            idea.Votes = await _votes.Find(v => v.IdeaId == idea.Id).ToListAsync();

            return idea;
        }

        private async Task<IEnumerable<Idea>> HydrateAsync(IList<Idea> ideas)
        {
            if (ideas.Count == 0) return ideas;

            var authorIds = ideas.Select(i => i.AuthorId).Distinct().ToList();
            var ideaIds = ideas.Select(i => i.Id).Distinct().ToList();

            var users = await _users
                .Find(u => authorIds.Contains(u.Id))
                .ToListAsync();

            var votes = await _votes
                .Find(v => ideaIds.Contains(v.IdeaId))
                .ToListAsync();

            var usersById = users.ToDictionary(u => u.Id);
            var votesByIdeaId = votes.GroupBy(v => v.IdeaId).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var idea in ideas)
            {
                if (usersById.TryGetValue(idea.AuthorId, out var author))
                {
                    idea.Author = author;
                }

                idea.Votes = votesByIdeaId.TryGetValue(idea.Id, out var ideaVotes)
                    ? ideaVotes
                    : new List<Vote>();
            }

            return ideas;
        }

        private async Task<int> GetNextIdAsync()
        {
            var lastIdea = await _ideas
                .Find(_ => true)
                .SortByDescending(i => i.Id)
                .Limit(1)
                .FirstOrDefaultAsync();

            return (lastIdea?.Id ?? 0) + 1;
        }
    }    
}
