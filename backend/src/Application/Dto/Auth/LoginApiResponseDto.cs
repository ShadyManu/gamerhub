using Application.Dto.User;

namespace Application.Dto.Auth;

public class LoginApiResponseDto
{
    public required LoginKeycloakResponseDto Token { get; init; }
    public required UserDto User { get; init; }
}