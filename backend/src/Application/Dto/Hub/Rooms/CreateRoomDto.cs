namespace Application.Dto.Hub.Rooms;

public class CreateRoomDto
{
    public required Guid GameId { get; init; }
    public required string Name { get; init; }
    public List<string> InvitedUsernames { get; init; } = [];
}