using Domain.Entities.Common;
using Domain.Entities.Hub.Polls;

namespace Domain.Entities.Hub.Sessions;

public class SessionEntity : AuditableEntity
{
    public required Guid RoomId { get; init; }
    public required string Name { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }

    public virtual List<SessionParticipantEntity> Participants { get; init; } = [];
    public virtual List<SessionFileResourceEntity> FileResources { get; set; } = [];
    public virtual List<PollEntity> Polls { get; init; } = [];
}