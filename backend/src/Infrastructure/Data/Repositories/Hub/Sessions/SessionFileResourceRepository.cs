using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Domain.Entities.Hub.Sessions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Sessions;

public class SessionFileResourceRepository(ApplicationDbContext context) 
    : BaseRepository<SessionFileResourceEntity>(context), ISessionFileResourceRepository
{
    public async Task<SessionFileResourceEntity?> GetSessionFileResourceIfOwnerAsync(Guid userId, Guid sessionId, Guid sessionFileResourceId,
        CancellationToken cancellationToken)
    {
        return await context
            .SessionFileResources
            .AsQueryable()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => 
                x.SessionId == sessionId && 
                x.Id == sessionFileResourceId && 
                x.CreatedBy == userId.ToString(), cancellationToken);
    }
}