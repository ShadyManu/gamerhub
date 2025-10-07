using Domain.Entities.Common;

namespace Domain.Entities;

public class GameEntity : AuditableEntity
{
    public required long AppId { get; init; }
    public required string Name { get; set; }
    public required string SmallDescription { get; init; }
    public required string Description { get; init; }
    public required string ImageUrl { get; init; }
    public string? OfficialWebsite { get; init; }
    public required string Developers { get; init; }
    public required string Publishers { get; init; }
    public string? ReleaseDate { get; init; }
    public bool? IsComingSoon { get; init; }
}