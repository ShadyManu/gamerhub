namespace Application.Dto.Chat;

public class MessageCollectionDto
{
    public required string Id { get; set; }
    public required string SessionId { get; init; }
    public required List<SessionUserDto> Users { get; init; } = [];
    public required List<MessageDto> Messages { get; init; } = [];
}