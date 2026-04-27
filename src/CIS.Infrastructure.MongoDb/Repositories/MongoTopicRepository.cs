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
        private readonly IMongoCollection<Idea> _ideas;

        public MongoTopicRepository(MongoDbContext context)
        {
            _topics = context.GetCollection<Topic>(MongoDbContext.TopicsCollection);
            _ideas = context.GetCollection<Idea>(MongoDbContext.IdeasCollection);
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
            if (topic.Id <= 0)
            {
                topic.Id = await GetNextIdAsync();
            }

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
            var topics = await _topics
                .Find(t => t.Active)
                .ToListAsync();

            var topicIds = topics.Select(t => t.Id).ToList();
            var ideas = await _ideas
                .Find(i => topicIds.Contains(i.TopicId) && i.Active)
                .ToListAsync();

            var ideasByTopicId = ideas.GroupBy(i => i.TopicId).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var topic in topics)
            {
                topic.Ideas = ideasByTopicId.TryGetValue(topic.Id, out var topicIdeas)
                    ? topicIdeas
                    : new List<Idea>();
            }

            return topics
                .OrderByDescending(t => t.Ideas.Count)
                .Take(count)
                .ToList();
        }

        #endregion

        private async Task<int> GetNextIdAsync()
        {
            var lastTopic = await _topics
                .Find(_ => true)
                .SortByDescending(t => t.Id)
                .Limit(1)
                .FirstOrDefaultAsync();

            return (lastTopic?.Id ?? 0) + 1;
        }

    }
}
