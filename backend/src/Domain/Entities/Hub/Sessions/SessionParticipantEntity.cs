using Domain.Entities.Common;
using Domain.Entities.User;
using Domain.Enums;

namespace Domain.Entities.Hub.Sessions;

public class SessionParticipantEntity : AuditableEntity
{
    public required Guid SessionId { get; init; }
    public required Guid UserId { get; init; }
    public UserEntity User { get; init; }
    public required WillParticipateEnum WillParticipate { get; set; }
    public required RoleEnum Role { get; init; }
}