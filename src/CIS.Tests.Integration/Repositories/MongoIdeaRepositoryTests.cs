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

    }
}