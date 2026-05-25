using CIS.Application.Interfaces;
using CIS.Application.Services;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.MongoDb.Persistence;
using CIS.Infrastructure.MongoDb.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CIS.Infrastructure.MongoDb
{
    /// <summary>
    /// Registers MongoDB implementations of the repository interfaces.
    /// Drop-in replacement for AddInfrastructure() from CIS.Infrastructure.
    /// </summary>
    public static class MongoInfrastructureDependencyInjection
    {
        public static IServiceCollection AddMongoInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            #region MongoDB Context
            MongoDbContext.ConfigureMappings();
            services.AddSingleton<MongoDbContext>();

            #endregion

            #region Repository Registrations - MongoDB Implementations

            services.AddScoped<ITopicRepository, MongoTopicRepository>();
            services.AddScoped<IIdeaRepository, MongoIdeaRepository>();
            services.AddScoped<IVoteRepository, MongoVoteRepository>();
            services.AddScoped<IUserRepository, MongoUserRepository>();

            #endregion

            #region Service Registrations — same as MySQL

            services.AddScoped<ITopicService, TopicService>();
            services.AddScoped<IIdeaService, IdeaService>();
            services.AddScoped<IVoteService, VoteService>();

            #endregion

            return services;
        }
    }
}