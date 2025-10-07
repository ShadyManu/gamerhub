using Application.Dto.Hub.Rooms;
using Application.Features.Hub.Rooms.Commands.Create;
using Application.Features.Hub.Rooms.Commands.Delete;
using Application.Features.Hub.Rooms.Commands.DeleteUserFromRoom;
using Application.Features.Hub.Rooms.Commands.UpdateInvite;
using Application.Features.Hub.Rooms.Queries.GetAllByUserId;
using Application.Features.Hub.Rooms.Queries.GetCanCreateRoom;
using Application.Features.Hub.Rooms.Queries.GetPendingInvitesByUserId;
using Application.Features.Hub.Rooms.Queries.GetRoomParticipants;
using Carter.OpenApi;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Presentation.Extensions;

namespace Presentation.Endpoints;

public class RoomEndpoints() : ApiModule("/room")
{
    private const string EndpointTag = "Room";

    public override void AddRoutes(IEndpointRouteBuilder app)
    {
        // GET
        app.MapGet("", async (ISender sender) =>
                await sender.Send(new GetMyRoomsQuery()))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapGet("/pending-invites", async (ISender sender) =>
                await sender.Send(new GetPendingInvitesByUserIdQuery()))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapGet("/joined", async (ISender sender) =>
                await sender.Send(new GetJoinedRoomsQuery()))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapGet("/{roomId}/participants", async (ISender sender, Guid roomId) =>
                await sender.Send(new GetRoomParticipantsQuery(roomId)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapGet("/can-create/{gameId}", async (ISender sender, Guid gameId) =>
                await sender.Send(new CanCreateRoomQuery(gameId)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // POST
        app.MapPost("/", async (ISender sender, CreateRoomDto createRoom) => 
                await sender.Send(new CreateRoomCommand(createRoom.GameId, createRoom.Name, createRoom.InvitedUsernames)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // PATCH
        app.MapPatch("/respond-invite", async (ISender sender, RespondRoomInviteDto respondRoomInvite) => 
                await sender.Send(new RespondRoomInviteCommand(respondRoomInvite.RoomId, respondRoomInvite.Action)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapPatch("/edit", async (ISender sender, EditRoomDto inviteUsersToRoom) => 
                await sender.Send(new EditRoomCommand(
                    inviteUsersToRoom.RoomId,
                    inviteUsersToRoom.RoomName,
                    inviteUsersToRoom.UsersToAdd,
                    inviteUsersToRoom.UsersToRemove)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        
        // DELETE
        app.MapDelete("/{roomId:guid}", async (ISender sender, Guid roomId) => 
                await sender.Send(new DeleteRoomCommand(roomId)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
        app.MapPost("/remove-users", async (ISender sender, RemoveUsersFromRoomDto removeUsersFromRoom) => 
                await sender.Send(new DeleteUsersFromRoomCommand(removeUsersFromRoom.RoomId, removeUsersFromRoom.UserIds)))
            .RequireAuthorization()
            .IncludeInOpenApi()
            .WithTags(EndpointTag)
            .RequireRateLimiting("authenticated");
    }
}