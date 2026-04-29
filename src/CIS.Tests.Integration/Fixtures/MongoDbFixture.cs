using CIS.Infrastructure.MongoDb.Persistence;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace CIS.Tests.Integration.Fixtures
{
    /// <summary>
    /// Shared MongoDB test fixture.
    /// Creates an isolated test database and drops it after all tests complete.
    /// </summary>
    public class MongoDbFixture : IDisposable
    {
        public MongoDbContext Context { get; }
        public IMongoDatabase Database { get; }
        private readonly IMongoClient _client;
        private readonly string _databaseName = "cis_db_integration_tests";

        public MongoDbFixture()
        {
            MongoDbContext.ConfigureMappings();

            // authSource=admin es obligatorio cuando usas el usuario root de MongoDB
            var testConnectionString = 
                $"mongodb://admin:cispassword123@localhost:27017/{_databaseName}?authSource=admin";
    
            const string clientString = 
                "mongodb://admin:cispassword123@localhost:27017/?authSource=admin";

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:CisMongoDb"] = testConnectionString
                })
                .Build();

            Context = new MongoDbContext(config);
            _client = new MongoClient(clientString);
            Database = _client.GetDatabase(_databaseName);
        }

        public void Dispose()
        {
            _client.DropDatabase(_databaseName);
        }
    }
}