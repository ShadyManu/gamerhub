namespace Application.Dto.Chat;

public class MessageDto
{
    public required string Username { get; init; }
    public required string MessageText { get; set; }
    public string? PictureUrl { get; set; }
    public required DateTime Timestamp { get; set; }
}