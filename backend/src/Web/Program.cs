using Application;
using Carter;
using GamerHub.Web;
using GamerHub.Web.Extensions;
using Infrastructure;
using Infrastructure.Data;
using Infrastructure.WebSockets;

var builder = WebApplication.CreateBuilder(args);

var environment = builder.Configuration["DOTNET_ENVIRONMENT"];
var isTestingEnvironment = environment?.Equals("Testing", StringComparison.OrdinalIgnoreCase) ?? false;

#region Logging

if (isTestingEnvironment is false)
{
    var seqUrl = builder.Configuration.GetValue<string>("Seq:Url");
    if (string.IsNullOrEmpty(seqUrl))
    {
        throw new Exception("Seq URL is not configured");
    }

    builder.Logging.ClearProviders();
    builder.Logging.AddOpenTelemetry(x =>
    {
        x.IncludeScopes = true;
        x.IncludeFormattedMessage = true;
    });
    builder.Logging.AddSeq(seqUrl);
}
#endregion

// Add services to the container.
builder.Services.AddInfrastructureDependencyInjection(builder.Configuration);
builder.Services.AddApplicationDependencyInjection();
builder.Services.AddWebDependencyInjection(builder.Configuration);

builder.Services.AddSwaggerGenWithAuth(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("LocalPolicy");
}
else
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    
    app.UseCors("ProdPolicy");
}

if (app.Configuration.GetValue<bool>("Database:ApplyMigration"))
{
    await app.MigrateAsync();
}

if (app.Configuration.GetValue<bool>("Database:SeedData"))
{
    await app.SeedAsync();
}

app.MapFallbackToFile("index.html");

app.UseForwardedHeaders();

app.UseRouting();

app.UseExceptionHandler(options => { });

app.UseRateLimiter();

app.MapCarter(); // Will add with reflection all endpoints which extend the class

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("chat-hub");

app.Run();

public partial class Program { }