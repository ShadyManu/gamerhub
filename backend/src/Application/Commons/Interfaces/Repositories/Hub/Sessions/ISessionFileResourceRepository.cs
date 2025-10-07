using Domain.Entities.Hub.Sessions;

namespace Application.Commons.Interfaces.Repositories.Hub.Sessions;

public interface ISessionFileResourceRepository : IRepository<SessionFileResourceEntity>
{
    Task<SessionFileResourceEntity?> GetSessionFileResourceIfOwnerAsync(Guid userId, Guid sessionId, Guid sessionFileResourceId, CancellationToken cancellationToken);
}