namespace Application.Dto.Hub.Polls;

public class CreatePollDto
{
    public required Guid SessionId { get; init; }
    public required string Question { get; init; }
    public required bool CanUsersVoteMultipleOptions { get; init; }
    public required short DurationInHours { get; init; }
    public required List<string> Options { get; init; } = [];
}