using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Entities;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    public class VoteService : IVoteService
    {
        private readonly IVoteRepository _voteRepo;
        private readonly IIdeaRepository _ideaRepo;

        public VoteService(IVoteRepository voteRepo, IIdeaRepository ideaRepo)
        {
            _voteRepo = voteRepo;
            _ideaRepo = ideaRepo;
        }

        public async Task<VoteResultDto?> CastVoteAsync(int ideaId, string userId, int value)
        {
            if (value != 1 && value != -1)
                throw new ArgumentException("Vote value must be either 1 (upvote) or -1 (downvote).");

            var idea = await _ideaRepo.GetByIdAsync(ideaId)
                ?? throw new KeyNotFoundException("Idea {ideaId} not found.");

            //if (idea.State != "Published")
                //throw new InvalidOperationException("You can only vote on published ideas.");

            var existingVote = await _voteRepo.GetByIdeaAndUserAsync(userId, ideaId);
            string action;

            if (existingVote is null)
            {
                await _voteRepo.AddAsync(new Vote
                {
                    UserId = userId,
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

        public async Task<VoteSummaryDto> GetVoteSummaryAsync(int ideaId)
        {
            var (upvotes, downvotes) = await _voteRepo.GetCountsByIdeaAsync(ideaId);

            return new VoteSummaryDto
            {
                Upvotes = upvotes,
                Downvotes = downvotes
            };
        }

        public async Task<VoteResultDto?> UpdateVoteAsync(int ideaId, string userId, int newValue)
        {
            if (newValue != 1 && newValue != -1)
                throw new ArgumentException("Vote value must be either 1 (upvote) or -1 (downvote).");

            var existingVote = await _voteRepo.GetByIdeaAndUserAsync(userId, ideaId);
            if (existingVote is null)
                return await CastVoteAsync(ideaId, userId, newValue);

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
    }
}
