namespace Application.Dto.Hub.Polls;

public class PollOptionDto
{
    public required Guid Id { get; init; }
    public required Guid PollId { get; init; }
    public required string Option { get; init; }
    public required short Rank { get; init; }
    public required List<PollAnswerDto> Answers { get; init; }
}