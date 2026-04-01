using CIS.Domain.Interfaces;
using CIS.Infrastructure.Persistence;

namespace CIS.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly CisDbContext _context;

        public Repository(CisDbContext context)
        {
            _context = context;
        }

        public Task<T?> GetByIdExampleAsync(int id) => throw new NotImplementedException();
    }
}
