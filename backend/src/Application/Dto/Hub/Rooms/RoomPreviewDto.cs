namespace Application.Dto.Hub.Rooms;

public class RoomPreviewDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string GameName { get; init; }
    public required string GameImageUrl { get; init; }
    public required short NumberOfParticipants { get; init; }
    public required short NumberOfActiveSessions { get; init; }
}