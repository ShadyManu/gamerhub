using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Domain.Entities.Hub.Polls;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Polls;

public class PollOptionRepository(ApplicationDbContext context) 
    : BaseRepository<PollOptionEntity>(context), IPollOptionRepository
{
    public async Task<List<PollAnswerEntity>> GetPreviousUserAnswersAsync(Guid pollId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .PollOptions
            .AsQueryable()
            .Where(e => e.PollId == pollId)
            .SelectMany(e => e.Answers)
            .Where(e => e.UserId == userId)
            .ToListAsync(cancellationToken);
    }
}