using Application.Commons.Constants;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.Chat;
using Application.Dto.Hub.Sessions;
using Application.Features.Hub.Sessions.Commands.Create;
using Application.Features.Hub.Sessions.Commands.Delete;
using Application.Features.Hub.Sessions.Queries.GetAll;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Session;
using Microsoft.IdentityModel.Tokens;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class ChatEndpoints() : ApiModule("/chat")
{
    private const string EndpointTag = "Chat";

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // GET
        app.MapGet("/{sessionId:guid}", async ([FromServices] IMongoService mongoService, Guid sessionId) => 
                await mongoService.GetMessagesBySessionId(sessionId.ToString()))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // POST
        app.MapPost("/upload-picture", async ([FromServices] ISender sender, [FromForm] IFormFile file, [FromForm] Guid sessionId) => 
                await sender.Send(new UploadSessionPictureCommand(file, sessionId)))
            .DisableAntiforgery()
            .IncludeInOpenApi()
            .RequireAuthorization()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapPost("/users", async ([FromServices] ISender sender, [FromBody] GetUsersDto getUsers) =>
            await sender.Send(new GetSessionUsersByUsernameCommand(getUsers.Usernames, getUsers.SessionId)))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // DELETE
        app.MapDelete("/{sessionId:guid}/{sessionFileResourceId:guid}", async ([FromServices] ISender sender, Guid sessionId, Guid sessionFileResourceId) => 
                await sender.Send(new DeleteSessionPictureCommand(sessionId, sessionFileResourceId)))
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
            
    }
}