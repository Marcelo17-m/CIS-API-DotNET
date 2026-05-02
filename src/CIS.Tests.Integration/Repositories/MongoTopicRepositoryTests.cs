using CIS.Domain.Entities;
using CIS.Infrastructure.MongoDb.Repositories;
using CIS.Tests.Integration.Fixtures;
using Xunit;

namespace CIS.Tests.Integration.Repositories
{
    [Collection("MongoDB")]
    public class MongoTopicRepositoryTests : IClassFixture<MongoDbFixture>
    {
        private readonly MongoTopicRepository _topicRepo;
        private readonly MongoIdeaRepository _ideaRepo;

        public MongoTopicRepositoryTests(MongoDbFixture fixture)
        {
            _topicRepo = new MongoTopicRepository(fixture.Context);
            _ideaRepo = new MongoIdeaRepository(fixture.Context);
        }

        #region Topic 1: Auto-Increment ID Generation & CRUD

        [Fact]
        public async Task AddAsync_GeneratesAutoIncrementId_WhenIdIsZero()
        {
            var topic = new Topic 
            { 
                Title = "Auto-Increment Topic", 
                Description = "Desc", 
                Active = true, 
                CreatedAt = DateTime.UtcNow 
            };

            await _topicRepo.AddAsync(topic);

            Assert.True(topic.Id > 0, "Id should be auto-incremented to a positive value.");
            
            var fetched = await _topicRepo.GetByIdAsync(topic.Id);
            Assert.NotNull(fetched);
            Assert.Equal("Auto-Increment Topic", fetched.Title);
        }

        #endregion

        #region Topic 2: Pagination & Sorting

        [Fact]
        public async Task GetPagedAsync_ReturnsCorrectPageAndTotal()
        {
            for (int i = 1; i <= 5; i++)
            {
                await _topicRepo.AddAsync(new Topic 
                { 
                    Title = $"Paged Topic {i}", 
                    Active = true,
                    CreatedAt = DateTime.UtcNow.AddMinutes(-i)
                });
            }

            var (items, total) = await _topicRepo.GetPagedAsync(0, 3, "createdAt");

            Assert.True(total >= 5);
            Assert.Equal(3, items.Count());
            
            var itemsList = items.ToList();
            Assert.True(itemsList[0].CreatedAt > itemsList[1].CreatedAt);
        }

        #endregion

        #region Topic 3: Aggregation & Ranking (Top by Idea Count)

        [Fact]
        public async Task GetTopActiveByIdeaCountAsync_RanksTopicsCorrectly()
        {
            var topicHigh = new Topic { Title = "High Ideas", Active = true, CreatedAt = DateTime.UtcNow };
            var topicLow = new Topic { Title = "Low Ideas", Active = true, CreatedAt = DateTime.UtcNow };
            
            await _topicRepo.AddAsync(topicHigh);
            await _topicRepo.AddAsync(topicLow);

            await _ideaRepo.AddAsync(new Idea { Title = "Idea 1", TopicId = topicHigh.Id, Active = true });
            await _ideaRepo.AddAsync(new Idea { Title = "Idea 2", TopicId = topicHigh.Id, Active = true });

            await _ideaRepo.AddAsync(new Idea { Title = "Idea 3", TopicId = topicLow.Id, Active = true });

            var topTopics = await _topicRepo.GetTopActiveByIdeaCountAsync(2);

            var topTopicsList = topTopics.ToList();
            Assert.True(topTopicsList.Count >= 2);
            
            var indexHigh = topTopicsList.FindIndex(t => t.Id == topicHigh.Id);
            var indexLow = topTopicsList.FindIndex(t => t.Id == topicLow.Id);
            
            Assert.True(indexHigh < indexLow);
            Assert.Equal(2, topTopicsList[indexHigh].Ideas.Count);
            Assert.Equal(1, topTopicsList[indexLow].Ideas.Count);
        }

        #endregion
    }
}
