using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs.Jobs;

internal sealed class RemoveExpiredSessionsJob : IJob
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IMongoService _mongoService;
    private readonly IStorageService _storageService;
    private readonly ISessionFileResourceRepository _sessionFileResourceRepository;
    private readonly ILogger<RemoveExpiredSessionsJob> _logger;

    internal const string Name = nameof(RemoveExpiredSessionsJob);

    public RemoveExpiredSessionsJob(
        ISessionRepository sessionRepository,
        IMongoService mongoService, 
        IStorageService storageService, 
        ISessionFileResourceRepository sessionFileResourceRepository, ILogger<RemoveExpiredSessionsJob> logger)
    {
        _sessionRepository = sessionRepository;
        _mongoService = mongoService;
        _storageService = storageService;
        _sessionFileResourceRepository = sessionFileResourceRepository;
        _logger = logger;
    }
    
    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting job {JobName}", Name);
        var expiredSessions = await _sessionRepository
            .Queryable()
            .Where(e => e.EndDate < DateTime.Now.AddHours(-4))
            .ToListAsync();
        if (expiredSessions.Count == 0) return;
        
        // Delete all expired chats from MongoDB
        foreach (var session in expiredSessions)
        {
            await _mongoService.DeleteMessageCollectionBySessionId(session.Id.ToString());
        }
        
        // Delete all pictures of the expired chats
        var sessionIdsToDelete = expiredSessions.Select(e => e.Id).ToList();
        var filesToDelete = await _sessionFileResourceRepository
            .Queryable()
            .Where(e => sessionIdsToDelete.Contains(e.SessionId))
            .ToListAsync();
        foreach (var file in filesToDelete)
        {
            await _storageService.DeleteImageAsync(file.Name, StorageContainerEnum.Session);
        }

        // Delete all expired sessions
        await _sessionRepository.DeleteRangeAsync(expiredSessions);
        _logger.LogInformation("Finished job {JobName}", Name);
    }
}

internal static class RemoveExpiredSessionsJobSetup
{
    public static void RegisterJob(IServiceCollection services)
    {
        services.AddQuartz(options =>
        {
            // Register the job
            options.AddJob<RemoveExpiredSessionsJob>(c => c
                .StoreDurably()
                .WithIdentity(RemoveExpiredSessionsJob.Name));

            // Associate the job to a trigger
            options.AddTrigger(t => t
                .ForJob(RemoveExpiredSessionsJob.Name)
                .WithIdentity($"{RemoveExpiredSessionsJob.Name}-Trigger")
                .WithSchedule(CronScheduleBuilder
                    .DailyAtHourAndMinute(16, 0) // Every day at 4:00 PM UTC
                    .InTimeZone(TimeZoneInfo.Utc))); // Guarantee UTC time
        });
    }
}