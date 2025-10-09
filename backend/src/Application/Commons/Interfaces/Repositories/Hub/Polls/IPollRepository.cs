using Domain.Entities.Hub.Polls;

namespace Application.Commons.Interfaces.Repositories.Hub.Polls;

public interface IPollRepository : IRepository<PollEntity>
{
    Task<PollEntity?> GetByIdAsNoTrackingWithRelatedEntitiesAsync(Guid id, CancellationToken ct);
    Task<List<PollEntity>> GetAllExpiredPollsAsync();
}