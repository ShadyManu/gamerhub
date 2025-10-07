using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Linq;
using Application.Commons.Constants;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Services;
using Application.Dto.SteamApi;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Application.Services;

public partial class SteamService : ISteamService
{
    private readonly HttpClient _client;
    private readonly IGameRepository _gameRepository;
    private readonly IEmptyGameRepository _emptyGameRepository;
    private readonly ILogger<SteamService> _logger;
    
    private const string ApiUrl = "https://api.steampowered.com";
    private const string StoreUrl = "https://store.steampowered.com";
    private const string SteamUrl = "https://steamcommunity.com";
    
    private const string Filter = "all";
    private const string Language = "all";
    private const string EnglishLanguage = "english";
    private const string ReviewType = "all";
    private const string PurchaseType = "all";

    public SteamService(HttpClient client, IGameRepository gameRepository, IEmptyGameRepository emptyGameRepository, ILogger<SteamService> logger)
    {
        _client = client;
        _gameRepository = gameRepository;
        _emptyGameRepository = emptyGameRepository;
        _logger = logger;
    }
    
    public async Task<bool> PopulateDatabase()
    {
        var appList = await GetGamesAsync();
        _logger.LogInformation("COUNT OF DISTINCT STEAM TOTAL GAMES: {Count}", appList.Select(g => g.AppId).Distinct().Count());
        
        var distinctAppList = appList
            .GroupBy(g => g.AppId)
            .Select(g => g.First())
            .ToList();


        var gamesAlreadyInDatabase = await _gameRepository
            .Queryable()
            .Select(e => e.AppId)
            .ToListAsync();
        _logger.LogInformation("COUNT OF GAMES ALREADY IN DATABASE: {Count}", gamesAlreadyInDatabase.Count);
        
        var emptyGames = await _emptyGameRepository
            .Queryable()
            .Select(e => e.AppId)
            .ToListAsync();
        _logger.LogInformation("COUNT OF EMPTY GAMES IN DATABASE: {Count}", emptyGames.Count);
        
        var gamesAlreadyInDatabaseSet = new HashSet<long>(gamesAlreadyInDatabase);
        var emptyGamesSet = new HashSet<long>(emptyGames);

        var gamesToAdd = distinctAppList
            .Where(game => !gamesAlreadyInDatabaseSet.Contains(game.AppId))
            .Where(game => !emptyGamesSet.Contains(game.AppId))
            .ToList();
        _logger.LogInformation("COUNT OF GAMES LEFT TO ADD: {Count}", gamesToAdd.Count);

        try
        {
            const int perCallDelayMs = 1000;
            const int maxRetries = 5;

            foreach (var app in gamesToAdd)
            {
                await Task.Delay(perCallDelayMs).ConfigureAwait(false);

                var attempt = 0;
                var backoff = TimeSpan.FromMilliseconds(500);

                while (true)
                {
                    try
                    {
                        var gameEntity = await GetAppDetails(app.AppId);

                        if (gameEntity is null)
                        {
                            var fakeGameEntity = new EmptyGameEntity { AppId = app.AppId };
                            await _emptyGameRepository.AddAsync(fakeGameEntity);
                        }
                        else
                        {
                            gameEntity.Name = MyRegex().Replace(gameEntity.Name, " ").Trim();
                            if (gameEntity.Name.Length > DbConstraint.MaxGameNameLength)
                            {
                                gameEntity.Name = gameEntity.Name[..DbConstraint.MaxGameNameLength];
                            }
                            
                            await _gameRepository.AddAsync(gameEntity);
                        }

                        break;
                    }
                    catch (HttpRequestException ex) when (attempt < maxRetries && IsTransient(ex))
                    {
                        attempt++;
                        await Task.Delay(Jitter(backoff)).ConfigureAwait(false);
                        backoff = TimeSpan.FromMilliseconds(Math.Min(backoff.TotalMilliseconds * 2, 8000));
                        continue;
                    }
                    catch (TaskCanceledException) when (attempt < maxRetries)
                    {
                        attempt++;
                        await Task.Delay(Jitter(backoff)).ConfigureAwait(false);
                        backoff = TimeSpan.FromMilliseconds(Math.Min(backoff.TotalMilliseconds * 2, 8000));
                        continue;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("Error for appId {AppId}: {ErrorMessage} \n {InnerException}", app.AppId, ex.Message, ex.InnerException);
                        break;
                    }
                }
            }

            return true;

            static bool IsTransient(HttpRequestException ex)
                => ex.StatusCode is >= System.Net.HttpStatusCode.InternalServerError or (System.Net.HttpStatusCode)429; // Too Many Requests

            static TimeSpan Jitter(TimeSpan baseDelay)
            {
                var rnd = Random.Shared.NextDouble(); // 0..1
                var ms = baseDelay.TotalMilliseconds;
                var jittered = ms * (0.7 + 0.6 * rnd); // +/-30%
                return TimeSpan.FromMilliseconds(jittered);
            }
        }
        catch (Exception e)
        {
            await Task.Delay(300000).ConfigureAwait(false);
            _logger.LogError(e, "Error while populating database");
            await PopulateDatabase();
            return true;
        }
    }

