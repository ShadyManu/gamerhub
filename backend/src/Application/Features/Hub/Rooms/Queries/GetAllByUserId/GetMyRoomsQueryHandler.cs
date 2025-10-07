using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Dto.Hub.Rooms;

namespace Application.Features.Hub.Rooms.Queries.GetAllByUserId;

public record GetMyRoomsQuery : IQuery<List<RoomPreviewDto>>;

internal sealed class GetMyRoomsQueryHandler : IQueryHandler<GetMyRoomsQuery, List<RoomPreviewDto>>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IUser _user;

    public GetMyRoomsQueryHandler(IRoomRepository roomRepository, IUser user)
    {
        _roomRepository = roomRepository;
        _user = user;
    }

    public async Task<Result<List<RoomPreviewDto>>> Handle(GetMyRoomsQuery request, CancellationToken cancellationToken)
    {
        var result = await _roomRepository
            .GetMyRoomsAsync(_user.Id, cancellationToken);
            
        return Result<List<RoomPreviewDto>>.Success(result);
    }
}