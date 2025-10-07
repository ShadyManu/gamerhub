namespace Application.Dto.Hub.Rooms;

public class RemoveUsersFromRoomDto
{
    public required Guid RoomId { get; init; }
    public required List<Guid> UserIds { get; init; }
}