using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Dto.Hub.Rooms;

namespace Application.Features.Hub.Rooms.Queries.GetPendingInvitesByUserId;

public record GetPendingInvitesByUserIdQuery : IQuery<List<PendingInviteDto>>;

public class GetPendingInvitesByUserIdQueryHandler : IQueryHandler<GetPendingInvitesByUserIdQuery, List<PendingInviteDto>>
{
    private readonly IUser _user;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IGameRepository _gameRepository;
    private readonly IUserRepository _userRepository;

    public GetPendingInvitesByUserIdQueryHandler(
        IUser user,
        IRoomParticipantRepository roomParticipantRepository,
        IUserRepository userRepository,
        IRoomRepository roomRepository,
        IGameRepository gameRepository)
    {
        _user = user;
        _roomParticipantRepository = roomParticipantRepository;
        _userRepository = userRepository;
        _roomRepository = roomRepository;
        _gameRepository = gameRepository;
    }

    public async Task<Result<List<PendingInviteDto>>> Handle(GetPendingInvitesByUserIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _user.Id;

        // Query to get all the pending invites for the user
        var roomParticipants = await _roomParticipantRepository
            .GetPendingRoomInviteAsync(userId, cancellationToken);
        if (roomParticipants.Count is 0)
        {
            return Result<List<PendingInviteDto>>.Success([]);
        }
        
        var userIds = roomParticipants
            .Select(e => Guid.TryParse(e.CreatedBy, out var guid) ? guid : (Guid?)null)
            .Where(guid => guid is not null)
            .Select(guid => guid!.Value)
            .ToList();
        var userIdsAndUsernames = await _userRepository.GetUsersIdsAndUsernamesByIdsAsync(userIds);
        
        var result = roomParticipants
            .Select(e => new PendingInviteDto
            {
                RoomId = e.RoomId,
                GameImage = e.GameImageUrl,
                InvitedBy = userIdsAndUsernames.Find(u => u.UserId.ToString() == e.CreatedBy).Username,
                GameName = e.GameName
            })
            .ToList();
        
        return Result<List<PendingInviteDto>>.Success(result);
    }
}