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

        public MongoIdeaRepository(MongoDbContext context)
        {
            _ideas = context.GetCollection<Idea>("ideas");
        }

        #region IRepository<Idea>

        public async Task<Idea?> GetByIdAsync(int id)
        {
            return await _ideas.Find(i => i.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Idea>> GetAllAsync()
        {
            return await _ideas.Find(_ => true).ToListAsync();
        }

        public async Task AddAsync(Idea idea)
        {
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
            return await _ideas
                .Find(i => i.Active)
                .SortByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        #endregion
    }    
}