using CIS.Application.Interfaces;
using CIS.Application.Services;
using CIS.Domain.Interfaces;
using CIS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CIS.Infrastructure.Persistence
{
    /// <summary>
    /// Provides extension methods to register infrastructure layer dependencies
    /// such as DbContext, repositories, and application services.
    /// </summary>
    public static class InfrastructureDependencyInjection
    {
        /// <summary>
        /// Registers infrastructure services into the dependency injection container.
        /// </summary>
        /// <param name="services">Service collection to add dependencies to</param>
        /// <param name="configuration">Application configuration instance</param>
        /// <returns>The updated service collection</returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            #region DbContext Configuration

            var connectionString = configuration.GetConnectionString("CisDatabase");
            var serverVersion = ServerVersion.AutoDetect(connectionString);

            services.AddDbContext<CisDbContext>(options =>
                options.UseMySql(connectionString, serverVersion));

            #endregion

            #region Repository Registrations

            services.AddScoped<ITopicRepository, TopicRepository>();
            services.AddScoped<IIdeaRepository, IdeaRepository>();
            services.AddScoped<IVoteRepository, VoteRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            #endregion

            #region Service Registrations

            services.AddScoped<ITopicService, TopicService>();
            services.AddScoped<IIdeaService, IdeaService>();
            services.AddScoped<IVoteService, VoteService>();

            #endregion

            return services;
        }
    }
}