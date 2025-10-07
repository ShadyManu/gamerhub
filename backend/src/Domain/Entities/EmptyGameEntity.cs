using Domain.Entities.Common;

namespace Domain.Entities;

public class EmptyGameEntity : AuditableEntity
{
    public required long AppId { get; init; }
}