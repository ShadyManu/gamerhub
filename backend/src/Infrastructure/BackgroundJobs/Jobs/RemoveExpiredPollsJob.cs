using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs.Jobs;

internal sealed class RemoveExpiredPollsJob : IJob
{
    private readonly IPollRepository _pollRepository;
    private readonly ILogger<RemoveExpiredPollsJob> _logger;

    internal const string Name = nameof(RemoveExpiredPollsJob);

    public RemoveExpiredPollsJob(IPollRepository repository, ILogger<RemoveExpiredPollsJob> logger)
    {
        _pollRepository = repository;
        _logger = logger;
    }
    
    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting job {JobName}", Name);

        var expiredPolls = await _pollRepository
            .GetAllExpiredPollsAsync();
        if (expiredPolls.Count == 0) return;
        
        // Delete all expired polls
        await _pollRepository.DeleteRangeAsync(expiredPolls);
        
        _logger.LogInformation("Finished job {JobName}", Name);
    }
}

internal static class RemoveExpiredPollsJobSetup
{
    public static void RegisterJob(IServiceCollection services)
    {
        services.AddQuartz(options =>
        {
            // Register the job
            options.AddJob<RemoveExpiredPollsJob>(c => c
                .StoreDurably()
                .WithIdentity(RemoveExpiredPollsJob.Name));

            // Associate the job to a trigger
            options.AddTrigger(t => t
                .ForJob(RemoveExpiredPollsJob.Name)
                .WithIdentity($"{RemoveExpiredPollsJob.Name}-Trigger")
                .WithSchedule(CronScheduleBuilder
                    .DailyAtHourAndMinute(15, 0) // Every day at 3:00 PM UTC
                    .InTimeZone(TimeZoneInfo.Utc))); // Guarantee UTC time
        });
    }
}