using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Dto.Hub.Rooms;

namespace Application.Features.Hub.Rooms.Queries.GetAllByUserId;

public record GetJoinedRoomsQuery : IQuery<List<RoomPreviewDto>>;

internal sealed class GetJoinedRoomsQueryHandler : IQueryHandler<GetJoinedRoomsQuery, List<RoomPreviewDto>>
{
    private readonly IUser _user;
    private readonly IRoomParticipantRepository _roomParticipantRepository;

    public GetJoinedRoomsQueryHandler(IUser user, IRoomParticipantRepository roomParticipantRepository)
    {
        _user = user;
        _roomParticipantRepository = roomParticipantRepository;
    }

    public async Task<Result<List<RoomPreviewDto>>> Handle(GetJoinedRoomsQuery request, CancellationToken cancellationToken)
    {
        var joinedRooms = await _roomParticipantRepository
                .GetJoinedRoomPreviewsAsync(_user.Id, cancellationToken);

        return Result<List<RoomPreviewDto>>.Success(joinedRooms);
    }
}