using Domain.Entities.Common;
using Domain.Entities.Hub.Sessions;

namespace Domain.Entities.Hub.Rooms;

public class RoomEntity : AuditableEntity
{
    public required Guid GameId { get; init; }
    public virtual GameEntity? Game { get; init; }
    
    public required string Name { get; set; }
    
    public virtual List<RoomParticipantEntity> Participants { get; init; } = [];
    public virtual List<SessionEntity> Sessions { get; init; } = [];
}