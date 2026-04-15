using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    public interface IVoteService
    {
        Task<VoteResultDto?> CastVoteAsync(int ideaId, string userId, int value);
        Task<VoteSummaryDto> GetVoteSummaryAsync(int ideaId);

        Task<VoteResultDto?> UpdateVoteAsync(int ideaId, string userId, int newValue);
    }
}
