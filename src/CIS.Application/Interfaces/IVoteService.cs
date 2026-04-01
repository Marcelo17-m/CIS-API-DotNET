using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    public interface IVoteService
    {
        Task<VoteDto?> GetVoteExampleAsync(int ideaId, int userId);
    }
}
