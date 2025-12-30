using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Dto.Auth;
using Application.Dto.User;
using Domain.Entities.User;
using Domain.Enums;
using Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;

namespace Infrastructure.Identity;

public partial class KeycloakService : IAuthService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly IUserRepository _userRepository;
    private readonly IUser _user;
    private readonly ILogger<KeycloakService> _logger;

    private readonly string _tokenEndpoint;
    private readonly string _publicClientId;
    private readonly string _privateClientId;
    private readonly string _clientSecret;
    
    private const string Realm = "gamer-hub";

    private readonly string _refreshTokenUrl;
    private readonly string _serviceTokenUrl;
    private readonly string _logoutUrl;
    private readonly string _userEndpoint;
        
    public KeycloakService(HttpClient http, IConfiguration configuration, IMemoryCache cache, IUserRepository userRepository, IUser user, ILogger<KeycloakService> logger)
    {
        _http = http;
        _cache = cache;
        _userRepository = userRepository;
        _user = user;
        _logger = logger;

        var keycloakBaseUrl = configuration["Keycloak:BaseUrl"]!;
        
        _tokenEndpoint = configuration["Keycloak:TokenEndpoint"]!;
        _publicClientId = configuration["Keycloak:PublicClientId"]!;
        _privateClientId = configuration["Keycloak:PrivateClientId"]!;
        _clientSecret = configuration["Keycloak:ClientSecret"]!;
        
        _refreshTokenUrl = $"{keycloakBaseUrl}/realms/{Realm}/protocol/openid-connect/token";
        _serviceTokenUrl = $"{keycloakBaseUrl}/realms/{Realm}/protocol/openid-connect/token";
        _logoutUrl = $"{keycloakBaseUrl}/realms/{Realm}/protocol/openid-connect/revoke";
        
        _userEndpoint = $"{keycloakBaseUrl}/admin/realms/{Realm}/users";
    }

    public async Task<Result<LoginApiResponseDto>> LoginAsync(string identifier, string password)
    {
        if (identifier.Length is < DbConstraint.MinUsernameLength or > DbConstraint.MaxEmailLength || 
            password.Length is < DbConstraint.MinPasswordLength or > DbConstraint.MaxPasswordLength || 
            !PasswordRegex().IsMatch(password))
        {
            return Result<LoginApiResponseDto>.Failure(ErrorMessage.InvalidUserInputs);
        }
        
        var user = await _userRepository
            .Queryable()
            .Include(e => e.FileResources)
            .SingleOrDefaultAsync(u => u.Email == identifier || u.Username == identifier);
        if (user is null)
        {
            return Result<LoginApiResponseDto>.Failure(ErrorMessage.InvalidCredentials);
        }
        
        var formContent = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("client_id", _publicClientId),
            new KeyValuePair<string, string>("grant_type", "password"),
            new KeyValuePair<string, string>("username", user.Email),
            new KeyValuePair<string, string>("password", password)
        ]);

        var response = await _http.PostAsync(_tokenEndpoint, formContent);
        if (!response.IsSuccessStatusCode)  
        {
            return Result<LoginApiResponseDto>.Failure(ErrorMessage.InvalidCredentials);
        }
            
        var responseString = await response.Content.ReadAsStringAsync();
        var keycloakResponse = JsonConvert.DeserializeObject<LoginKeycloakResponseDto>(responseString);
        if (keycloakResponse is null)
        {
            return Result<LoginApiResponseDto>.Failure(ErrorMessage.IdentityError);
        }
        
        UserDto userDto = new()
        {
            Email = user.Email,
            EmailVerified = user.EmailVerified,
            Username = user.Username,
            FirstName = user.FirstName,
            LastName = user.LastName,
            AppLanguage = user.AppLanguage,
            ProfilePicture = user.FileResources.FirstOrDefault()?.Url ?? null
        };
        
        LoginApiResponseDto loginResponse = new()
        {
            Token = keycloakResponse,
            User = userDto
        };
        
        return Result<LoginApiResponseDto>.Success(loginResponse);
    }
    
    public async Task LogoutAsync(string refreshToken)
    {
        var formContent = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("client_id", _publicClientId),
            new KeyValuePair<string, string>("token", refreshToken),
            new KeyValuePair<string, string>("token_type_hint", "refresh_token")
        ]);

        await _http.PostAsync(_logoutUrl, formContent);
    }
    
    public async Task<Result<bool>> RegisterAsync(RegisterDto request)
    {
        var areInputsValid = 
            ValidateUserInputs(request.Email, request.UserName, request.FirstName, request.LastName, request.Password, LanguageEnum.EN_EN);
        if (areInputsValid is false)
        {
            return Result<bool>.Failure(ErrorMessage.InvalidUserInputs);
        }
        
        var userIdParsed = string.Empty;
        try
        {
            // 1. Obtain the admin token using the configured service account
            var serviceToken = await RetrieveAndCachePrivateServiceTokenAsync();
            if (serviceToken  is null)
            {
                return Result<bool>.Failure(ErrorMessage.IdentityError);
            }
            
            // 2. Create the user using the Admin REST Keycloak API
            var userRequest = new
            {
                username = request.UserName,
                email = request.Email,
                firstName = request.FirstName,
                lastName = request.LastName,
                enabled = true,
                emailVerified = false,
                credentials = new[]
                {
                    new 
                    { 
                        type = "password", 
                        value = request.Password, 
                        temporary = false 
                    }
                }
            };
            
            var userContent = 
                new StringContent(JsonConvert.SerializeObject(userRequest), Encoding.UTF8, "application/json");
            var createUserResponse = await _http.PostAsync(_userEndpoint, userContent);
            
            if (createUserResponse is not { IsSuccessStatusCode: true, StatusCode: HttpStatusCode.Created })
            {
                
                var errorContent = await createUserResponse.Content.ReadAsStringAsync();
                
                // Case when user with this email already exists
                if (createUserResponse.StatusCode == HttpStatusCode.Conflict || 
                    errorContent.Contains("user exists"))
                {
                    return Result<bool>.Failure(ErrorMessage.UsernameOrEmailAlreadyExists);
                }
                
                return Result<bool>.Failure(ErrorMessage.IdentityError);
            }
            
            var locationHeader = createUserResponse.Headers.Location?.ToString();
            if (locationHeader is null)
            {
                await DeleteUserIfExists(request.Email, null);
                return Result<bool>.Failure(ErrorMessage.CreationFailed);
            }
            var userId = MyRegex().Match(locationHeader).Value;
            var tryParseUserToGuid = Guid.TryParse(userId, out var userIdGuid);
            if (tryParseUserToGuid is false)
            {
                await DeleteUserIfExists(request.Email, null);
                return Result<bool>.Failure(ErrorMessage.CreationFailed);
            }
            userIdParsed = userIdGuid.ToString();
            UserEntity user = new()
            {
                Id = userIdGuid,
                Username = request.UserName,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                EmailVerified = false,
                AppLanguage = LanguageEnum.EN_EN,
                Created = DateTimeOffset.UtcNow,
                LastModified = DateTimeOffset.UtcNow,
                CreatedBy = "KeycloakService",
                LastModifiedBy = "KeycloakService"
            };
            var result = await _userRepository.AddAsync(user);
            if (result != 1)
            {
                await DeleteUserIfExists(request.Email, userIdParsed);
                return Result<bool>.Failure(ErrorMessage.CreationFailed);
            }
            
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating user in Keycloak");
            await DeleteUserIfExists(request.Email, userIdParsed);
            return Result<bool>.Failure(ErrorMessage.CreationFailed);
        }
    }

    public async Task<Result<bool>> UpdateUserAsync(string newFirstName, string newLastName, string newUsername, string oldPassword,
        string newPassword, string confirmPassword, LanguageEnum language)
    {
        var user = await _userRepository.GetByIdAsync(_user.Id);
        if (user is null)
        {
            return Result<bool>.Failure(ErrorMessage.InvalidUser);
        }
        
        var password = newPassword.IsNullOrEmpty() ? oldPassword : newPassword;
        var areInputsValid = 
            ValidateUserInputs(user.Email, newUsername, newFirstName, newLastName, password, language);
        if (areInputsValid is false)
        {
            return Result<bool>.Failure(ErrorMessage.InvalidUserInputs);
        }
        
        if (newPassword != string.Empty && newPassword != confirmPassword)
        {
            return Result<bool>.Failure(ErrorMessage.PasswordsDoNotMatch);
        }
        
        var checkAuthenticity = await CheckAuthenticityAsync(user.Email, oldPassword);
        if (checkAuthenticity is false)
        {
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Change Username and Password of keycloak user
        var serviceToken = await RetrieveAndCachePrivateServiceTokenAsync();
        if (serviceToken is null)
        {
            return Result<bool>.Failure(ErrorMessage.IdentityError);
        }
        
        var res = await UpdateKeycloakUserAsync(_user.Id, user.Username, newUsername, newPassword, newFirstName, newLastName);
        if (res is false)
        {
            return Result<bool>.Failure(ErrorMessage.IdentityError);
        } 
        
        // Update App User
        user.FirstName = newFirstName;
        user.LastName = newLastName;
        user.Username = newUsername;
        user.AppLanguage = language;

        var saveResult = await _userRepository.SaveChangesAsync();
        return Result<bool>.Success(saveResult == 1);
    }

    public async Task<Result<bool>> DeleteMyUserAsync(string password)
    {
        var userId = _user.Id;
        var user = await _userRepository.GetByIdAsync(userId);
        if (user is null)
        {
            return Result<bool>.Failure(ErrorMessage.InvalidUser);
        }
        
        var checkAuthenticity = await CheckAuthenticityAsync(user.Email, password);
        if (checkAuthenticity is false)
        {
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }

        var serviceToken = await RetrieveAndCachePrivateServiceTokenAsync();
        if (serviceToken is null)
        {
            return Result<bool>.Failure(ErrorMessage.IdentityError);
        }
        
        var deleteUserFromKeycloak = await DeleteUserIfExists(user.Email, userId.ToString());
        if (deleteUserFromKeycloak is false)
        {
            return Result<bool>.Failure(ErrorMessage.IdentityError);
        }
        
        var deleteUserFromApplication = await _userRepository.DeleteAsync(user.Id);
        return Result<bool>.Success(deleteUserFromApplication == 1);
    }

    public async Task<Result<ServiceAuthResponseDto?>> RefreshTokenAsync(string refreshToken)
    {
        var refreshTokenRequest = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("client_id", _publicClientId),
            new KeyValuePair<string, string>("grant_type", "refresh_token"),
            new KeyValuePair<string, string>("refresh_token", refreshToken)
        ]);

        var refreshTokenResponse = await _http.PostAsync(_refreshTokenUrl, refreshTokenRequest);
        if (!refreshTokenResponse.IsSuccessStatusCode)
        {
            return Result<ServiceAuthResponseDto?>.Failure(ErrorMessage.UnauthorizedAction);
        }

        var responseString = await refreshTokenResponse.Content.ReadAsStringAsync();
        var responseResult = JsonConvert.DeserializeObject<ServiceAuthResponseDto>(responseString);
        return Result<ServiceAuthResponseDto?>.Success(responseResult);
    }
    
    #region Private Methods

    private static bool ValidateUserInputs(string email, string username, string firstName, string lastName, string password, LanguageEnum language)
    {
        var checkFirstName = firstName.Length is < DbConstraint.MinFirstNameLength or > DbConstraint.MaxFirstNameLength;
        if (checkFirstName) return false;
        
        var checkLastName = lastName.Length is < DbConstraint.MinLastNameLength or > DbConstraint.MaxLastNameLength;
        if (checkLastName) return false;
        
        var checkUsername = username.Length is < DbConstraint.MinUsernameLength or > DbConstraint.MaxUsernameLength || username.Contains(' ');
        if (checkUsername) return false;
        
        var checkPassword = password.Length is < DbConstraint.MinPasswordLength or > DbConstraint.MaxPasswordLength || !PasswordRegex().IsMatch(password);
        if (checkPassword) return false;
        
        if (email.Length is < DbConstraint.MinEmailLength or > DbConstraint.MaxEmailLength) return false;
        
        var checkEmail = new EmailAddressAttribute().IsValid(email);
        if (checkEmail is false) return false;
        
        var checkLanguage = Enum.IsDefined(typeof(LanguageEnum), language);
        if (checkLanguage is false) return false;

        return true;
    }

    private async Task<bool> CheckAuthenticityAsync(string email, string password)
    {    
        var formContent = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("client_id", _publicClientId),
            new KeyValuePair<string, string>("grant_type", "password"),
            new KeyValuePair<string, string>("username", email),
            new KeyValuePair<string, string>("password", password)
        });

        var response = await _http.PostAsync(_tokenEndpoint, formContent);
        return response.IsSuccessStatusCode;
    }
    
    private async Task<ServiceAuthResponseDto?> RetrieveAndCachePrivateServiceTokenAsync()
    {
        if (_cache.TryGetValue("serviceToken", out ServiceAuthResponseDto? token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
            return token;
        }
        
        var serviceTokenRequest = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("client_id", _privateClientId),
            new KeyValuePair<string, string>("client_secret", _clientSecret),
            new KeyValuePair<string, string>("grant_type", "client_credentials")
        ]);
        
        var serviceTokenResponse = await _http.PostAsync(_serviceTokenUrl, serviceTokenRequest);
            
        var responseString = await serviceTokenResponse.Content.ReadAsStringAsync();
        var serviceToken = JsonConvert.DeserializeObject<ServiceAuthResponseDto>(responseString);
        if (serviceToken?.AccessToken is null)
        {
            return null;
        }
        
        _cache.Set("serviceToken", serviceToken, TimeSpan.FromSeconds(serviceToken.ExpiresIn));
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", serviceToken.AccessToken);
        return serviceToken;
    }
    
    private async Task<bool> DeleteUserIfExists(string email, string? userId)
    {
        var userIdToDelete = userId;
        
        // If user ID is not provided, search for the user by email
        if (string.IsNullOrEmpty(userId))
        {
            var searchUserResponse = await _http.GetAsync($"{_userEndpoint}?email={email}");
            if (!searchUserResponse.IsSuccessStatusCode)
            {
                return false;
            }

            var users = JsonConvert.DeserializeObject<List<UserModel>>(await searchUserResponse.Content.ReadAsStringAsync());
            var user = users?.FirstOrDefault();
            if (user == null)
            {
                return false;
            }

            userIdToDelete = user.Id;
        }

        var response = await _http.DeleteAsync($"{_userEndpoint}/{userIdToDelete}");
        return response.IsSuccessStatusCode;
    }
    
    private async Task<bool> UpdateKeycloakUserAsync(
        Guid userId,
        string oldUsername,
        string newUsername,
        string newPassword,
        string firstName,
        string lastName)
    {
        try
        {
            // Update username in Keycloak if its different
            if (!oldUsername.Equals(newUsername))
            {
                var updateUserRequest = new
                {
                    username = newUsername,
                    firstName,
                    lastName
                };
                var usernameContent = new StringContent(JsonConvert.SerializeObject(updateUserRequest), Encoding.UTF8, "application/json");
                var updateUsernameResponse = await _http.PutAsync($"{_userEndpoint}/{userId}", usernameContent);
                if (!updateUsernameResponse.IsSuccessStatusCode)
                {
                    return false;
                }
            }
            
            if (newPassword.IsNullOrEmpty())
            {
                return true;
            } 

            // Update password in Keycloak
            var updatePasswordRequest = new
            {
                type = "password",
                value = newPassword,
                temporary = false
            };

            var passwordContent = new StringContent(JsonConvert.SerializeObject(updatePasswordRequest), Encoding.UTF8, "application/json");
            var updatePasswordResponse = await _http.PutAsync($"{_userEndpoint}/{userId}/reset-password", passwordContent);
            
            return updatePasswordResponse.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user in Keycloak");
            return false;
        }
    }

    #endregion
    
    [GeneratedRegex(@"[^/]+$")]
    private static partial Regex MyRegex();
    
    // Password must contain at least one digit, one lowecase, one uppercase and one special character
    [GeneratedRegex(@"^(?=.*\d)(?=.*[a-zA-Z])(?=.*[\W_]).+$")]
    private static partial Regex PasswordRegex();
}