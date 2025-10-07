using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;

namespace Application.Features.Hub.Rooms.Queries.GetCanCreateRoom;

public record CanCreateRoomQuery(Guid GameId): IQuery<bool>;

internal sealed class CanCreateRoomQueryHandler: IQueryHandler<CanCreateRoomQuery, bool>
{
    private readonly IUser _user;
    private readonly IRoomParticipantRepository _roomRepository;

    public CanCreateRoomQueryHandler(IUser user, IRoomParticipantRepository roomRepository)
    {
        _user = user;
        _roomRepository = roomRepository;
    }

    public async Task<Result<bool>> Handle(CanCreateRoomQuery request, CancellationToken cancellationToken)
    {
        var hasAlreadyCreatedRoom = await _roomRepository
            .HasUserAlreadyCreatedRoomAsync(_user.Id, request.GameId, cancellationToken);
        
        return Result<bool>.Success(!hasAlreadyCreatedRoom);
    }
}