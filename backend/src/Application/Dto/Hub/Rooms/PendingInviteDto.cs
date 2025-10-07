namespace Application.Dto.Hub.Rooms;

public class PendingInviteDto
{
    public required Guid RoomId { get; init; }
    public string? GameImage { get; init; }
    public required string GameName { get; init; }
    public required string InvitedBy { get; init; }
}