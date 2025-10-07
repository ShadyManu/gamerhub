using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Features.Hub.Rooms.Commands.DeleteUserFromRoom;
using Domain.Entities.Hub.Rooms;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Commands;

public class DeleteUsersFromRoomCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly DeleteUsersFromRoomCommandHandler _handler;

    public DeleteUsersFromRoomCommandHandlerTest()
    {
        _handler = new DeleteUsersFromRoomCommandHandler(
            _userMock.Object,
            _roomParticipantRepositoryMock.Object,
            NullLogger<DeleteUsersFromRoomCommandHandler>.Instance);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotOwner()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new DeleteUsersFromRoomCommand(Guid.NewGuid(), new List<Guid> { Guid.NewGuid() });
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserOwnerOfTheRoomAsync(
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
    public async Task Handle_ShouldReturnTrue_WhenUsersAreDeleted()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var usersToDelete = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        var command = new DeleteUsersFromRoomCommand(Guid.NewGuid(), usersToDelete);
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserOwnerOfTheRoomAsync(
                command.RoomId, userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomParticipantRepositoryMock.Setup(r => r.ExecuteDeleteAsync(
                It.IsAny<System.Linq.Expressions.Expression<Func<RoomParticipantEntity, bool>>>(), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(usersToDelete.Count);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Error);
        Assert.True(result.Data);
        _roomParticipantRepositoryMock.Verify(r => r.ExecuteDeleteAsync(
            It.IsAny<System.Linq.Expressions.Expression<Func<RoomParticipantEntity, bool>>>(), 
            It.IsAny<CancellationToken>()), Times.Once);
    }
}