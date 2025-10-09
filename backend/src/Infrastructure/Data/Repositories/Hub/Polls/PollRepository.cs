using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Domain.Entities.Hub.Polls;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Polls;

public class PollRepository(ApplicationDbContext context) 
    : BaseRepository<PollEntity>(context), IPollRepository
{
    public async Task<PollEntity?> GetByIdAsNoTrackingWithRelatedEntitiesAsync(Guid id, CancellationToken ct)
    {
        return await context
            .Polls
            .AsQueryable()
            .AsNoTracking()
            .Include(e => e.Options)
            .ThenInclude(e => e.Answers)
            .ThenInclude(e => e.User)
            .ThenInclude(e => e.FileResources)
            .Where(e => e.Id == id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<List<PollEntity>> GetAllExpiredPollsAsync()
    {
        return await context
            .Polls
            .AsQueryable()
            .Where(e => e.EndDate < DateTime.Now)
            .ToListAsync();
    }
}