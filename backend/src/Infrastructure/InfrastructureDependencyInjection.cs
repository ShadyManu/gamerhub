using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Interfaces.Services;
using Infrastructure.BackgroundJobs.Jobs;
using Infrastructure.Data;
using Infrastructure.Data.Interceptors;
using Infrastructure.Data.Repositories;
using Infrastructure.Data.Repositories.Hub.Polls;
using Infrastructure.Data.Repositories.Hub.Rooms;
using Infrastructure.Data.Repositories.Hub.Sessions;
using Infrastructure.Data.Repositories.User;
using Infrastructure.Identity;
using Infrastructure.Mongo;
using Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Quartz;

namespace Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static void AddInfrastructureDependencyInjection(this IServiceCollection services,
        IConfiguration configuration)
    {
        var environment = configuration["ASPNETCORE_ENVIRONMENT"];
        var isTestingEnvironment = environment?.Equals("Testing", StringComparison.OrdinalIgnoreCase) ?? false;
        
        #region Database

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (isTestingEnvironment is false)
        {
            var databaseProvider = configuration["Database:DatabaseProvider"] ?? "MSSQL";
            var keycloakConnectionString = configuration.GetConnectionString("KeycloakConnection");
            if (connectionString is null)
            {
                throw new Exception("Connection string is not found in the configuration");
            }
        
            services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        
            if (databaseProvider.Equals("MSSQL", StringComparison.OrdinalIgnoreCase))
            {
                services.AddDbContext<ApplicationDbContext>((sp, options) =>
                {
                    options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());

                    options.UseSqlServer(connectionString)
                        .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                });
            
                services.AddDbContext<IdentityDbContext>((sp, options) =>
                {
                    options.UseSqlServer(keycloakConnectionString)
                        .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                });
            }
            else if (databaseProvider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                services.AddDbContext<ApplicationDbContext>(
                    (sp, options) =>
                    {
                        options.UseInMemoryDatabase("InMemoryDb");
                        options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                        options.LogTo(Console.WriteLine);
                    });
            }
            // services.AddScoped<ApplicationDbContextInitializer>();
        }
        
        #endregion
        
        #region MongoDB

        if (isTestingEnvironment is false)
        {
            var mongoConnectionString = configuration.GetConnectionString("MongoConnection");
            if (mongoConnectionString is null)
            {
                throw new Exception("MongoDB connection string is not found in the configuration");
            }
            var mongoClientSettings = MongoClientSettings
                .FromConnectionString(mongoConnectionString);
            services.AddSingleton<IMongoClient>(new MongoClient(mongoClientSettings));
            services.AddScoped<IMongoDatabase>(sp =>
            {
                var client = sp.GetRequiredService<IMongoClient>();
                var databaseName = configuration.GetSection("MongoDB:DatabaseName").Value;
                if (string.IsNullOrEmpty(databaseName))
                {
                    throw new Exception("MongoDB database name is not found in the configuration");
                }
                return client.GetDatabase(databaseName);
            });
        
            services.AddScoped<IMongoService, MongoService>();
        }
        #endregion

        #region Repositories
        services.TryAddScoped<IUserRepository, UserRepository>();
        services.TryAddScoped<IUserFileResourceRepository, UserFileResourceRepository>();
        
        services.TryAddScoped<IGameRepository, GameRepository>();
        services.TryAddScoped<IEmptyGameRepository, EmptyGameRepository>();
        
        services.TryAddScoped<IRoomRepository, RoomRepository>();
        services.TryAddScoped<IRoomParticipantRepository, RoomParticipantRepository>();
        
        services.TryAddScoped<ISessionRepository, SessionRepository>();
        services.TryAddScoped<ISessionParticipantRepository, SessionParticipantRepository>();
        services.TryAddScoped<ISessionFileResourceRepository, SessionFileResourceRepository>();
        
        services.TryAddScoped<IPollRepository, PollRepository>();
        services.TryAddScoped<IPollOptionRepository, PollOptionRepository>();
        services.TryAddScoped<IPollAnswerRepository, PollAnswerRepository>();
        
        services.TryAddScoped<IFeedbackRepository, FeedbackRepository>();
        #endregion
        
        #region Identity
        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.Audience = configuration["Authentication:Audience"];
                o.MetadataAddress = configuration["Authentication:MetadataAddress"]!;
                o.TokenValidationParameters = new()
                {
                    ValidIssuer = configuration["Authentication:ValidIssuer"]
                };
                o.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context => {
                        var accessToken = context.Request.Query["accessToken"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) 
                            && path.StartsWithSegments("/chat-hub"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });
        services.AddHttpClient<KeycloakService>();
        services.AddScoped<IAuthService, KeycloakService>();
        #endregion
        
        #region Storage
        services.TryAddScoped<IStorageService, BlobStorageService>();
        #endregion

        if (isTestingEnvironment is false)
        {
            services.AddQuartz(options =>
            {
                PopulateGamesFromSteamApiJobSetup.RegisterJob(services);
                CleanUnusedPicturesJobSetup.RegisterJob(services);
                RemoveExpiredSessionsJobSetup.RegisterJob(services);
                RemoveExpiredPollsJobSetup.RegisterJob(services);
                RemoveOutdatedSteamGamesJobSetup.RegisterJob(services);
            
                options.UsePersistentStore(persistenceOptions =>
                {
                    persistenceOptions.UseSqlServer(cfg =>
                        {
                            cfg.ConnectionString = connectionString;
                        },
                        dataSourceName: "gamerhub");
                
                    persistenceOptions.UseProperties = true;
                    persistenceOptions.UseNewtonsoftJsonSerializer();
                });
            });
            services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);
        }
        
        // SignalR
        services.AddSignalR();
        
        // Caching
        services.AddMemoryCache();
        
        // Time provider
        services.AddSingleton(TimeProvider.System);
    }
}
