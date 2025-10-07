using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Features.Hub.Rooms.Commands.Delete;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Commands;

public class DeleteRoomCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly DeleteRoomCommandHandler _handler;

    public DeleteRoomCommandHandlerTest()
    {
        _handler = new DeleteRoomCommandHandler(
            _userMock.Object,
            _roomRepositoryMock.Object,
            NullLogger<DeleteRoomCommandHandler>.Instance);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotOwner()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new DeleteRoomCommand(userId);
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomRepositoryMock.Setup(r => r.IsUserOwnerOfTheRoomAsync(
                command.RoomId, userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Error);
        Assert.False(result.Data);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFalse_WhenRoomIsNotDeleted()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new DeleteRoomCommand(userId);
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomRepositoryMock.Setup(r => r.IsUserOwnerOfTheRoomAsync(
                command.RoomId, userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock.Setup(r => r.DeleteAsync(
                command.RoomId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _roomRepositoryMock.Verify(r => r.DeleteAsync(
            command.RoomId, It.IsAny<CancellationToken>()),
            Times.Once);
        Assert.Null(result.Error);
        Assert.False(result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenUserIsOwnerAndDeletionSucceeds()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new DeleteRoomCommand(userId);
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomRepositoryMock.Setup(r => r.IsUserOwnerOfTheRoomAsync(
                command.RoomId, userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock.Setup(r => r.DeleteAsync(
                command.RoomId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _roomRepositoryMock.Verify(r => r.DeleteAsync(
            command.RoomId, It.IsAny<CancellationToken>()),
            Times.Once);
        Assert.Null(result.Error);
        Assert.True(result.Data);
    }
}