using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    public class VoteService : IVoteService
    {
        private readonly IVoteRepository _voteRepo;

        public VoteService(IVoteRepository voteRepo)
        {
            _voteRepo = voteRepo;
        }

        public Task<VoteDto?> GetVoteExampleAsync(int ideaId, int userId) => throw new NotImplementedException();
    }
}
