using System.Net.Http.Json;
using Application.Dto.SteamApi;
using Application.IntegrationTests.Utilities;

namespace Application.IntegrationTests.Tests;

public class SteamTests : BaseIntegrationTest
{
    private const string BaseEndpoint = "/api/steam";
    private const string SteamReviewsEndpoint = $"{BaseEndpoint}/reviews";
    
    private const long CounterStrikeAppId = 730;
    private const long NonExistingAppId = -1;
    
    public SteamTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    #region Tests

    // This will always be dynamic based on the number of players currently online for the given appId.
    // So we just check it returns a non-null value.
    [Fact]
    public async Task GetNumberOnlinePlayers_ShouldReturn_NotNull()
    {
        // Arrange
        var url = $"{BaseEndpoint}/{CounterStrikeAppId}";
        
        // Act
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<int?>();
        Assert.NotNull(result);
    }
    
    [Fact]
    public async Task GetNumberOnlinePlayers_ShouldReturn_Null_ForNonExistingAppId()
    {
        // Arrange
        var url = $"{BaseEndpoint}/{NonExistingAppId}";
        
        // Act
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<int?>();
        Assert.Null(result);
    }
    
    [Fact]
    public async Task GetSteamReviews_ShouldReturn_Reviews()
    {
        // Arrange
        const string url = $"{SteamReviewsEndpoint}";
        var requestBody = new
        {
            AppId = CounterStrikeAppId,
            Cursor = (string?)null
        };
        
        // Act
        var response = await HttpClient.PostAsJsonAsync(url, requestBody);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SteamReviewsDto>();
        Assert.NotNull(result);
        Assert.NotNull(result.Reviews);
        Assert.True(result.Reviews.Count > 0);
    }
    
    [Fact]
    public async Task GetSteamReviews_ShouldReturn_EmptyReviews_ForNonExistingAppId()
    {
        // Arrange
        const string url = $"{SteamReviewsEndpoint}";
        var requestBody = new
        {
            AppId = NonExistingAppId,
            Cursor = (string?)null
        };
        
        // Act
        var response = await HttpClient.PostAsJsonAsync(url, requestBody);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SteamReviewsDto>();
        Assert.NotNull(result);
        Assert.NotNull(result.Reviews);
        Assert.Empty(result.Reviews);
    }

    #endregion
}