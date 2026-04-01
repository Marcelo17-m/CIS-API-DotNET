using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;

namespace CIS.Infrastructure.Repositories
{
    public class VoteRepository : Repository<Vote>, IVoteRepository
    {
        public VoteRepository(CisDbContext context) : base(context) { }
    }
}
