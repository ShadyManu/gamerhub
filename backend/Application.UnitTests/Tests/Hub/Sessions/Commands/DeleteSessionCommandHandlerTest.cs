using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Application.Features.Hub.Sessions.Commands.Delete;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Commands;

public class DeleteSessionCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionRepository> _sessionRepositoryMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly DeleteSessionCommandHandler _handler;

    public DeleteSessionCommandHandlerTest()
    {
        _handler = new DeleteSessionCommandHandler(
            _userMock.Object,
            _sessionRepositoryMock.Object,
            NullLogger<DeleteSessionCommandHandler>.Instance,
            _sessionParticipantRepositoryMock.Object);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotOwner()
    {
        // Arrange
        var command = new DeleteSessionCommand(Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfSessionAndOnlyParticipantAsync(
                _userMock.Object.Id,
                command.SessionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenUserIsOwnerAndSessionDeleted()
    {
        // Arrange
        var command = new DeleteSessionCommand(Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfSessionAndOnlyParticipantAsync(
                _userMock.Object.Id,
                command.SessionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionRepositoryMock
            .Setup(r => r.DeleteAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Data);
        Assert.Null(result.Error);
        _sessionRepositoryMock.Verify(r => r.DeleteAsync(
            command.SessionId, It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFalse_WhenUserIsOwnerButSessionNotDeleted()
    {
        // Arrange
        var command = new DeleteSessionCommand(Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfSessionAndOnlyParticipantAsync(
                _userMock.Object.Id,
                command.SessionId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionRepositoryMock
            .Setup(r => r.DeleteAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Data);
        Assert.Null(result.Error);
        _sessionRepositoryMock.Verify(r => r.DeleteAsync(
            command.SessionId, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}