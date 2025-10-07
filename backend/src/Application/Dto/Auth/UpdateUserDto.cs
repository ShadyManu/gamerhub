using Domain.Enums;

namespace Application.Dto.Auth;

public class UpdateUserDto
{
    public required string NewUsername { get; init; }
    public required string NewFirstName { get; init; }
    public required string NewLastName { get; init; }
    public required string OldPassword { get; init; }
    public required string NewPassword { get; init; }
    public required string ConfirmPassword { get; init; }
    public required LanguageEnum Language { get; init; }
}