    public async Task<int?> GetNumberOfCurrentPlayersAsync(long appId)
    {
        try
        {
            var response =
                await _client.GetFromJsonAsync<JsonDocument>($"{ApiUrl}/ISteamUserStats/GetNumberOfCurrentPlayers/v1?appid={appId}");
            if (response is null || response.RootElement.TryGetProperty("error", out _))
            {
                return null;
            }
        
            var root = response.RootElement;
            if (!root.TryGetProperty("response", out var result) || !result.TryGetProperty("player_count", out var _))
            {
                return null;
            }
            
            var jsonResult = result.GetRawText();
            var data = JsonConvert.DeserializeObject<GetNumberOfCurrentPlayersResponse>(jsonResult);

            return data?.PlayerCount;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<List<App>> GetGamesAsync()
    {
        var applist = await _client.GetFromJsonAsync<GetAppListResponse>($"{ApiUrl}/ISteamApps/GetAppList/v2/");
        if (applist is null || applist.Applist.Apps.Count == 0)
        {
            return [];
        }
        
        return applist.Applist.Apps;
    }

    public async Task<SteamReviewsDto?> GetReviewsAsync(long appId, string? cursor = null)
    {
        var language = cursor == null ? Language : EnglishLanguage;
        var url = 
            $"{StoreUrl}/appreviews/{appId}?filter={Filter}&language={language}&review_type={ReviewType}&purchase_type={PurchaseType}&json=1";
        if (cursor is not null) url += $"&cursor={HttpUtility.UrlEncode(cursor)}";
        if (language == EnglishLanguage) url += "&num_per_page=5";
        
        try
        {
            var jsonString = await _client.GetStringAsync(url);
            if (string.IsNullOrEmpty(jsonString))
            {
                return null;
            }
            var response = JsonConvert.DeserializeObject<GetSteamReviews>(jsonString);
            if (response is null || response.Success != 1)
            {
                return null;
            }
            
            double? average = null;
            if (response.QuerySummary is { TotalReviews: > 0, TotalPositive: >= 0 })
            {
                average = 5.0 * response.QuerySummary.TotalPositive / response.QuerySummary.TotalReviews;
                average = Math.Round(average.Value, 2);
            }
            
            if (language != EnglishLanguage)
            {
                response.Reviews = response.Reviews
                    .Where(r => r.Language.Equals(EnglishLanguage, StringComparison.OrdinalIgnoreCase))
                    .Take(5)
                    .ToList();
            }

            var reviews = new SteamReviewsDto
            {
                AppId = appId,
                TotalReviews = response.QuerySummary.TotalReviews,
                AverageReviews = average,
                Cursor = response.Cursor,
                Reviews = [..await Task.WhenAll(response.Reviews.Select(async e =>
                {
                    var user = await GetSteamProfileAsync(e.Author.SteamId);
                    return new SteamReview
                    {
                        ProfileSteamId = e.Author.SteamId,
                        Nickname = user?.Nickname ?? "Unknown",
                        ProfilePicture = user?.AvatarUrl ?? "assets/images/unknown.png",
                        PlayTime = e.Author.PlaytimeForever != null ? GetPlaytime((int)e.Author.PlaytimeForever) : null,
                        Review = e.ReviewText,
                        IsPositive = e.VotedUp,
                    };
                }))]
            };

            return reviews;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
    
    private static string GetPlaytime(int playTime) => 
        playTime > 0 ? $"{(playTime / 60).ToString("N0", new CultureInfo("en-US"))}h {playTime % 60}m" : "Less than an hour";
    
    private async Task<(string Nickname, string AvatarUrl)?> GetSteamProfileAsync(string steamId)
    {
        try
        {
            var url = $"{SteamUrl}/profiles/{steamId}/?xml=1";
            var response = await _client.GetStringAsync(url);
            
            if (string.IsNullOrWhiteSpace(response))
            {
                return null;
            }

            // Load XML into XDocument
            var xmlDoc = XDocument.Parse(response);
            if (xmlDoc.Root is null)
            {
                return null;
            }

            // Extract data using LINQ to XML
            var nickname = xmlDoc.Root.Element("steamID")?.Value.Trim() ?? "Unknown";
            var avatarUrl = xmlDoc.Root.Element("avatarFull")?.Value.Trim() ?? "";

            return (nickname, avatarUrl);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return null;
        }
    }
    
    private async Task<GameEntity?> GetAppDetails(long appId)
    {
        var response = await _client.GetFromJsonAsync<JsonDocument>($"{StoreUrl}/api/appdetails?appids={appId}");

        if (response is null) return null;

        var root = response.RootElement;
        if (!root.TryGetProperty(appId.ToString(), out var result))
        {
            return null;
        }
        
        if (!result.TryGetProperty("success", out var successElement) || !successElement.GetBoolean())
        {
            return null;
        }
        
        var data = result.GetProperty("data");
        
        var type = data.TryGetProperty("type", out var typeElement) 
            ? typeElement.GetString() 
            : null;
        if (type is null || !type.Equals("game", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        
        var name = data.TryGetProperty("name", out var nameElement) 
            ? nameElement.GetString() 
            : null;
        if (name is null)
        {
            return null;
        }

        var smallDescritption = 
            data.TryGetProperty("short_description", out var shortDescription) 
                ? (shortDescription.GetString() ?? string.Empty)
                : data.TryGetProperty("about_the_game", out var aboutTheGameSmallDescription)
                    ? (aboutTheGameSmallDescription.GetString() ?? string.Empty)
                    : string.Empty;
        var description = 
            data.TryGetProperty("detailed_description", out var detailedDescription) 
                ? (detailedDescription.GetString() ?? string.Empty)
                : data.TryGetProperty("about_the_game", out var aboutTheGame)
                    ? (aboutTheGame.GetString() ?? string.Empty)
                    : string.Empty;

        var imageUrl = data.TryGetProperty("header_image", out var headerImage) 
            ? headerImage.GetString() ?? string.Empty 
            : string.Empty;

        var officialWebsite = data.TryGetProperty("website", out var website) 
            ? website.GetString() 
            : null;

        var developers = data.TryGetProperty("developers", out var developersArray) && developersArray.ValueKind == JsonValueKind.Array
            ? string.Join(", ", developersArray.EnumerateArray().Select(d => d.GetString() ?? string.Empty))
            : string.Empty;

        var publishers = data.TryGetProperty("publishers", out var publishersArray) && publishersArray.ValueKind == JsonValueKind.Array
            ? string.Join(", ", publishersArray.EnumerateArray().Select(p => p.GetString() ?? string.Empty))
            : string.Empty;

        var releaseDate = data.TryGetProperty("release_date", out var releaseDateElement) &&
                          releaseDateElement.TryGetProperty("date", out var releaseDateValue)
            ? releaseDateValue.GetString() 
            : null;

        var isComingSoon = data.TryGetProperty("release_date", out var releaseDateElement2) &&
                           releaseDateElement2.TryGetProperty("coming_soon", out var comingSoonValue) &&
                           comingSoonValue.ValueKind == JsonValueKind.True;

        return new GameEntity
        {
            Id = Guid.NewGuid(),
            AppId = appId,
            Name = name,
            SmallDescription = smallDescritption,
            Description = description,
            ImageUrl = imageUrl,
            OfficialWebsite = officialWebsite,
            Developers = developers,
            Publishers = publishers,
            ReleaseDate = releaseDate,
            IsComingSoon = isComingSoon,

            Created = DateTime.UtcNow,
            CreatedBy = "SteamService",
            LastModified = DateTime.UtcNow,
            LastModifiedBy = "SteamService"
        };
    }

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex MyRegex();
}