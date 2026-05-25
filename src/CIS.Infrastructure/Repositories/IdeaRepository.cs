using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CIS.Infrastructure.Repositories
{
    public class IdeaRepository : Repository<Idea>, IIdeaRepository
    {
        public IdeaRepository(CisDbContext context) : base(context) { }

        /// <summary>
        /// Returns all ideas where Active = true, including Author info.
        /// </summary>
        public async Task<IEnumerable<Idea>> GetAllActiveAsync()
        {
            return await _context.Ideas
                .Where(i => i.Active)
                .Include(i => i.Author)
                .Include(i => i.Votes)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }


    }
}
