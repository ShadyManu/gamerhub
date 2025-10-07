namespace Application.Dto.Chat;

public class CreateMessageDto
{
    public required Guid SessionId { get; set; }
    public required string MessageText { get; set; }
}