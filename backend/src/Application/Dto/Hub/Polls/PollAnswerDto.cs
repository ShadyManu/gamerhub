namespace Application.Dto.Hub.Polls;

public class PollAnswerDto
{
    public required Guid Id { get; init; }
    public required Guid PollOptionId { get; init; }
    public required string Username { get; init; }
    public string? ProfilePicture { get; init; }
}