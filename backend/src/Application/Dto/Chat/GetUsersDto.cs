namespace Application.Dto.Chat;

public class GetUsersDto
{
    public required Guid SessionId { get; init; }
    public required List<string> Usernames { get; init; }
}