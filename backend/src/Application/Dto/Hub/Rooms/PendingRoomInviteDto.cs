namespace Application.Dto.Hub.Rooms;

public class PendingRoomInviteDto
{
    public Guid RoomId { get; init; }
    public string? CreatedBy { get; init; }
    public string GameName { get; init; } = null!;
    public string? GameImageUrl { get; init; }
}