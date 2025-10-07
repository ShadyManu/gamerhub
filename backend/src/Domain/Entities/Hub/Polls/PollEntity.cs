using Domain.Entities.Common;

namespace Domain.Entities.Hub.Polls;

public class PollEntity : AuditableEntity
{
    public required Guid SessionId { get; init; }

    public required string Question { get; init; }
    public virtual List<PollOptionEntity> Options { get; set; } = [];
    
    public required bool CanUsersAddOptions { get; init; }
    public required bool CanUsersVoteMultipleOptions { get; init; }
    
    public DateTime? EndDate { get; init; }
}