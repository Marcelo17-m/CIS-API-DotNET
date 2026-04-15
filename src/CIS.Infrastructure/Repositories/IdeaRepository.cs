using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;

namespace CIS.Infrastructure.Repositories
{
    public class IdeaRepository : Repository<Idea>, IIdeaRepository
    {
        public IdeaRepository(CisDbContext context) : base(context) { }

        public Task addAsync(Idea idea)
        {
            _context.Ideas.AddAsync(idea);
            return _context.SaveChangesAsync();
        }
    }
}
