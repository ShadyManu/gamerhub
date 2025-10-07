using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Dto.Hub.Sessions;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Sessions;

public class SessionRepository(ApplicationDbContext context) 
    : BaseRepository<SessionEntity>(context), ISessionRepository
{
    public async Task<SessionEntity?> GetWithRelatedEntitiesNoTrackingAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        return await context.Sessions
            .Include(e => e.Polls)
                .ThenInclude(e => e.Options)
                    .ThenInclude(o => o.Answers)
            .Include(e => e.Participants)
                .ThenInclude(e => e.User)
                    .ThenInclude((e => e.FileResources))
            .Include(e => e.FileResources)
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == sessionId, cancellationToken);
    }

    public async Task<List<SessionPreviewDto>> GetAllActiveSessionPreviewsByRoomIdAsync(Guid roomId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .Sessions
            .AsQueryable()
            .AsNoTracking()
            .Include(e => e.Participants)
            .Where(e => e.RoomId == roomId && e.EndDate >= DateTime.UtcNow)
            .Select(e => new SessionPreviewDto
            {
                Id = e.Id,
                Name = e.Name,
                RoomId = e.RoomId,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                ParticipantCount = (short)e.Participants
                    .Count(p => p.WillParticipate == WillParticipateEnum.Yes),
                WillParticipate = e.Participants
                    .Where(p => p.UserId == userId)
                    .Select(p => p.WillParticipate)
                    .FirstOrDefault(),
                Role = e.Participants
                    .Where(p => p.UserId == userId)
                    .Select(p => p.Role)
                    .FirstOrDefault(),
            })
            .OrderBy(e => e.StartDate)
            .ToListAsync(cancellationToken);
    }

    public IQueryable<SessionEntity> QueryableWithRelatedEntitiesAsNoTracking()
    {
        return Queryable()
            .Include(e => e.Polls)
                .ThenInclude(e => e.Options)
                    .ThenInclude(o => o.Answers)
            .Include(e => e.Participants)
            .Include(e => e.FileResources)
            .AsNoTracking();
    }
}