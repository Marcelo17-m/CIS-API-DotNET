using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CIS.Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(CisDbContext context) : base(context) { }

        public async Task<User?> GetByStringIdAsync(string id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _context.Users.AnyAsync(u => u.Id == id);
        }
    }
}
