using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CIS.Infrastructure.Repositories
{
    public class TopicRepository : Repository<Topic>, ITopicRepository
    {
        public TopicRepository(CisDbContext context) : base(context) { }

        /// <summary>
        /// Returns a paged and sorted slice of active topics plus the total count.
        /// </summary>
        public async Task<(IEnumerable<Topic> Items, int TotalCount)> GetPagedAsync(
            int page, int size, string sort)
        {
            IQueryable<Topic> query = _context.Topics
                .Where(t => t.Active)
                .Include(t => t.Author);

            // Apply sorting
            query = sort switch
            {
                "title" => query.OrderBy(t => t.Title),
                "createdAt" => query.OrderByDescending(t => t.CreatedAt),
                _ => query.OrderByDescending(t => t.CreatedAt) // Default sort
            };

            var total = await query.CountAsync();

            var items = await query
                .Skip(page * size)
                .Take(size)
                .ToListAsync();

            return (items, total);
        }
    }
}
