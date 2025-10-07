using Newtonsoft.Json;

namespace Application.Dto.Auth;

public class LoginKeycloakResponseDto
{
    [JsonProperty("access_token")]
    public required string AccessToken { get; set; }
    
    [JsonProperty("expires_in")]
    public required int ExpiresIn { get; set; }
    
    [JsonProperty("refresh_expires_in")]
    public required int RefreshExpiresIn { get; set; }
    
    [JsonProperty("refresh_token")]
    public required string RefreshToken { get; set; }
    
    [JsonProperty("token_type")]
    public required string TokenType { get; set; }
    
    [JsonProperty("not-before-policy")]
    public required int NotBeforePolicy { get; set; }
    
    [JsonProperty("session_state")]
    public required string SessionState { get; set; }
    
    [JsonProperty("scope")]
    public required string Scope { get; set; }
}
