using CIS.API.Configuration;
using CIS.API.Middleware;
using CIS.Application.Interfaces;
using CIS.Application.Services;
using CIS.Infrastructure.Persistence;
using CIS.Infrastructure.MongoDb;
using CIS.Infrastructure.MongoDb.Persistence;
using CIS.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register proxy service for authentication
builder.Services.AddScoped<IAuthProxyService, AuthProxyService>();
AddPersistenceInfrastructure(builder.Services, builder.Configuration);

// Maintenance options
builder.Services.Configure<MaintenanceOptions>(
    builder.Configuration.GetSection(MaintenanceOptions.SectionName));

// OpenAPI
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info = new OpenApiInfo
        {
            Title = "CIS API",
            Version = "v1",
            Description = "Topics, Ideas and Votes API — part of the CIS platform"
        };
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "JWT token obtained from the Java Users API (POST /api/v1/auth/login)"
        };
        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, ct) =>
    {
        var descriptor = context.Description.ActionDescriptor
            as Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor;

        var hasAuthorize =
            descriptor?.MethodInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any() == true ||
            descriptor?.ControllerTypeInfo.GetCustomAttributes(true).OfType<AuthorizeAttribute>().Any() == true;

        if (hasAuthorize)
        {
            operation.Security = [new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            }];
        }
        return Task.CompletedTask;
    });
});

/// <summary>
/// Registers persistence infrastructure (MySQL or MongoDB) based on configuration.
/// </summary>
void AddPersistenceInfrastructure(IServiceCollection services, IConfiguration configuration)
{
    var dbProvider = configuration["DatabaseProvider"] ?? "MySQL";
    if (dbProvider.Equals("MongoDB", StringComparison.OrdinalIgnoreCase))
        services.AddMongoInfrastructure(configuration);
    else
        services.AddInfrastructure(configuration);
}

builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<IIdeaService, IdeaService>();
builder.Services.AddScoped<IVoteService, VoteService>();


// JWT Auth
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
        };
    });

var app = builder.Build();


#region Database Migrations
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetService<CisDbContext>();
    if (dbContext != null)
        dbContext.Database.Migrate();

    var mongoContext = scope.ServiceProvider.GetService<MongoDbContext>();
    if (mongoContext != null)
        await mongoContext.EnsureCollectionsCreatedAsync();
}
#endregion

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "CIS API";
    options.Theme = ScalarTheme.DeepSpace;
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseMiddleware<MaintenanceMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();