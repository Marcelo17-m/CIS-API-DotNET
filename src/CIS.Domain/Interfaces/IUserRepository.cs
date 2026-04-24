using CIS.Domain.Entities;

namespace CIS.Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByStringIdAsync(string id);
        Task<bool> ExistsAsync(string id);
    }
}
