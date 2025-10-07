using Domain.Entities.Common;

namespace Domain.Entities;

public class FeedbackEntity : AuditableEntity
{
    public required string Username { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
}