using Application.Commons.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs.Jobs;

internal sealed class PopulateGamesFromSteamApiJob : IJob
{
    private readonly ISteamService _steamService;
    private readonly ILogger<PopulateGamesFromSteamApiJob> _logger;

    internal const string Name = nameof(PopulateGamesFromSteamApiJob);

    public PopulateGamesFromSteamApiJob(ISteamService steamService, ILogger<PopulateGamesFromSteamApiJob> logger)
    {
        _steamService = steamService;
        _logger = logger;
    }


    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting job {JobName}", Name);
        await _steamService.PopulateDatabase();
        _logger.LogInformation("Finished job {JobName}", Name);
    }
}

internal static class PopulateGamesFromSteamApiJobSetup
{
    public static void RegisterJob(IServiceCollection services)
    {
        services.AddQuartz(options =>
        {
            // Register the job
            options.AddJob<PopulateGamesFromSteamApiJob>(c => c
                .StoreDurably()
                .WithIdentity(PopulateGamesFromSteamApiJob.Name));

            // Associate the job to a trigger
            options.AddTrigger(t =>
                t
                .ForJob(PopulateGamesFromSteamApiJob.Name)
                .WithIdentity($"{PopulateGamesFromSteamApiJob.Name}-Trigger")
                .WithSchedule(CronScheduleBuilder
                    .DailyAtHourAndMinute(10, 30) // Every day at 10:30 AM UTC
                    .InTimeZone(TimeZoneInfo.Utc))); // Guarantee UTC time
        });
    }
}