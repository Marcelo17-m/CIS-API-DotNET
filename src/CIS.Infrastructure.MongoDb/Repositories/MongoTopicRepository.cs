using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.MongoDb.Persistence;
using MongoDB.Driver;

namespace CIS.Infrastructure.MongoDb.Repositories
{
    /// <summary>
    /// MongoDB implementation of ITopicRepository.
    /// </summary>
    public class MongoTopicRepository : ITopicRepository
    {
        private readonly IMongoCollection<Topic> _topics;

        public MongoTopicRepository(MongoDbContext context)
        {
            _topics = context.GetCollection<Topic>("topics");
        }

        #region IRepository<Topic>

        public async Task<Topic?> GetByIdAsync(int id)
        {
            return await _topics.Find(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Topic>> GetAllAsync()
        {
            return await _topics.Find(_ => true).ToListAsync();
        }

        public async Task AddAsync(Topic topic)
        {
            await _topics.InsertOneAsync(topic);
        }

        public async Task UpdateAsync(Topic topic)
        {
            await _topics.ReplaceOneAsync(t => t.Id == topic.Id, topic);
        }

        public async Task DeleteAsync(Topic topic)
        {
            await _topics.DeleteOneAsync(t => t.Id == topic.Id);
        }

        #endregion

        #region ITopicRepository specific

        /// <summary>
        /// Returns a paged and sorted slice of active topics with total count.
        /// </summary>
        public async Task<(IEnumerable<Topic> Items, int TotalCount)> GetPagedAsync(
            int page, int size, string sort)
        {
            var filter = Builders<Topic>.Filter.Eq(t => t.Active, true);

            var sortDef = sort switch
            {
                "title"     => Builders<Topic>.Sort.Ascending(t => t.Title),
                "createdAt" => Builders<Topic>.Sort.Descending(t => t.CreatedAt),
                _           => Builders<Topic>.Sort.Descending(t => t.CreatedAt)
            };

            var total = (int)await _topics.CountDocumentsAsync(filter);

            var items = await _topics
                .Find(filter)
                .Sort(sortDef)
                .Skip(page * size)
                .Limit(size)
                .ToListAsync();

            return (items, total);
        }

        /// <summary>
        /// Returns top active topics ordered by number of associated ideas.
        /// </summary>
        public async Task<IEnumerable<Topic>> GetTopActiveByIdeaCountAsync(int count)
        {
            return await _topics
                .Find(t => t.Active)
                .SortByDescending(t => t.Ideas.Count)
                .Limit(count)
                .ToListAsync();
        }

        #endregion

    }
}