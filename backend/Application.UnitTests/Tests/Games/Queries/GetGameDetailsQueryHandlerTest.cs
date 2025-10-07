using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.SteamApi;
using Application.Features.Games.Queries.GetGameDetails;
using Application.UnitTests.Utilities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Games.Queries;

public class GetGameDetailsQueryHandlerTest
{
    private const long TestAppId = 1;
    private const int OnlinePlayers = 100;
    private const int TotalReviews = 200;
    private const int AverageReviews = 85;
    
    private readonly Mock<IGameRepository> _gameRepositoryMock = new();
    private readonly Mock<ISteamService> _steamServiceMock = new();
    private readonly NullLogger<GetGameDetailsQueryHandler> _nullLogger =
        NullLogger<GetGameDetailsQueryHandler>.Instance;
    private readonly GetGameDetailsQueryHandler _handler;

    public GetGameDetailsQueryHandlerTest()
    {
        _handler = new GetGameDetailsQueryHandler(
            _gameRepositoryMock.Object,
            _steamServiceMock.Object,
            _nullLogger);
        var existingNames = TestSeeding.GameEntitiesSeed.Select(e => e.Name)
            .ToList();
        _gameRepositoryMock
            .Setup(r => r.GetAllPreviewsFilteredByNameAsync(
                It.Is<string>(s => !existingNames.Contains(s)),
                It.IsAny<short>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _gameRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingAsync(
                It.Is<Guid>(id => id == TestSeeding.FirstGameId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                TestSeeding.GameEntitiesSeed
                    .First(e => e.Id == TestSeeding.FirstGameId));
        _steamServiceMock
            .Setup(s => s.GetNumberOfCurrentPlayersAsync(
                It.Is<long>(appId => appId == TestAppId)))
            .ReturnsAsync(OnlinePlayers);
        _steamServiceMock
            .Setup(s => s.GetReviewsAsync(
                It.Is<long>(appId => appId == TestAppId),
                It.IsAny<string?>()))
            .ReturnsAsync(new SteamReviewsDto
            {
                TotalReviews = TotalReviews,
                AverageReviews = AverageReviews
            });
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenGameIdIsInvalid()
    {
        // Arrange
        var query = new GetGameDetailsQuery(Guid.Empty, TestAppId);

        // Act
        var result = query.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(ValidatorMessage.InvalidGuid, result.ErrorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenAppIdIsInvalid()
    {
        // Arrange
        var query = new GetGameDetailsQuery(TestSeeding.FirstGameId, -1);

        // Act
        var result = query.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.Equal(ValidatorMessage.MinValue(nameof(GetGameDetailsQuery.AppId), 0), result.ErrorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnSuccess_WhenParametersAreValid()
    {
        // Arrange
        var query = new GetGameDetailsQuery(TestSeeding.FirstGameId, TestAppId);

        // Act
        var result = query.Validate();

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(string.Empty, result.ErrorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenGameExists()
    {
        // Arrange
        var query = new GetGameDetailsQuery(TestSeeding.FirstGameId, TestAppId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Equal(OnlinePlayers, result.Data.ActivePlayers);
        Assert.Equal(TotalReviews, result.Data.TotalReviews);
        Assert.Equal(AverageReviews, result.Data.AverageReviews);
        TestUtilities.AssertEntityMatchesDto(TestSeeding.GameEntitiesSeed, result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnEmpty_WhenNonExistingNameProvided()
    {
        // Arrange
        var query = new GetGameDetailsQuery(Guid.NewGuid(), TestAppId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.NotFound, result.Error.Message);
    }
}