using Newtonsoft.Json;

namespace Application.Dto.SteamApi;

public class GetUserInfoResponse
{
    [JsonProperty("players")]
    public List<Player> Players { get; init; }
}

public class Player
{
    [JsonProperty("steamid")]
    public string SteamId { get; init; }

    [JsonProperty("communityvisibilitystate")]
    public int CommunityVisibilityState { get; init; }

    [JsonProperty("profilestate")]
    public int ProfileState { get; init; }

    [JsonProperty("personaname")]
    public string PersonaName { get; init; }

    [JsonProperty("commentpermission")]
    public int CommentPermission { get; init; }

    [JsonProperty("profileurl")]
    public string ProfileUrl { get; init; }

    [JsonProperty("avatar")]
    public string Avatar { get; init; }

    [JsonProperty("avatarmedium")]
    public string AvatarMedium { get; init; }

    [JsonProperty("avatarfull")]
    public string AvatarFull { get; init; }

    [JsonProperty("avatarhash")]
    public string AvatarHash { get; init; }

    [JsonProperty("personastate")]
    public int PersonaState { get; init; }

    [JsonProperty("realname")]
    public string RealName { get; init; }

    [JsonProperty("primaryclanid")]
    public string PrimaryClanId { get; init; }

    [JsonProperty("timecreated")]
    public long TimeCreated { get; init; }

    [JsonProperty("personastateflags")]
    public int PersonaStateFlags { get; init; }
}