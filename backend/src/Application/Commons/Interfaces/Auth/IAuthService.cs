using Application.Commons.Result;
using Application.Dto.Auth;
using Domain.Enums;

namespace Application.Commons.Interfaces.Auth;

public interface IAuthService
{
    Task<Result<LoginApiResponseDto>> LoginAsync(string email, string password);
    Task LogoutAsync(string refreshToken);
    Task<Result<bool>> RegisterAsync(RegisterDto request);
    Task<Result<ServiceAuthResponseDto?>> RefreshTokenAsync(string refreshToken);
    Task<Result<bool>> UpdateUserAsync(
        string newFirstName,
        string newLastName,
        string newUsername,
        string oldPassword,
        string newPassword,
        string confirmPassword,
        LanguageEnum language);
    Task<Result<bool>> DeleteMyUserAsync(string password);
}