using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Entities;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    /// <summary>
    /// Implements voting business logic including cast, update, and retract operations.
    /// </summary>
    public class VoteService : IVoteService
    {
        #region Constructor
        private readonly IVoteRepository _voteRepo;
        private readonly IIdeaRepository _ideaRepo;
        private readonly IUserRepository _userRepo;

        public VoteService(IVoteRepository voteRepo, IIdeaRepository ideaRepo, IUserRepository userRepo)
        {
            _voteRepo = voteRepo;
            _ideaRepo = ideaRepo;
            _userRepo = userRepo;
        }

        #endregion

        #region Cast Vote Logic

        /// <summary>
        /// Casts a vote for the given user on the specified idea.
        /// Creates the vote if it doesn't exist, retracts it if the same value is sent,
        /// or updates it if a different value is provided.
        /// </summary>
        /// <param name="ideaId">The ID of the target idea.</param>
        /// <param name="userId">The authenticated user's ID from the JWT.</param>
        /// <param name="value">The vote value: +1 (positive) or -1 (negative).</param>
        /// <returns>A <see cref="VoteResultDto"/> with the action taken and updated score.</returns>
        /// <exception cref="ArgumentException">Thrown when value is not +1 or -1.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when the idea does not exist.</exception>
        public async Task<VoteResultDto?> CastVoteAsync(int ideaId, string login, int value)
        {
            if (value != 1 && value != -1)
                throw new ArgumentException("Vote value must be either 1 (upvote) or -1 (downvote).");

            var idea = await _ideaRepo.GetByIdAsync(ideaId)
                ?? throw new KeyNotFoundException("Idea {ideaId} not found.");

            var user = await _userRepo.GetByLoginAsync(login);
            if (user is null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var existingVote = await _voteRepo.GetByIdeaAndUserAsync(user.Id, ideaId);
            string action;

            if (existingVote is null)
            {
                await _voteRepo.AddAsync(new Vote
                {
                    UserId = user.Id,
                    IdeaId = ideaId,
                    Value = value,
                    VotedAt = DateTime.UtcNow
                });
                action = "created";
            }
            else if (existingVote.Value == value)
            {
                await _voteRepo.DeleteAsync(existingVote);
                action = "retracted";
            }
            else
            {
                existingVote.Value = value;
                existingVote.VotedAt = DateTime.UtcNow;
                await _voteRepo.UpdateAsync(existingVote);
                action = "updated";
            }

            var score = await _voteRepo.GetScoreByIdeaAsync(ideaId);

            return new VoteResultDto
            {
                Action = action,
                IdeaId = ideaId,
                AggregateScore = score
            };
        }

        #endregion

        #region Get Vote Summary Logic

        /// <summary>
        /// Retrieves a summary of all votes cast for a specific idea, 
        /// including the total count of upvotes and downvotes.
        /// </summary>
        /// <param name="ideaId">The ID of the target idea.</param>
        /// <returns>A <see cref="VoteSummaryDto"/> containing the quantitative breakdown of votes.</returns>
        public async Task<VoteSummaryDto> GetVoteSummaryAsync(int ideaId)
        {
            var (upvotes, downvotes) = await _voteRepo.GetCountsByIdeaAsync(ideaId);

            return new VoteSummaryDto
            {
                Upvotes = upvotes,
                Downvotes = downvotes
            };
        }

        #endregion

        #region Update Vote Logic

        /// <summary>
        /// Updates an existing vote for the given user on the specified idea.
        /// If no prior vote exists, delegates to <see cref="CastVoteAsync"/>.
        /// Throws if the submitted value matches the current vote.
        /// </summary>
        /// <param name="ideaId">The ID of the target idea.</param>
        /// <param name="userId">The authenticated user's ID from the JWT.</param>
        /// <param name="value">The new vote value: +1 or -1.</param>
        /// <returns>A <see cref="VoteResultDto"/> with the action taken and updated score.</returns>
        /// <exception cref="ArgumentException">Thrown when value is not +1 or -1.</exception>
        /// <exception cref="InvalidOperationException">Thrown when vote already has that value.</exception>
        public async Task<VoteResultDto?> UpdateVoteAsync(int ideaId, string login, int newValue)
        {
            if (newValue != 1 && newValue != -1)
                throw new ArgumentException("Vote value must be either 1 (upvote) or -1 (downvote).");

            var user = await _userRepo.GetByLoginAsync(login)
                ?? throw new KeyNotFoundException($"User '{login}' not found.");

            var existingVote = await _voteRepo.GetByIdeaAndUserAsync(user.Id, ideaId);
            if (existingVote is null)
                return await CastVoteAsync(ideaId, login, newValue);

            if (existingVote.Value == newValue)
                throw new InvalidOperationException("Vote already has the same value. Use the DELETE to retract.");

            existingVote.Value = newValue;
            existingVote.VotedAt = DateTime.UtcNow;
            await _voteRepo.UpdateAsync(existingVote);

            var score = await _voteRepo.GetScoreByIdeaAsync(ideaId);

            return new VoteResultDto
            {
                Action = "updated",
                IdeaId = ideaId,
                AggregateScore = score
            };
        }
        #endregion
    }
}
