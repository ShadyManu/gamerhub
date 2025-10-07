using Application.Commons.Interfaces.Services;
using Application.Dto.SteamApi;
using Carter.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class SteamEndpoints() : ApiModule("/steam")
{
    private const string EndpointTag = "Steam";

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // GET
        app.MapGet("/{appId:long}", async (ISteamService steamService, long appId) =>
                await steamService.GetNumberOfCurrentPlayersAsync(appId))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("anonymous");
        
        // POST
        app.MapPost("/reviews", async (ISteamService steamService, GetSteamReviewsDto getSteamReviews) =>
                await steamService.GetReviewsAsync(getSteamReviews.AppId, getSteamReviews.Cursor))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("anonymous");
    }
}