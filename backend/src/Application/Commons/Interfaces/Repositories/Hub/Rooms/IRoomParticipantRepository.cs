using Application.Dto.Hub.Rooms;
using Domain.Entities.Hub.Rooms;

namespace Application.Commons.Interfaces.Repositories.Hub.Rooms;

public interface IRoomParticipantRepository : IRepository<RoomParticipantEntity>
{
    Task<bool> IsUserOwnerOfTheRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken);
    Task<bool> IsUserMemberOfTheRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken);
    Task<List<Guid>> GetExistingUserIdsOfRoomAsync(Guid roomId, List<Guid> userIds, CancellationToken cancellationToken);
    Task<RoomParticipantEntity?> GetRoomParticipantIfAllowedAsync(Guid roomId, Guid userId, CancellationToken cancellationToken);
    Task<List<RoomPreviewDto>> GetJoinedRoomPreviewsAsync(Guid userId, CancellationToken cancellationToken);
    Task<bool> HasUserAlreadyCreatedRoomAsync(Guid gameId, Guid userId, CancellationToken cancellationToken);
    Task<List<PendingRoomInviteDto>> GetPendingRoomInviteAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<RoomParticipantDto>> GetRoomParticipantsByRoomIdAsync(Guid roomId, CancellationToken cancellationToken);
}