using System.Threading.RateLimiting;
using Application.Commons.Interfaces.Auth;
using GamerHub.Web.Services;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi.Models;

namespace GamerHub.Web;

public static class WebDependencyInjection
{
    public static void AddWebDependencyInjection(this IServiceCollection services, IConfiguration configuration)
    {
        // CORS policy
        services.AddCors(options =>
        {
            options.AddPolicy("LocalPolicy", b => b
                .WithOrigins([
                    "http://localhost:8100",
                    "http://host.docker.internal:8100",
                    "http://localhost:4200",
                    "http://host.docker.internal:4200",
                    "capacitor://localhost", // Capacitor ios
                    "https://localhost", // Capacitor android
                    "http://localhost"]) // Capacitor android
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()
            );
            options.AddPolicy("ProdPolicy", b => b
                .WithOrigins([
                    "capacitor://localhost", // Capacitor ios
                    "https://localhost", // Capacitor android
                    "http://localhost"]) // Capacitor android
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()
            );
        });
        
        // Rate limiting
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            
            options.AddPolicy("anonymous", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString(),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 30, // Max 30 requests
                        Window = TimeSpan.FromSeconds(10), // 10 second window
                    }));
            
            options.AddPolicy("anonymous-auth", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.Identity?.Name?.ToString(),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10, // Max 10 requests
                        Window = TimeSpan.FromSeconds(10), // 10 second window
                    }));
            
            options.AddPolicy("authenticated", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.Identity?.Name?.ToString(),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10, // Max 10 requests
                        Window = TimeSpan.FromSeconds(10), // 10 second window
                    }));
        });

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });

        services.AddScoped<IUser, CurrentUser>();
        services.AddHttpContextAccessor();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Type JWT as 'Bearer {token}'"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }
}