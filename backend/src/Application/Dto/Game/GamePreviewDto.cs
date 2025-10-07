namespace Application.Dto.Game;

public class GamePreviewDto
{
    public required Guid Id { get; init; }
    public required long AppId { get; init; }
    public required string Name { get; init; }
    public required string SmallDescription { get; init; }
    public required string ImageUrl { get; init; }
}