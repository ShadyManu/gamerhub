using Domain.Enums;

namespace Application.Dto.User;

public class UserDto
{
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required bool EmailVerified { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required LanguageEnum AppLanguage { get; init; }
    public string? ProfilePicture { get; init; }
}