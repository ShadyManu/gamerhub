using Application.Dto.Hub.Polls;

namespace Application.Dto.Hub.Sessions;

public class SessionDto
{
    public required Guid Id { get; init; }
    public required Guid RoomId { get; init; }
    public required string Name { get; init; }

    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }

    public virtual List<SessionParticipantDto> Participants { get; init; } = [];
    public virtual List<SessionFileResourceDto> FileResources { get; init; } = [];
    public virtual List<PollDto> Polls { get; init; } = [];
}