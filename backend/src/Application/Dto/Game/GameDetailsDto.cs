namespace Application.Dto.Game;

public class GameDetailsDto
{
    public required Guid Id { get; init; }
    public required long AppId { get; init; }
    public required string Name { get; init; }
    public required string SmallDescription { get; init; }
    public required string Description { get; init; }
    public required string ImageUrl { get; init; }
    public string? OfficialWebsite { get; init; }
    public required string Developers { get; init; }
    public required string Publishers { get; init; }
    public string? ReleaseDate { get; init; }
    public bool? IsComingSoon { get; init; }
    public int? ActivePlayers { get; set; }
    public int? TotalReviews { get; set; }
    public double? AverageReviews { get; set; }
}