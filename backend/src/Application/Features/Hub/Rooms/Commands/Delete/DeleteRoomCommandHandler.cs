using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Rooms.Commands.Delete;

public record DeleteRoomCommand(Guid RoomId) : ICommand<bool>;

internal sealed class DeleteRoomCommandHandler : ICommandHandler<DeleteRoomCommand, bool>
{
    private readonly IUser _user;
    private readonly IRoomRepository _roomRepository;
    private readonly ILogger<DeleteRoomCommandHandler> _logger;

    public DeleteRoomCommandHandler(IUser user, IRoomRepository roomRepository, ILogger<DeleteRoomCommandHandler> logger)
    {
        _user = user;
        _roomRepository = roomRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is the owner of the room
        var check = await _roomRepository
            .IsUserOwnerOfTheRoomAsync(request.RoomId, _user.Id, cancellationToken);
        if (check is false)
        {
            _logger.LogWarning("User {UserId} tried to delete room {RoomId} but is not the owner.", _user.Id, request.RoomId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Delete the room
        var result = await _roomRepository.DeleteAsync(request.RoomId, cancellationToken);
        return Result<bool>.Success(result == 1);
    }
}