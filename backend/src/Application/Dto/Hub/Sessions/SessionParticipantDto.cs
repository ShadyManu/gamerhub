using Domain.Enums;

namespace Application.Dto.Hub.Sessions;

public class SessionParticipantDto
{
    public required Guid Id { get; init; }
    public required Guid SessionId { get; init; }
    public required Guid UserId { get; init; }
    public required WillParticipateEnum WillParticipate { get; init; }
    public required RoleEnum Role { get; init; }
    public required string Username { get; init; }
    public string? ProfilePicture { get; init; }
}