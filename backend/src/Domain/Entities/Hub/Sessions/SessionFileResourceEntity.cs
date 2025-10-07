using Domain.Entities.Common;

namespace Domain.Entities.Hub.Sessions;

public class SessionFileResourceEntity : AuditableEntity
{
    public required Guid SessionId { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Url { get; init; }
}