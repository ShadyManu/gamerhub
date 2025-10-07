namespace Application.Dto.Hub.Sessions;

public class CreateSessionDto
{
    public required Guid RoomId { get; init; }
    public required string Name { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}