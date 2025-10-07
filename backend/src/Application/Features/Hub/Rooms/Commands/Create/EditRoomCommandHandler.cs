using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Domain.Entities.Hub.Rooms;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Rooms.Commands.Create;

public record EditRoomCommand(Guid RoomId, string RoomName, List<string> UsersToAdd, List<string> UsersToRemove)
    : ICommand<bool>
{
    
    public (bool IsValid, string ErrorMessage) Validate()
    {
        if (RoomId.Equals(Guid.Empty))
        {
            return (false, ValidatorMessage.InvalidGuid);
        }
        
        return RoomName.Length switch
        {
            > DbConstraint.MaxRoomNameLength => (false,
                ValidatorMessage.MaxLength(nameof(RoomName), DbConstraint.MaxRoomNameLength)),
            < DbConstraint.MinRoomNameLength => (false,
                ValidatorMessage.MinLength(nameof(RoomName), DbConstraint.MinRoomNameLength)),
            _ => (true, string.Empty)
        };
    }
}

internal sealed class EditRoomCommandHandler : ICommandHandler<EditRoomCommand, bool>
{
    private readonly IUser _user;
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<EditRoomCommandHandler> _logger;

    public EditRoomCommandHandler(IUser user, IRoomParticipantRepository roomParticipantRepository, IUserRepository userRepository, IRoomRepository roomRepository, ILogger<EditRoomCommandHandler> logger)
    {
        _user = user;
        _roomParticipantRepository = roomParticipantRepository;
        _userRepository = userRepository;
        _roomRepository = roomRepository;
        _logger = logger;
    }
    public async Task<Result<bool>> Handle(EditRoomCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is the owner of the room
        var check = await _roomParticipantRepository
            .IsUserOwnerOfTheRoomAsync(request.RoomId, _user.Id, cancellationToken);
        if (check is false)
        {
            _logger.LogWarning("User {UserId} tried to edit a room of RoomId: {RoomId} , but is not the owner", _user.Id, request.RoomId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Edit room name
        var room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken);
        if (room is null)
        {
            return Result<bool>.Failure(ErrorMessage.NotFound);
        }
        room.Name = request.RoomName;
        await _roomRepository.SaveChangesAsync(cancellationToken);
        
        // Get user ids to remove and remove them
        var usersToRemoveIds = request.UsersToRemove.Count > 0
            ? await _userRepository.GetAllUserIdsFromUsernamesAsync(request.UsersToRemove)
            : [];
        if (usersToRemoveIds.Count is not 0)
        {
            await _roomParticipantRepository
                .ExecuteDeleteAsync(e => 
                        usersToRemoveIds.Contains(e.UserId) 
                        && (e.WillParticipate == WillParticipateEnum.Yes || e.WillParticipate == WillParticipateEnum.Pending),
                    cancellationToken);
        }
        
        // Get the user ids to add, which usernames exist
        var usersIdsToAdd = request.UsersToAdd.Count > 0
            ? await _userRepository.GetAllUserIdsFromUsernamesAsync(request.UsersToAdd)
            : [];
        if (usersIdsToAdd.Count is 0)
        {
            return Result<bool>.Success(true);
        }
        
        // Filter out user ids that are already in the room
        var existingUserIds = await _roomParticipantRepository
            .GetExistingUserIdsOfRoomAsync(request.RoomId, usersIdsToAdd, cancellationToken);
        var newUsers = usersIdsToAdd
            .Where(e => !existingUserIds.Contains(e))
            .ToList();
        if (newUsers.Count is 0)
        {
            return Result<bool>.Success(true);
        }

        var entriesToAdd = newUsers.Select(e => new RoomParticipantEntity
            {
                RoomId = request.RoomId,
                UserId = e,
                WillParticipate = WillParticipateEnum.Pending,
                Role = RoleEnum.Participant
            })
            .ToList();

        if (entriesToAdd.Count > 0)
        {
            await _roomParticipantRepository.AddRangeAsync(entriesToAdd, cancellationToken);
        }
        
        return Result<bool>.Success(true);
    }
}