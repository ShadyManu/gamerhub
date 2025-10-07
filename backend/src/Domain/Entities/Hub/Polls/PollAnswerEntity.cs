using Domain.Entities.Common;
using Domain.Entities.User;

namespace Domain.Entities.Hub.Polls;

public class PollAnswerEntity : AuditableEntity
{
    public required Guid PollOptionId { get; init; }
    public required Guid UserId { get; init; }
    public UserEntity User { get; init; }
}