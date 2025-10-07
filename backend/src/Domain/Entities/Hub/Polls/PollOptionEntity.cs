using Domain.Entities.Common;

namespace Domain.Entities.Hub.Polls;

public class PollOptionEntity : AuditableEntity
{
    public required Guid PollId { get; init; }
    public required string Option { get; init; }
    public required short Rank { get; init; }
    
    public virtual List<PollAnswerEntity> Answers { get; init; } = [];
}