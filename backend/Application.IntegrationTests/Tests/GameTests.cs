using System.Net;
using System.Net.Http.Json;
using Application.Commons.Constants;
using Application.Commons.Result;
using Application.Dto.Game;
using Application.Features.Games.Queries.GetAllPreviewsFilteredByName;
using Application.Features.Games.Queries.GetGameDetails;
using Application.IntegrationTests.Utilities;
using Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Application.IntegrationTests.Tests;

public class GameTests : BaseIntegrationTest
{
    private const string BaseEndpoint = "/api/game";
    private const string GamePreviewsEndpoint = $"{BaseEndpoint}/previews";
    private const string GameDetailsEndpoint = $"{BaseEndpoint}/game-details";
    
    public GameTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        var scope = factory.Services.CreateScope();
        
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        PrepareTestData(context);
    }

    #region Tests

    [Fact]
    public async Task GetAllGamesPreviews_ShouldReturn_AllEntities()
    {
        // Arrange
        var lengthResult = GameEntitiesSeed.Count;
        const string name = "Test";
        const short skip = 0;
        
        // Act
        var url = $"{GamePreviewsEndpoint}?name={name}&skip={skip}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<List<GamePreviewDto>>>();
        Assert.NotNull(result?.Data);
        Assert.True(result.Data.Count == lengthResult);
        
        TestUtilities.AssertCollectionsEqual(GameEntitiesSeed, result.Data);
    }

    [Fact]
    public async Task GetAllGamesPreviews_ShouldReturn_NoEntities_WithNonExistingName()
    {
        // Arrange
        const string name = "NonExistingName";
        const short skip = 0;
        
        // Act
        var url = $"{GamePreviewsEndpoint}?name={name}&skip={skip}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<List<GamePreviewDto>>>();
        Assert.NotNull(result?.Data);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetAllGamesPreviews_ShouldReturn_BadRequest_WithNoParameters()
    {
        // Act
        const string url = $"{GamePreviewsEndpoint}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllGamesPreviews_ShouldReturn_Error_WithInvalidSkipParameter()
    {
        // Arrange
        const string name = "Test";
        const short skip = -1; // Invalid skip value
        
        // Act
        var url = $"{GamePreviewsEndpoint}?name={name}&skip={skip}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<List<GamePreviewDto>>>();
        Assert.NotNull(result);
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ValidatorMessage.MinValue(nameof(GetAllPreviewsFilteredByNameQuery.Skip), 0), result.Error.Message);
    }

    [Fact]
    public async Task GetAllGamesPreviews_ShouldReturn_Error_WithLessThanMinNameParameter()
    {
        // Arrange
        const string name = "Te";
        const short skip = 0;
        
        // Act
        var url = $"{GamePreviewsEndpoint}?name={name}&skip={skip}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<List<GamePreviewDto>>>();
        Assert.NotNull(result);
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(
            ValidatorMessage.MinLength(nameof(GetAllPreviewsFilteredByNameQuery.Name), DbConstraint.MinGameNameLength),
            result.Error.Message);
    }

    [Fact]
    public async Task GetAllGamesPreviews_ShouldReturn_Error_WithMoreThanMaxNameParameter()
    {
        // Arrange
        var name = new string('t', 251);
        const short skip = 0;
        
        // Act
        var url = $"{GamePreviewsEndpoint}?name={name}&skip={skip}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<List<GamePreviewDto>>>();
        Assert.NotNull(result);
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(
            ValidatorMessage.MaxLength(nameof(GetAllPreviewsFilteredByNameQuery.Name), DbConstraint.MaxGameNameLength),
            result.Error.Message);
    }

    [Fact]
    public async Task GetAllGameDetails_ShouldReturn_GameDetails()
    {
        // Arrange
        const int appId = 730;
        var id = FirstGameId;
        
        // Act
        var url = $"{GameDetailsEndpoint}?id={id}&appId={appId}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<GameDetailsDto>>();
        Assert.NotNull(result?.Data);
        TestUtilities.AssertEntityMatchesDto(GameEntitiesSeed.Find(e => e.Id == id), result.Data);
    }

    [Fact]
    public async Task GetAllGameDetails_ShouldReturn_Empty_WithNonExistingId()
    {
        // Arrange
        const int appId = 730;
        var id = Guid.NewGuid();
        
        // Act
        var url = $"{GameDetailsEndpoint}?id={id}&appId={appId}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<GameDetailsDto>>();
        Assert.Null(result?.Data);
    }

    [Fact]
    public async Task GetAllGameDetails_ShouldReturn_BadRequest_WithNoParameters()
    {
        // Act
        const string url = $"{GameDetailsEndpoint}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllGameDetails_ShouldReturn_Error_WithInvalidId()
    {
        // Arrange
        const int appId = 730;
        var id = Guid.Empty;
        
        // Act
        var url = $"{GameDetailsEndpoint}?id={id}&appId={appId}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<GameDetailsDto>>();
        Assert.NotNull(result);
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ValidatorMessage.InvalidGuid, result.Error.Message);
    }

    [Fact]
    public async Task GetAllGameDetails_ShouldReturn_Error_WithInvalidAppId()
    {
        // Arrange
        const int appId = -1;
        var id = FirstGameId;
        
        // Act
        var url = $"{GameDetailsEndpoint}?id={id}&appId={appId}";
        var response = await HttpClient.GetAsync(url);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<Result<GameDetailsDto>>();
        Assert.NotNull(result);
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(
            ValidatorMessage.MinValue(nameof(GetGameDetailsQuery.AppId), 0),
            result.Error.Message);
    }

    #endregion

    private void PrepareTestData(ApplicationDbContext context)
    {
        // Remove eventual existing datas
        context.Games.RemoveRange(context.Games);
        
        context.Games.AddRange(GameEntitiesSeed);
        context.SaveChanges();
    }
}