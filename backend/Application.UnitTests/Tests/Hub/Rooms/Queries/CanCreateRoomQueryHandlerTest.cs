using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Features.Hub.Rooms.Queries.GetCanCreateRoom;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Queries;

public class CanCreateRoomQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomRepositoryMock = new();
    private readonly CanCreateRoomQueryHandler _handler;

    public CanCreateRoomQueryHandlerTest()
    {
        _handler = new CanCreateRoomQueryHandler(_userMock.Object, _roomRepositoryMock.Object);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnTrue_WhenUserHasNotCreatedRoomYet()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomRepositoryMock
            .Setup(r => r.HasUserAlreadyCreatedRoomAsync(userId, gameId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        var query = new CanCreateRoomQuery(gameId);
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.True(result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFalse_WhenUserHasAlreadyCreatedRoom()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomRepositoryMock
            .Setup(r => r.HasUserAlreadyCreatedRoomAsync(userId, gameId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        
        var query = new CanCreateRoomQuery(gameId);
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.False(result.Data);
    }
}