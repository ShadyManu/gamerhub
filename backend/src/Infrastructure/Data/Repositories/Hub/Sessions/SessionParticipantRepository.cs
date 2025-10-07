using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Sessions;

public class SessionParticipantRepository(ApplicationDbContext context) 
    : BaseRepository<SessionParticipantEntity>(context), ISessionParticipantRepository
{
    public async Task<bool> IsUserParticipantOfSessionByPollAsync(Guid userId, Guid pollId, CancellationToken cancellationToken)
    {
        var sessionIdQueryable = context
            .Polls
            .AsQueryable()
            .SingleOrDefault(e => e.Id == pollId)?.SessionId;
        return await context
            .SessionParticipants
            .AsQueryable()
            .AsNoTracking()
            .AnyAsync(x => 
                    x.SessionId == sessionIdQueryable
                    && x.UserId == userId
                    && x.WillParticipate == WillParticipateEnum.Yes,
                cancellationToken);
    }

    public async Task<bool> IsUserParticipantOfSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        return await context
            .SessionParticipants
            .AsQueryable()
            .AsNoTracking()
            .AnyAsync(x => 
                    x.SessionId == sessionId
                    && x.UserId == userId
                    && x.WillParticipate == WillParticipateEnum.Yes,
                cancellationToken);
    }

    public async Task<bool> IsUserOwnerOfSessionAndOnlyParticipantAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        return await context
            .SessionParticipants
            .AsQueryable()
            .AsNoTracking()
            .Where(e => 
                e.SessionId == sessionId &&
                e.UserId == userId &&
                e.WillParticipate == WillParticipateEnum.Yes)
            .CountAsync(cancellationToken) == 1;
    }

    public async Task<SessionParticipantEntity?> GetByUserAndSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        return await context
            .SessionParticipants
            .AsQueryable()
            .SingleOrDefaultAsync(e =>
                e.UserId == userId &&
                e.SessionId == sessionId, cancellationToken);
    }
}