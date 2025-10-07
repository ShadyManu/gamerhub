using Domain.Enums;

namespace Application.Dto.Hub.Rooms;

public class RoomParticipantDto
{
    public required Guid Id { get; init; }
    public required string Username { get; init; }
    public string? ProfilePicture { get; init; }
    public required WillParticipateEnum WillParticipate { get; init; }
    public required RoleEnum Role { get; init; }
}