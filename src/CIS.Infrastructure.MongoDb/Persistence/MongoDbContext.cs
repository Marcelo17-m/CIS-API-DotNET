using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson.Serialization;
using CIS.Domain.Entities;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson;

namespace CIS.Infrastructure.MongoDb.Persistence
{
    /// <summary>
    /// MongoDB connection context — equivalent to EF Core's DbContext.
    /// Provides access to all collections in the cis_db database.
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;
        private static bool _mappingsConfigured = false;

        public static readonly string UsersCollection = "users";
        public static readonly string TopicsCollection = "topics";
        public static readonly string IdeasCollection = "ideas";
        public static readonly string VotesCollection = "votes";

        public MongoDbContext(IConfiguration configuration, string? databaseName = null)
        {
            var connectionString = configuration.GetConnectionString("CisMongoDb");
            var mongoUrl = new MongoUrl(connectionString);
            var client = new MongoClient(mongoUrl);
            _database = client.GetDatabase(databaseName ?? mongoUrl.DatabaseName ?? "cis_db");
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }

        public async Task<bool> CanConnectAsync()
        {
            try
            {
                await _database.RunCommandAsync<BsonDocument>(
                    new BsonDocumentCommand<BsonDocument>(new BsonDocument("ping", 1)));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Ensures all required collections exist in the database.
        /// </summary>
        public async Task EnsureCollectionsCreatedAsync()
        {
            var filter = new BsonDocument("name", new BsonDocument("$in", new BsonArray { UsersCollection, TopicsCollection, IdeasCollection, VotesCollection }));
            var collections = await (await _database.ListCollectionNamesAsync(new ListCollectionNamesOptions { Filter = filter })).ToListAsync();

            var required = new[] { UsersCollection, TopicsCollection, IdeasCollection, VotesCollection };

            foreach (var name in required)
            {
                if (!collections.Contains(name))
                {
                    await _database.CreateCollectionAsync(name);
                }
            }
        }

        /// <summary>
        /// Registers BSON mappings for domain entities to ensure proper serialization.
        /// </summary>
        public static void ConfigureMappings()
        {
            if (_mappingsConfigured) return;

            BsonClassMap.RegisterClassMap<User>(cm =>
            {
                cm.AutoMap();
                cm.MapIdProperty(u => u.Id).SetIdGenerator(StringObjectIdGenerator.Instance);
                cm.SetIgnoreExtraElements(true);
            });

            BsonClassMap.RegisterClassMap<Topic>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });

            BsonClassMap.RegisterClassMap<Idea>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });

            BsonClassMap.RegisterClassMap<Vote>(cm =>
            {
                cm.AutoMap();
                cm.SetIgnoreExtraElements(true);
            });

            _mappingsConfigured = true;
        }
    }
}
