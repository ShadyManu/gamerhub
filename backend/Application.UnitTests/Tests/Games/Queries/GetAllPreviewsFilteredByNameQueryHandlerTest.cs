using Application.Commons.Constants;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Result;
using Application.Features.Games.Queries.GetAllPreviewsFilteredByName;
using Application.UnitTests.Utilities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Games.Queries;

public class GetAllPreviewsFilteredByNameQueryHandlerTest
{
    private const string TestName = "Test";
    
    private readonly Mock<IGameRepository> _gameRepositoryMock = new();
    private readonly NullLogger<GetAllPreviewsFilteredByNameQueryHandler> _nullLogger =
        NullLogger<GetAllPreviewsFilteredByNameQueryHandler>.Instance;
    private readonly GetAllPreviewsFilteredByNameQueryHandler _handler;

    public GetAllPreviewsFilteredByNameQueryHandlerTest()
    {
        _handler = new GetAllPreviewsFilteredByNameQueryHandler(
            _gameRepositoryMock.Object,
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
            .Setup(r => r.GetAllPreviewsFilteredByNameAsync(
                It.Is<string>(e => e.Equals(TestName, StringComparison.CurrentCultureIgnoreCase)),
                It.IsAny<short>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(TestSeeding.GameEntitiesSeed);
        _gameRepositoryMock
            .Setup(r => r.GetAllPreviewsFilteredByNameAsync(
                It.Is<string>(s => s.Equals(TestSeeding.GameEntitiesSeed.First().Name, StringComparison.CurrentCultureIgnoreCase)),
                It.IsAny<short>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                TestSeeding.GameEntitiesSeed
                    .Where(e => e.Id == TestSeeding.FirstGameId).ToList());
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenSkipParameterIsInvalid()
    {
        // Arrange
        var query = new GetAllPreviewsFilteredByNameQuery("Test", -1);

        // Act
        var result = query.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotNull(result.ErrorMessage);
        Assert.Equal(
            ValidatorMessage.MinValue(nameof(GetAllPreviewsFilteredByNameQuery.Skip), 0),
            result.ErrorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenNameParameterIsTooShort()
    {
        // Arrange
        var shortName = new string('t', DbConstraint.MinGameNameLength - 1);
        var query = new GetAllPreviewsFilteredByNameQuery(shortName, 0);

        // Act
        var result = query.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotNull(result.ErrorMessage);
        Assert.Equal(
            ValidatorMessage.MinLength(
                nameof(GetAllPreviewsFilteredByNameQuery.Name),
                DbConstraint.MinGameNameLength),
            result.ErrorMessage);
    }

    [Fact]
    public void Validate_ShouldReturnSuccess_WhenParametersAreValid()
    {
        // Arrange
        var query = new GetAllPreviewsFilteredByNameQuery(TestName, 0);

        // Act
        var result = query.Validate();

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal(string.Empty, result.ErrorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenNameParameterIsTooLong()
    {
        // Arrange
        var longName = new string('t', DbConstraint.MaxGameNameLength + 1);
        var query = new GetAllPreviewsFilteredByNameQuery(longName, 0);

        // Act
        var result = query.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotNull(result.ErrorMessage);
        Assert.Equal(
            ValidatorMessage.MaxLength(
                nameof(GetAllPreviewsFilteredByNameQuery.Name),
                DbConstraint.MaxGameNameLength),
            result.ErrorMessage);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenParametersAreValid()
    {
        // Arrange
        var query = new GetAllPreviewsFilteredByNameQuery(TestName, 0);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        TestUtilities.AssertCollectionsEqual(TestSeeding.GameEntitiesSeed, result.Data);
    }

    [Fact]
    public async Task Handle_ShouldReturnOneGame_WhenParametersIsForOneGame()
    {
        // Arrange
        var gameName = TestSeeding.GameEntitiesSeed.First().Name;
        var query = new GetAllPreviewsFilteredByNameQuery(gameName, 0);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        TestUtilities.AssertEntityMatchesDto(TestSeeding.GameEntitiesSeed.First(), result.Data.First());
    }
    
    [Fact]
    public async Task Handle_ShouldReturnEmpty_WhenNonExistingNameProvided()
    {
        // Arrange
        var query = new GetAllPreviewsFilteredByNameQuery("NonExistingName", 0);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }
}