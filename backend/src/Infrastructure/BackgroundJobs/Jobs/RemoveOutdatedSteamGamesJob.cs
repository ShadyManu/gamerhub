using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs.Jobs;

internal sealed class RemoveOutdatedSteamGamesJob : IJob
{
    private readonly ISteamService _steamService;
    private readonly IGameRepository _gameRepository;
    private readonly IEmptyGameRepository _emptyGameRepository;
    private readonly ILogger<RemoveOutdatedSteamGamesJob> _logger;

    internal const string Name = nameof(RemoveOutdatedSteamGamesJob);

    public RemoveOutdatedSteamGamesJob(ISteamService steamService, IGameRepository gameRepository, IEmptyGameRepository emptyGameRepository, ILogger<RemoveOutdatedSteamGamesJob> logger)
    {
        _steamService = steamService;
        _gameRepository = gameRepository;
        _emptyGameRepository = emptyGameRepository;
        _logger = logger;
    }


    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting job {JobName}", Name);
        var apps = await _steamService.GetGamesAsync();
        var appIds = apps
            .Select(e => e.AppId)
            .Distinct()
            .ToList();

        var games = await _gameRepository.GetAllAsync();
        var outdatedGames = games
            .Where(e => !appIds.Contains(e.AppId))
            .ToList();
        if (outdatedGames.Count > 0)
        {
            await _gameRepository.DeleteRangeAsync(outdatedGames);
        }

        var emptyGames = await _emptyGameRepository.GetAllAsync();
        var outdatedEmptyGames = emptyGames
            .Where(e => !appIds.Contains(e.AppId))
            .ToList();
        if (outdatedEmptyGames.Count > 0)
        {
            await _emptyGameRepository.DeleteRangeAsync(outdatedEmptyGames);
        }
        _logger.LogInformation("Finished job {JobName}", Name);
    }
}

internal static class RemoveOutdatedSteamGamesJobSetup
{
    public static void RegisterJob(IServiceCollection services)
    {
        services.AddQuartz(options =>
        {
            // Register the job
            options.AddJob<RemoveOutdatedSteamGamesJob>(c => c
                .StoreDurably()
                .WithIdentity(RemoveOutdatedSteamGamesJob.Name));

            // Associate the job to a trigger
            options.AddTrigger(t => t
                .ForJob(RemoveOutdatedSteamGamesJob.Name)
                .WithIdentity($"{RemoveOutdatedSteamGamesJob.Name}-Trigger")
                .WithSchedule(CronScheduleBuilder
                    .DailyAtHourAndMinute(3, 0) // Every day at 03:00 AM UTC
                    .InTimeZone(TimeZoneInfo.Utc))); // Guarantee UTC time
        });
    }
}