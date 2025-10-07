using Application.Dto.Hub.Sessions;
using Application.Features.Hub.Sessions.Commands.Create;
using Application.Features.Hub.Sessions.Commands.Delete;
using Application.Features.Hub.Sessions.Commands.Update;
using Application.Features.Hub.Sessions.Queries.Get;
using Application.Features.Hub.Sessions.Queries.GetAll;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class SessionEndpoints() : ApiModule("/session")
{
    private const string EndpointTag = "Session";

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // GET
        app.MapGet("/{sessionId:guid}", async (ISender sender, Guid sessionId) => 
                await sender.Send(new GetSessionQuery(sessionId)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapGet("/", async (ISender sender, Guid roomId) =>
                await sender.Send(new GetAllSessionsByRoomQuery(roomId)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
            
        // POST
        app.MapPost("/", async (ISender sender, CreateSessionDto createSession) => 
                await sender.Send(new CreateSessionCommand(createSession.RoomId, createSession.Name, createSession.StartDate, createSession.EndDate)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // PATCH
        app.MapPatch("/respond-invite", async (ISender sender, RespondSessionInviteDto respondSessionInvite) => 
                await sender.Send(new RespondSessionInviteCommand(respondSessionInvite.SessionId, respondSessionInvite.Action)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // DELETE
        app.MapDelete("/{sessionId:guid}", async (ISender sender, Guid sessionId) => 
                await sender.Send(new DeleteSessionCommand(sessionId)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
    }
}