using Application.Dto.SteamApi;

namespace Application.Commons.Interfaces.Services;

public interface ISteamService
{
    Task<bool> PopulateDatabase();
    Task<int?> GetNumberOfCurrentPlayersAsync(long appId);
    Task<SteamReviewsDto?> GetReviewsAsync(long appId, string? cursor = null);
    Task<List<App>> GetGamesAsync();
}
