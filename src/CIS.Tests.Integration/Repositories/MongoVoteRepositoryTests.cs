using CIS.Domain.Entities;
using CIS.Infrastructure.MongoDb.Repositories;
using CIS.Tests.Integration.Fixtures;
using Xunit;

namespace CIS.Tests.Integration.Repositories
{
    /// <summary>
    /// Integration tests for MongoVoteRepository.
    /// Validates CRUD operations, score calculation and vote counts against a real MongoDB instance.
    /// </summary>
    [Collection("MongoDB")]
    public class MongoVoteRepositoryTests : IClassFixture<MongoDbFixture>
    {
        private readonly MongoVoteRepository _repo;

        public MongoVoteRepositoryTests(MongoDbFixture fixture)
        {
            _repo = new MongoVoteRepository(fixture.Context);
        }

        #region CRUD Tests

        [Fact]
        public async Task AddAsync_ShouldPersistVote()
        {
            var vote = new Vote { Id = 1, UserId = "user-1", IdeaId = 1, Value = 1 };

            await _repo.AddAsync(vote);
            var result = await _repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("user-1", result.UserId);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveVote()
        {
            var vote = new Vote { Id = 3, UserId = "user-3", IdeaId = 3, Value = 1 };
            await _repo.AddAsync(vote);

            await _repo.DeleteAsync(vote);
            var result = await _repo.GetByIdAsync(3);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_ShouldChangeVoteValue()
        {
            var vote = new Vote { Id = 2, UserId = "user-2", IdeaId = 2, Value = 1 };
            await _repo.AddAsync(vote);

            vote.Value = -1;
            await _repo.UpdateAsync(vote);

            var result = await _repo.GetByIdAsync(2);
            Assert.Equal(-1, result!.Value);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllVotes()
        {
            await _repo.AddAsync(new Vote { Id = 10, UserId = "user-10", IdeaId = 10, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 11, UserId = "user-11", IdeaId = 10, Value = -1 });

            var all = await _repo.GetAllAsync();

            Assert.True(all.Count() >= 2);
        }

        #endregion

        #region Domain Logic Tests

        [Fact]
        public async Task GetByIdeaAndUserAsync_ShouldReturnCorrectVote()
        {
            var vote = new Vote { Id = 20, UserId = "user-20", IdeaId = 20, Value = 1 };
            await _repo.AddAsync(vote);

            var result = await _repo.GetByIdeaAndUserAsync("user-20", 20);

            Assert.NotNull(result);
            Assert.Equal(1, result!.Value);
        }

        [Fact]
        public async Task GetScoreByIdeaAsync_ShouldReturnCorrectSum()
        {
            await _repo.AddAsync(new Vote { Id = 30, UserId = "u-30", IdeaId = 30, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 31, UserId = "u-31", IdeaId = 30, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 32, UserId = "u-32", IdeaId = 30, Value = -1 });

            var score = await _repo.GetScoreByIdeaAsync(30);

            Assert.Equal(1, score); // 1 + 1 - 1 = 1
        }

        [Fact]
        public async Task GetCountsByIdeaAsync_ShouldReturnCorrectUpAndDownvotes()
        {
            await _repo.AddAsync(new Vote { Id = 40, UserId = "u-40", IdeaId = 40, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 41, UserId = "u-41", IdeaId = 40, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 42, UserId = "u-42", IdeaId = 40, Value = -1 });

            var (upvotes, downvotes) = await _repo.GetCountsByIdeaAsync(40);

            Assert.Equal(2, upvotes);
            Assert.Equal(1, downvotes);
        }

        #endregion

        #region Document Integrity Tests

        [Fact]
        public async Task AddAsync_ShouldPersistAllFields()
        {
            var vote = new Vote
            {
                Id = 50,
                UserId = "user-integrity",
                IdeaId = 50,
                Value = 1,
                VotedAt = new DateTime(2026, 4, 28, 10, 0, 0, DateTimeKind.Utc)
            };

            await _repo.AddAsync(vote);
            var result = await _repo.GetByIdAsync(50);

            Assert.NotNull(result);
            Assert.Equal(50, result!.IdeaId);
            Assert.Equal("user-integrity", result.UserId);
            Assert.Equal(1, result.Value);
            Assert.Equal(new DateTime(2026, 4, 28, 10, 0, 0, DateTimeKind.Utc), result.VotedAt);
        }

        #endregion

        #region Vote Behavior & Consistency Tests

        /// <summary>
        /// Validates that updating a vote (e.g., from upvote to downvote)
        /// correctly updates the overall score of the idea.
        /// Ensures vote modifications are reflected in aggregations.
        /// </summary>
        [Fact]
        public async Task UpdateAsync_UserChangesVote_ShouldReflectInScore()
        {
            var vote = new Vote { Id = 110, UserId = "user-1", IdeaId = 500, Value = 1 };
            await _repo.AddAsync(vote);

            vote.Value = -1;
            await _repo.UpdateAsync(vote);

            var score = await _repo.GetScoreByIdeaAsync(500);

            Assert.Equal(-1, score);
        }

        /// <summary>
        /// Validates that the system prevents or handles duplicate votes
        /// from the same user on the same idea.
        /// Ensures vote uniqueness constraints are respected.
        /// </summary>
        [Fact]
        public async Task AddAsync_SameUserSameIdea_ShouldNotDuplicateVote()
        {
            var vote1 = new Vote { Id = 120, UserId = "user-dup", IdeaId = 600, Value = 1 };
            var vote2 = new Vote { Id = 121, UserId = "user-dup", IdeaId = 600, Value = -1 };

            await _repo.AddAsync(vote1);
            await _repo.AddAsync(vote2);

            var allVotes = await _repo.GetAllAsync();
            var userVotes = allVotes.Where(v => v.UserId == "user-dup" && v.IdeaId == 600);

            Assert.Single(userVotes); // Adjust depending on business rule
        }

        /// <summary>
        /// Validates that the score calculation remains consistent
        /// after multiple vote operations, including updates.
        /// Ensures aggregation logic is reliable under state changes.
        /// </summary>
        [Fact]
        public async Task Score_ShouldRemainConsistent_AfterMultipleOperations()
        {
            await _repo.AddAsync(new Vote { Id = 130, UserId = "u1", IdeaId = 700, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 131, UserId = "u2", IdeaId = 700, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 132, UserId = "u3", IdeaId = 700, Value = -1 });

            var score1 = await _repo.GetScoreByIdeaAsync(700);
            Assert.Equal(1, score1);

            var vote = await _repo.GetByIdAsync(132);
            vote!.Value = 1;
            await _repo.UpdateAsync(vote);

            var score2 = await _repo.GetScoreByIdeaAsync(700);
            Assert.Equal(3, score2);
        }

        /// <summary>
        /// Validates that upvote and downvote counts are consistent
        /// with the calculated score (score = upvotes - downvotes).
        /// Ensures internal aggregation methods are aligned.
        /// </summary>
        [Fact]
        public async Task Counts_ShouldMatchScore()
        {
            await _repo.AddAsync(new Vote { Id = 140, UserId = "u1", IdeaId = 800, Value = 1 });
            await _repo.AddAsync(new Vote { Id = 141, UserId = "u2", IdeaId = 800, Value = -1 });

            var (upvotes, downvotes) = await _repo.GetCountsByIdeaAsync(800);
            var score = await _repo.GetScoreByIdeaAsync(800);

            Assert.Equal(upvotes - downvotes, score);
        }

        #endregion
    }
}
