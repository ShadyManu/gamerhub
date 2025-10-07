using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Dto.Hub.Rooms;
using Domain.Entities.Hub.Rooms;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories.Hub.Rooms;

public class RoomRepository(ApplicationDbContext context) 
    : BaseRepository<RoomEntity>(context), IRoomRepository
{
    public async Task<bool> IsUserOwnerOfTheRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .Rooms
            .AsQueryable()
            .AnyAsync(x => x.Id == roomId && x.CreatedBy == userId.ToString(), cancellationToken);
    }

    public async Task<List<RoomPreviewDto>> GetMyRoomsAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await context
            .Rooms
            .AsNoTracking()
            .Where(room => room.CreatedBy != null && room.CreatedBy == userId.ToString())
            .Select(room => new RoomPreviewDto
            {
                Id = room.Id,
                Name = room.Name,
                GameName = room.Game!.Name,
                GameImageUrl = room.Game!.ImageUrl,
                NumberOfParticipants = (short)room
                    .Participants
                    .Count(e => e.WillParticipate == WillParticipateEnum.Yes),
                NumberOfActiveSessions = (short)room
                    .Sessions
                    .Count
            })
            .ToListAsync(cancellationToken);
    }
}