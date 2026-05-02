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

            var testConnectionString = 
                $"mongodb://cis_user:cis_user_pass@localhost:27017/{_databaseName}?authSource=cis_db";
    
            const string clientString = 
                "mongodb://cis_user:cis_user_pass@localhost:27017/?authSource=cis_db";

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