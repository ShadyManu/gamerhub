using Application.Dto.Hub.Rooms;
using Domain.Entities.Hub.Rooms;

namespace Application.Commons.Interfaces.Repositories.Hub.Rooms;

public interface IRoomRepository : IRepository<RoomEntity>
{
    Task<bool> IsUserOwnerOfTheRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken);
    Task<List<RoomPreviewDto>> GetMyRoomsAsync(Guid userId, CancellationToken cancellationToken);
}