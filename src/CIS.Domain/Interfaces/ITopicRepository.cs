using CIS.Domain.Entities;

namespace CIS.Domain.Interfaces
{
    public interface ITopicRepository : IRepository<Topic>
    {
        Task<(IEnumerable<Topic> Items, int TotalCount)> GetPagedAsync(
            int page, int size, string sort);

        Task<IEnumerable<Topic>> GetTopActiveByIdeaCountAsync(int count);
    }
}
