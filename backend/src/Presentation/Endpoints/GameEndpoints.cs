using Application.Features.Games.Queries.GetAllPreviewsFilteredByName;
using Application.Features.Games.Queries.GetGameDetails;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class GameEndpoints() : ApiModule("/game")
{
    private const string EndpointTag = "Game";
    
    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // GET
        app.MapGet("/previews", async (ISender sender, string name, short skip) =>
                await sender.Send(new GetAllPreviewsFilteredByNameQuery(name, skip)))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("anonymous");
        
        app.MapGet("/game-details", async (ISender sender, Guid id, long appId) =>
                await sender.Send(new GetGameDetailsQuery(id, appId)))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("anonymous");
    }
}