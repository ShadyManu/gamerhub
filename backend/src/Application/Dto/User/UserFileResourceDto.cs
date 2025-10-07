namespace Application.Dto.User;

public class UserFileResourceDto
{
    public required Guid Id { get; init; }
    public required Guid UserId { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Url { get; init; }
}