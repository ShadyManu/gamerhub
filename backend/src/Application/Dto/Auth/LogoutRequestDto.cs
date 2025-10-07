namespace Application.Dto.Auth;

public class LogoutRequestDto
{
    public required string RefreshToken { get; init; }
}