namespace Application.Dto.Hub.Rooms;

public class EditRoomDto
{
    public required Guid RoomId { get; init; }
    public required string RoomName { get; init; }
    public required List<string> UsersToAdd { get; init; }
    public required List<string> UsersToRemove { get; init; }
}