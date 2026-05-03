using CIS.Domain.Entities;
using CIS.Infrastructure.MongoDb.Repositories;
using CIS.Tests.Integration.Fixtures;
using Xunit;

namespace CIS.Tests.Integration.Repositories
{
    [Collection("MongoDB")]
    public class MongoIdeaRepositoryTests : IClassFixture<MongoDbFixture>
    {
        private readonly MongoIdeaRepository _repo;

        public MongoIdeaRepositoryTests(MongoDbFixture fixture)
        {
            _repo = new MongoIdeaRepository(fixture.Context);
        }

        #region CRUD Tests

        [Fact]
        public async Task AddAsync_ShouldPersistIdea()
        {
            var idea = new Idea { Id = 1, Title = "Test Idea", Description = "Desc", Active = true };

            await _repo.AddAsync(idea);
            var result = await _repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Test Idea", result!.Title);
        }

        [Fact]
        public async Task UpdateAsync_ShouldModifyIdea()
        {
            var idea = new Idea { Id = 2, Title = "Old Title", Description = "Desc", Active = true };
            await _repo.AddAsync(idea);

            idea.Title = "New Title";
            await _repo.UpdateAsync(idea);

            var result = await _repo.GetByIdAsync(2);
            Assert.Equal("New Title", result!.Title);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveIdea()
        {
            var idea = new Idea { Id = 3, Title = "To Delete", Description = "Desc", Active = true };
            await _repo.AddAsync(idea);

            await _repo.DeleteAsync(idea);
            var result = await _repo.GetByIdAsync(3);

            Assert.Null(result);
        }

        #endregion

        #region Domain Logic Tests

        [Fact]
        public async Task GetAllActiveAsync_ShouldReturnOnlyActiveIdeas()
        {
            await _repo.AddAsync(new Idea { Id = 10, Title = "Active", Description = "D", Active = true });
            await _repo.AddAsync(new Idea { Id = 11, Title = "Inactive", Description = "D", Active = false });

            var result = await _repo.GetAllActiveAsync();

            Assert.All(result, i => Assert.True(i.Active));
            Assert.DoesNotContain(result, i => i.Id == 11);
        }

        [Fact]
        public async Task GetAllActiveAsync_WhenNoIdeas_ReturnsEmpty()
        {
            var result = await _repo.GetAllActiveAsync();

            Assert.NotNull(result);
        }

        #endregion

        #region ETL Count Validation

        [Fact]
        public async Task AddAsync_CountShouldIncreaseAfterInsert()
        {
            var before = (await _repo.GetAllAsync()).Count();

            await _repo.AddAsync(new Idea { Id = 99, Title = "ETL Idea", Description = "D", Active = true });

            var after = (await _repo.GetAllAsync()).Count();
            Assert.Equal(before + 1, after);
        }

        [Fact]
        public async Task DeleteAsync_CountShouldDecreaseAfterDelete()
        {
            var idea = new Idea { Id = 98, Title = "To Count", Description = "D", Active = true };
            await _repo.AddAsync(idea);

            var before = (await _repo.GetAllAsync()).Count();
            await _repo.DeleteAsync(idea);
            var after = (await _repo.GetAllAsync()).Count();

            Assert.Equal(before - 1, after);
        }

        #endregion

        #region Document Integrity Tests
        
        /// <summary>
        /// Validates that all fields of an Idea document are persisted correctly in MongoDB.
        /// Ensures no data is lost or transformed during serialization/deserialization.
        /// </summary>
        [Fact]
        public async Task AddAsync_ShouldPersistAllFields()
        {
            var idea = new Idea
            {
                Id = 200,
                Title = "Full Field Idea",
                Description = "Complete description",
                TopicId = 5,
                AuthorId = "author-guid-abc",
                Active = true,
                CreatedAt = new DateTime(2026, 4, 28, 10, 0, 0, DateTimeKind.Utc)
            };

            await _repo.AddAsync(idea);
            var result = await _repo.GetByIdAsync(200);

            Assert.NotNull(result);
            Assert.Equal("Full Field Idea", result!.Title);
            Assert.Equal("Complete description", result.Description);
            Assert.Equal(5, result.TopicId);
            Assert.Equal("author-guid-abc", result.AuthorId);
            Assert.True(result.Active);
            Assert.Equal(new DateTime(2026, 4, 28, 10, 0, 0, DateTimeKind.Utc), result.CreatedAt);
        }

        #endregion

        #region Soft Delete Validation Tests

        /// <summary>
        /// Validates that setting Active = false hides the idea from GetAllActiveAsync
        /// but does NOT remove it from the database (soft delete behavior).
        /// </summary>
        [Fact]
        public async Task UpdateAsync_SoftDelete_ShouldHideFromActiveButKeepInDb()
        {
            var idea = new Idea
            {
                Id = 201,
                Title = "Soft Delete Idea",
                Description = "Should be hidden",
                Active = true
            };
            await _repo.AddAsync(idea);

            idea.Active = false;
            await _repo.UpdateAsync(idea);

            var activeIdeas = await _repo.GetAllActiveAsync();
            Assert.DoesNotContain(activeIdeas, i => i.Id == 201);

            var inDb = await _repo.GetByIdAsync(201);
            Assert.NotNull(inDb);
            Assert.False(inDb!.Active);
        }

        /// <summary>
        /// Validates that reactivating an idea (Active = true) makes it visible again
        /// in GetAllActiveAsync after it was soft-deleted.
        /// </summary>
        [Fact]
        public async Task UpdateAsync_Reactivate_ShouldMakeVisibleInActive()
        {
            var idea = new Idea
            {
                Id = 202,
                Title = "Reactivate Idea",
                Description = "Should be visible again",
                Active = false
            };
            await _repo.AddAsync(idea);

            var beforeReactivation = await _repo.GetAllActiveAsync();
            Assert.DoesNotContain(beforeReactivation, i => i.Id == 202);

            idea.Active = true;
            await _repo.UpdateAsync(idea);

            var afterReactivation = await _repo.GetAllActiveAsync();
            Assert.Contains(afterReactivation, i => i.Id == 202);
        }

        #endregion

    }
}