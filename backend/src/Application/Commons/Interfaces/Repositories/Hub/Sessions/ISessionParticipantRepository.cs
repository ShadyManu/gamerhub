using Domain.Entities.Hub.Sessions;

namespace Application.Commons.Interfaces.Repositories.Hub.Sessions;

public interface ISessionParticipantRepository : IRepository<SessionParticipantEntity>
{
    Task<bool> IsUserParticipantOfSessionByPollAsync(Guid userId, Guid pollId, CancellationToken cancellationToken);
    Task<bool> IsUserParticipantOfSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<bool> IsUserOwnerOfSessionAndOnlyParticipantAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
    Task<SessionParticipantEntity?> GetByUserAndSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);
}