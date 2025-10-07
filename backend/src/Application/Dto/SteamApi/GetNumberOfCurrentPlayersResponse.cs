using Newtonsoft.Json;

namespace Application.Dto.SteamApi;

public class GetNumberOfCurrentPlayersResponse
{
    [JsonProperty("player_count")]
    public int? PlayerCount { get; set; }

    [JsonProperty("result")]
    public int? Result { get; set; }
}