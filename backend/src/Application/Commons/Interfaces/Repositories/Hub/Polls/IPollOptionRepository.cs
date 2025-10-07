using Domain.Entities.Hub.Polls;

namespace Application.Commons.Interfaces.Repositories.Hub.Polls;

public interface IPollOptionRepository : IRepository<PollOptionEntity>
{
    Task<List<PollAnswerEntity>> GetPreviousUserAnswersAsync(Guid pollId, Guid userId, CancellationToken cancellationToken);
}