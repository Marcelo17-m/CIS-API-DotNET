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

            query = sort switch
            {
                "title" => query.OrderBy(t => t.Title),
                "createdAt" => query.OrderByDescending(t => t.CreatedAt),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            var total = await query.CountAsync();

            var items = await query
                .Skip(page * size)
                .Take(size)
                .ToListAsync();

            return (items, total);
        }

        /// <summary>
        /// Fetches the top active topics ordered by the number of associated ideas.
        /// </summary>
        /// <param name="count">The maximum number of topics to retrieve.</param>
        /// <returns>A list of popular topics including their ideas.</returns>
        public async Task<IEnumerable<Topic>> GetTopActiveByIdeaCountAsync(int count)
        {
            return await _context.Topics
                .Include(t => t.Ideas)
                .Where(t => t.Active)
                .OrderByDescending(t => t.Ideas.Count)
                .Take(count)
                .ToListAsync();
        }
    }
}
