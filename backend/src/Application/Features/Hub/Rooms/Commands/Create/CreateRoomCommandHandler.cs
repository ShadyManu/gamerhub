using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Features.Hub.Rooms.Queries.GetCanCreateRoom;
using Domain.Entities.Hub.Rooms;
using Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Rooms.Commands.Create;

public sealed record CreateRoomCommand(Guid GameId, string Name, List<string> InvitedUsernames) : ICommand<Guid?>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        return Name.Length switch
        {
            > DbConstraint.MaxRoomNameLength => (false,
                ValidatorMessage.MaxLength(nameof(Name), DbConstraint.MaxRoomNameLength)),
            < DbConstraint.MinRoomNameLength => (false,
                ValidatorMessage.MinLength(nameof(Name), DbConstraint.MinRoomNameLength)),
            _ => (true, string.Empty)
        };
    }
}

internal sealed class CreateRoomCommandHandler : ICommandHandler<CreateRoomCommand, Guid?>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly IUser _user;
    private readonly IUserRepository _userRepository;
    private readonly ISender _sender;
    private readonly ILogger<CreateRoomCommandHandler> _logger;

    public CreateRoomCommandHandler(IRoomRepository roomRepository, IRoomParticipantRepository roomParticipantRepository, IUser user, IUserRepository userRepository, ISender sender, ILogger<CreateRoomCommandHandler> logger)
    {
        _roomRepository = roomRepository;
        _roomParticipantRepository = roomParticipantRepository;
        _user = user;
        _userRepository = userRepository;
        _sender = sender;
        _logger = logger;
    }

    public async Task<Result<Guid?>> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var room = new RoomEntity
        {
            GameId = request.GameId,
            Name = request.Name
        };
        
        var canCreateRoom = await _sender.Send(new CanCreateRoomQuery(request.GameId), cancellationToken);
        if (!canCreateRoom.Data)
        {
            _logger.LogWarning("User {UserId} tried to create a room of GameId: {GameId} , but already has one", _user.Id, request.GameId);
            return Result<Guid?>.Failure(ErrorMessage.AlreadyCreateRoom);
        }
        
        await _roomRepository.AddAsync(room, cancellationToken);
        
        var ownerParticipant = new RoomParticipantEntity
        {
            RoomId = room.Id,
            UserId = _user.Id,
            WillParticipate = WillParticipateEnum.Yes,
            Role = RoleEnum.Host
        };
        
        if (request.InvitedUsernames.Count == 0)
        {
            await _roomParticipantRepository.AddAsync(ownerParticipant, cancellationToken);
            return Result<Guid?>.Success(room.Id);
        }
        
        var invitedUsers = await _userRepository
            .GetAllUserIdsFromUsernamesAsync(request.InvitedUsernames);
        invitedUsers.Add(_user.Id);
        var roomParticipants = invitedUsers.Select(userId => new RoomParticipantEntity
        {
            RoomId = room.Id,
            UserId = userId,
            WillParticipate = userId.Equals(_user.Id) ? WillParticipateEnum.Yes : WillParticipateEnum.Pending,
            Role = userId.Equals(_user.Id) ? RoleEnum.Host : RoleEnum.Participant
        }).ToList();
        await _roomParticipantRepository.AddRangeAsync(roomParticipants, cancellationToken);

        return Result<Guid?>.Success(room.Id);
    }
}