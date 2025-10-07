namespace Application.Dto.Hub.Polls;

public class AnswerPollDto
{
    public required Guid PollId { get; init; }
    public required List<Guid> PollOptionIds { get; init; }
}