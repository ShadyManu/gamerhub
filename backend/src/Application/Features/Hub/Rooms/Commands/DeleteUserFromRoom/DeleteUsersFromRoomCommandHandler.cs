using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Rooms.Commands.DeleteUserFromRoom;

public record DeleteUsersFromRoomCommand(Guid RoomId, List<Guid> UsersIds) : ICommand<bool>;

internal sealed class DeleteUsersFromRoomCommandHandler : ICommandHandler<DeleteUsersFromRoomCommand, bool>
{
    private readonly IUser _user;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly ILogger<DeleteUsersFromRoomCommandHandler> _logger;

    public DeleteUsersFromRoomCommandHandler(IUser user, IRoomParticipantRepository roomParticipantRepository, ILogger<DeleteUsersFromRoomCommandHandler> logger)
    {
        _user = user;
        _roomParticipantRepository = roomParticipantRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(DeleteUsersFromRoomCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is the owner of the room
        var check = await _roomParticipantRepository
            .IsUserOwnerOfTheRoomAsync(request.RoomId, _user.Id, cancellationToken);
        if (check is false)
        {
            _logger.LogWarning("User {UserId} tried to delete users from room {RoomId} but is not the owner.", _user.Id, request.RoomId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Remove users
        var deleted = await _roomParticipantRepository
            .ExecuteDeleteAsync(e => 
                    e.RoomId == request.RoomId 
                    && request.UsersIds.Contains(e.UserId),
                cancellationToken);
        
        return Result<bool>.Success(deleted == request.UsersIds.Count);
    }
}