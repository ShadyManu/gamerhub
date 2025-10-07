using Application.Dto.Hub.Sessions;
using Domain.Entities.Hub.Sessions;

namespace Application.Commons.Interfaces.Repositories.Hub.Sessions;

public interface ISessionRepository : IRepository<SessionEntity>
{
    Task<SessionEntity?> GetWithRelatedEntitiesNoTrackingAsync(Guid sessionId, CancellationToken cancellationToken);
    Task<List<SessionPreviewDto>> GetAllActiveSessionPreviewsByRoomIdAsync(Guid roomId, Guid userId, CancellationToken cancellationToken);
}