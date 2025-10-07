namespace Domain.Collections;

public class Message
{
    public required string UserId { get; init; }
    public required string MessageText { get; init; }
    public string? PictureUrl { get; init; }
    public required DateTime Timestamp { get; init; }
}