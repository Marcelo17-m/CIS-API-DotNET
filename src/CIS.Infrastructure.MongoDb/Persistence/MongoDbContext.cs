using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace CIS.Infrastructure.MongoDb.Persistence
{
    /// <summary>
    /// MongoDB connection context — equivalent to EF Core's DbContext.
    /// Provides access to all collections in the cis_db database.
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("CisMongoDb");
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase("cis_db");
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }
    }
}