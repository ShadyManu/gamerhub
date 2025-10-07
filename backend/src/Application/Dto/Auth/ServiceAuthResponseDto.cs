using Newtonsoft.Json;

namespace Application.Dto.Auth;

public class ServiceAuthResponseDto
{
    [JsonProperty("access_token")]
    public required string AccessToken { get; set; }

    [JsonProperty("expires_in")]
    public required int ExpiresIn { get; set; }

    [JsonProperty("refresh_expires_in")]
    public int? RefreshExpiresIn { get; set; }

    [JsonProperty("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonProperty("token_type")]
    public required string TokenType { get; set; }

    [JsonProperty("not-before-policy")]
    public int? NotBeforePolicy { get; set; }

    [JsonProperty("session_state")]
    public string? SessionState { get; set; }

    [JsonProperty("scope")]
    public string? Scope { get; set; }
}
