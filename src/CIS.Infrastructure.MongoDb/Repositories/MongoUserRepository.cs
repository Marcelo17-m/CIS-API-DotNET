using CIS.Domain.Entities;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.MongoDb.Persistence;
using MongoDB.Driver;

namespace CIS.Infrastructure.MongoDb.Repositories
{
    /// <summary>
    /// MongoDB implementation of IUserRepository.
    /// </summary>
    public class MongoUserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public MongoUserRepository(MongoDbContext context)
        {
            _users = context.GetCollection<User>(MongoDbContext.UsersCollection);
        }

        #region IRepository<User>

        public Task<User?> GetByIdAsync(int id)
        {
            return Task.FromResult<User?>(null);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _users.Find(_ => true).ToListAsync();
        }

        public async Task AddAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task UpdateAsync(User user)
        {
            await _users.ReplaceOneAsync(u => u.Id == user.Id, user);
        }

        public async Task DeleteAsync(User user)
        {
            await _users.DeleteOneAsync(u => u.Id == user.Id);
        }

        #endregion

        #region IUserRepository specific

        public async Task<User?> GetByStringIdAsync(string id)
        {
            return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _users.Find(u => u.Id == id).AnyAsync();
        }

        public async Task<User?> GetByLoginAsync(string login)
        {
            return await _users.Find(u => u.Login == login).FirstOrDefaultAsync();
        }

        #endregion
    }
}
