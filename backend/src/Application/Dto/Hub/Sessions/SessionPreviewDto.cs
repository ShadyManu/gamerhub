using Domain.Enums;

namespace Application.Dto.Hub.Sessions;

public class SessionPreviewDto
{
    public required Guid Id { get; init; }
    public required Guid RoomId { get; init; }
    public required string Name { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public required short ParticipantCount { get; set; }
    public required WillParticipateEnum WillParticipate { get; set; }
    public required RoleEnum Role { get; set; }
}