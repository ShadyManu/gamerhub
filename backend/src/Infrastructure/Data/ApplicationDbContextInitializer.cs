using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data;

public static class AppInitializer
{
    public static async Task MigrateAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetService<ApplicationDbContext>();
        if (context is null) return;

        var logger = scope.ServiceProvider.GetService<ILogger<ApplicationDbContext>>();
        if (logger is null) return;
        
        await ApplyMigrationsAsync(context, logger);
    }

    public static async Task SeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetService<ApplicationDbContext>();
        if (context is null) return;

        var logger = scope.ServiceProvider.GetService<ILogger<ApplicationDbContext>>();
        if (logger is null) return;
        
        await SeedAsync(context, logger);
    }
    
    private static async Task ApplyMigrationsAsync(ApplicationDbContext context, ILogger<ApplicationDbContext> logger)
    {
        if (context.Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory")
        {
            try
            {
                await context.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating the database.");
                throw;
            }
        }
        else
        {
            Console.WriteLine("Skipping migrations for InMemoryDatabase.");
        }
    }
    
    
    private static async Task SeedAsync(ApplicationDbContext context, ILogger<ApplicationDbContext> logger)
    {
        try
        {
            await Task.Delay(500);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seed the database.");
            throw;
        }
    }
}