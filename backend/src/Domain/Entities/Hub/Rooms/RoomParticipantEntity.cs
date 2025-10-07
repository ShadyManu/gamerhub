using Domain.Entities.Common;
using Domain.Entities.User;
using Domain.Enums;

namespace Domain.Entities.Hub.Rooms;

public class RoomParticipantEntity : AuditableEntity
{
    public required Guid RoomId { get; init; }
    public virtual RoomEntity Room { get; init; }
    public required Guid UserId { get; init; }
    public virtual UserEntity User { get; init; }
    public required WillParticipateEnum WillParticipate { get; set; }
    public required RoleEnum Role { get; init; }
}