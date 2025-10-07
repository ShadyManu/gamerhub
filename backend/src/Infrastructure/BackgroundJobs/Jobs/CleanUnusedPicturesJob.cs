using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Interfaces.Services;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.BackgroundJobs.Jobs;

internal sealed class CleanUnusedPicturesJob : IJob
{
    private readonly IUserFileResourceRepository _userFileResourceRepository;
    private readonly ISessionFileResourceRepository _sessionFileResourceRepository;
    private readonly IStorageService _storageService;
    private readonly ILogger<CleanUnusedPicturesJob> _logger;
    
    internal const string Name = nameof(CleanUnusedPicturesJob);

    public CleanUnusedPicturesJob(IUserFileResourceRepository userFileResourceRepository, ISessionFileResourceRepository sessionFileResourceRepository, IStorageService storageService, ILogger<CleanUnusedPicturesJob> logger)
    {
        _userFileResourceRepository = userFileResourceRepository;
        _sessionFileResourceRepository = sessionFileResourceRepository;
        _storageService = storageService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting job {JobName}", Name);
        await CleanUserPicturesAsync();
        await CleanSessionPicturesAsync();
        _logger.LogInformation("Finished job {JobName}", Name);
    }

    private async Task CleanUserPicturesAsync()
    {
        var fileNames = await _storageService.GetAllFileNamesAsync(StorageContainerEnum.User);
        var usedFileNames = await _userFileResourceRepository
            .Queryable()
            .Select(e => e.Name)
            .ToListAsync();
        
        var unusedFileNames = fileNames.Except(usedFileNames).ToList();

        foreach (var unusedFile in unusedFileNames)
        {
            await _storageService.DeleteImageAsync(unusedFile, StorageContainerEnum.User);
        }
    }
    
    private async Task CleanSessionPicturesAsync() 
    {
        var fileNames = await _storageService.GetAllFileNamesAsync(StorageContainerEnum.Session);
        var usedFileNames = await _sessionFileResourceRepository
            .Queryable()
            .Select(e => e.Name)
            .ToListAsync();
        
        var unusedFileNames = fileNames.Except(usedFileNames).ToList();

        foreach (var unusedFile in unusedFileNames)
        {
            await _storageService.DeleteImageAsync(unusedFile, StorageContainerEnum.Session);
        }
    }
}

internal static class CleanUnusedPicturesJobSetup
{
    public static void RegisterJob(IServiceCollection services)
    {
        services.AddQuartz(options =>
        {
            // Register the job
            options.AddJob<CleanUnusedPicturesJob>(c => c
                .StoreDurably()
                .WithIdentity(CleanUnusedPicturesJob.Name));

            // Associate the job to a trigger
            options.AddTrigger(t => t
                .ForJob(CleanUnusedPicturesJob.Name)
                .WithIdentity($"{CleanUnusedPicturesJob.Name}-Trigger")
                .WithSchedule(CronScheduleBuilder
                    .WeeklyOnDayAndHourAndMinute(DayOfWeek.Monday, 6, 0) // Every monday at 6:00 AM UTC
                    .InTimeZone(TimeZoneInfo.Utc))); // Guarantee UTC time
        });
    }
}