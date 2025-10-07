namespace Application.Dto.Hub.Polls;

public class PollDto
{
    public required Guid Id { get; init; }
    public required Guid SessionId { get; init; }

    public required string Question { get; init; }
    public virtual List<PollOptionDto> Options { get; init; } = [];
    
    public required bool CanUsersAddOptions { get; init; }
    public required bool CanUsersVoteMultipleOptions { get; init; }
    
    public DateTime? EndDate { get; init; }
}