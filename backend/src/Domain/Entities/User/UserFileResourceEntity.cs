using Domain.Entities.Common;

namespace Domain.Entities.User;

public class UserFileResourceEntity : AuditableEntity
{
    public required Guid UserId { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Url { get; init; }
}