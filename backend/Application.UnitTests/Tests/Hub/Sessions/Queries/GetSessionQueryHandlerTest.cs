using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Features.Hub.Sessions.Queries.Get;
using Domain.Entities.Hub.Sessions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Queries;

public class GetSessionQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionRepository> _sessionRepositoryMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly Mock<IMongoService> _mongoServiceMock = new();
    private readonly GetSessionQueryHandler _handler;

    public GetSessionQueryHandlerTest()
    {
        _handler = new GetSessionQueryHandler(
            _userMock.Object,
            _sessionRepositoryMock.Object,
            _sessionParticipantRepositoryMock.Object,
            NullLogger<GetSessionQueryHandler>.Instance,
            _mongoServiceMock.Object);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotParticipant()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(userId, sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var query = new GetSessionQuery(sessionId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnNotFound_WhenSessionDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(userId, sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionRepositoryMock
            .Setup(r => r.GetWithRelatedEntitiesNoTrackingAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((SessionEntity?)null);

        var query = new GetSessionQuery(sessionId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.NotFound, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSessionDto_WhenSessionExistsAndUserIsParticipant()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(userId, sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var sessionEntity = new SessionEntity
        {
            Id = sessionId,
            RoomId = Guid.NewGuid(),
            Name = "Test Session",
            Participants = []
        };
        _sessionRepositoryMock
            .Setup(r => r.GetWithRelatedEntitiesNoTrackingAsync(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionEntity);
        _mongoServiceMock
            .Setup(m => m.GetSessionPicturesAsync(sessionId.ToString()))
            .ReturnsAsync([]);

        var query = new GetSessionQuery(sessionId);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Equal(sessionId, result.Data!.Id);
        Assert.Equal(sessionEntity.RoomId, result.Data.RoomId);
        Assert.Equal(sessionEntity.Name, result.Data.Name);
        Assert.Empty(result.Data.FileResources);
        Assert.Null(result.Error);
    }
}