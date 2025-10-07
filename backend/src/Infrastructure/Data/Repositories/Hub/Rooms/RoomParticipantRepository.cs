using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Dto.Hub.Rooms;
using Domain.Entities.Hub.Rooms;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Rooms;

public class RoomParticipantRepository(ApplicationDbContext context) 
    : BaseRepository<RoomParticipantEntity>(context), IRoomParticipantRepository
{
    public async Task<bool> IsUserOwnerOfTheRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .AnyAsync(x => 
                    x.RoomId == roomId 
                    && x.UserId == userId 
                    && x.WillParticipate == WillParticipateEnum.Yes
                    && x.Role == RoleEnum.Host
                , cancellationToken);
    }

    public async Task<bool> IsUserMemberOfTheRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .AnyAsync(x => 
                    x.RoomId == roomId 
                    && x.UserId == userId 
                    && x.WillParticipate == WillParticipateEnum.Yes, 
                cancellationToken);
    }

    public async Task<List<Guid>> GetExistingUserIdsOfRoomAsync(Guid roomId, List<Guid> userIds, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .AsNoTracking()
            .Where(x => 
                x.RoomId == roomId 
                && userIds.Contains(x.UserId) 
                && x.WillParticipate != WillParticipateEnum.No)
            .Select(x => x.UserId)
            .ToListAsync(cancellationToken);
    }

    public async Task<RoomParticipantEntity?> GetRoomParticipantIfAllowedAsync(Guid roomId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .FirstOrDefaultAsync(e =>
                    e.RoomId == roomId
                    && e.UserId == userId
                    && e.WillParticipate != WillParticipateEnum.No
                    && e.Role != RoleEnum.Host,
                cancellationToken);
    }
    
    public async Task<List<RoomPreviewDto>> GetJoinedRoomPreviewsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        return await context
            .RoomParticipants
            .AsNoTracking()
            .Where(rp => 
                rp.UserId == userId &&
                rp.WillParticipate == WillParticipateEnum.Yes &&
                rp.Role != RoleEnum.Host)
            .Join(
                context.Rooms.AsNoTracking(),
                rp => rp.RoomId,
                r => r.Id,
                (rp, room) => new RoomPreviewDto
                {
                    Id = room.Id,
                    Name = room.Name,
                    GameName = room.Game!.Name,
                    GameImageUrl = room.Game!.ImageUrl,
                    NumberOfParticipants = (short)room.Participants
                        .Count(p => p.WillParticipate == WillParticipateEnum.Yes),
                    NumberOfActiveSessions = (short)room.Sessions
                        .Count(s => s.StartDate > now)
                })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> HasUserAlreadyCreatedRoomAsync(Guid gameId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .AnyAsync(e => 
                    e.UserId == userId 
                    && e.Room.GameId == gameId
                    && e.Role == RoleEnum.Host
                , cancellationToken);
    }

    public async Task<List<PendingRoomInviteDto>> GetPendingRoomInviteAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .AsNoTracking()
            .Where(e => e.UserId == userId && e.WillParticipate == WillParticipateEnum.Pending)
            .Join(context.Rooms.AsQueryable(), 
                e => e.RoomId, 
                r => r.Id, 
                (e, r) => new { roomParticipant = e, room = r })
            .Join(context.Games.AsQueryable(), 
                er => er.room.GameId, 
                g => g.Id, 
                (er, g) => new
                {
                    RoomId = er.room.Id,
                    er.roomParticipant.CreatedBy,
                    GameName = g.Name,
                    GameImageUrl = g.ImageUrl
                })
            .Select(x => new PendingRoomInviteDto
            {
                RoomId = x.RoomId,
                CreatedBy = x.CreatedBy,
                GameName = x.GameName,
                GameImageUrl = x.GameImageUrl
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<List<RoomParticipantDto>> GetRoomParticipantsByRoomIdAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await context
            .RoomParticipants
            .AsQueryable()
            .AsNoTracking()
            .Where(e => e.RoomId == roomId && e.Role != RoleEnum.Host)
            .Select(e => new RoomParticipantDto
            {
                Id = e.Id,
                Username = e.User.Username,
                WillParticipate = e.WillParticipate,
                Role = e.Role,
                ProfilePicture = null
            })
            .ToListAsync(cancellationToken);
    }
}