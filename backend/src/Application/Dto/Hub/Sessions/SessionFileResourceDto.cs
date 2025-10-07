namespace Application.Dto.Hub.Sessions;

public class SessionFileResourceDto
{
    public required Guid Id { get; init; }
    public required Guid SessionId { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public required string Url { get; init; }
}