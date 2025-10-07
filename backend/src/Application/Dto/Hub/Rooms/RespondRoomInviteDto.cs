using Domain.Enums;

namespace Application.Dto.Hub.Rooms;

public class RespondRoomInviteDto
{
    public required Guid RoomId { get; init; }
    public required WillParticipateEnum Action { get; init; }
}