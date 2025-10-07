namespace Application.Dto.Auth;

public class LoginDto
{
    public required string Identifier { get; init; }
    public required string Password { get; init; }
}