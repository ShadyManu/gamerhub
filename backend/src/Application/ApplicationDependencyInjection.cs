using System.Reflection;
using Application.Commons.Behaviors;
using Application.Commons.Interfaces.Services;
using Application.Dto;
using Application.Services;
using Carter;
using Mapster;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Application;

public static class ApplicationDependencyInjection
{
    public static void AddApplicationDependencyInjection(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));
        });
        
        services.AddMapster();
        MapsterConfig.Configure();

        services.AddCarter();
        
        services.AddHttpClient<SteamService>();
        
        services.TryAddScoped<ISteamService, SteamService>();
    }
}