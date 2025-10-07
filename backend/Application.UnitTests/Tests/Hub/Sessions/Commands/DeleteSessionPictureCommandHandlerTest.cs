using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Features.Hub.Sessions.Commands.Delete;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Commands;

public class DeleteSessionPictureCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly Mock<ISessionFileResourceRepository> _sessionFileResourceRepositoryMock = new();
    private readonly Mock<IStorageService> _storageServiceMock = new();
    private readonly DeleteSessionPictureCommandHandler _handler;

    public DeleteSessionPictureCommandHandlerTest()
    {
        _handler = new DeleteSessionPictureCommandHandler(
            _userMock.Object,
            _sessionParticipantRepositoryMock.Object,
            _storageServiceMock.Object,
            _sessionFileResourceRepositoryMock.Object,
            NullLogger<DeleteSessionPictureCommandHandler>.Instance);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotParticipant()
    {
        // Arrange
        var command = new DeleteSessionPictureCommand(Guid.NewGuid(), Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock.Setup(r => r.IsUserParticipantOfSessionAsync(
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
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotOwnerOfPicture()
    {
        // Arrange
        var command = new DeleteSessionPictureCommand(Guid.NewGuid(), Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock.Setup(r => r.IsUserParticipantOfSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionFileResourceRepositoryMock.Setup(r => r.GetSessionFileResourceIfOwnerAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                command.SessionFileResourceId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((SessionFileResourceEntity?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenStorageServiceFails()
    {
        // Arrange
        var command = new DeleteSessionPictureCommand(Guid.NewGuid(), Guid.NewGuid());
        var sessionFileResource = new SessionFileResourceEntity
        {
            Id = command.SessionFileResourceId,
            SessionId = command.SessionId,
            Name = "test.jpg",
            Type = "image/jpeg",
            Url = "url"
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock.Setup(r => r.IsUserParticipantOfSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionFileResourceRepositoryMock.Setup(r => r.GetSessionFileResourceIfOwnerAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                command.SessionFileResourceId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionFileResource);
        _storageServiceMock.Setup(s => s.DeleteImageAsync(
                sessionFileResource.Name,
                StorageContainerEnum.Session))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.StorageError, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenDeletionIsSuccessful()
    {
        // Arrange
        var command = new DeleteSessionPictureCommand(Guid.NewGuid(), Guid.NewGuid());
        var sessionFileResource = new SessionFileResourceEntity
        {
            Id = command.SessionFileResourceId,
            SessionId = command.SessionId,
            Name = "test.jpg",
            Type = "image/jpeg",
            Url = "url"
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock.Setup(r => r.IsUserParticipantOfSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionFileResourceRepositoryMock.Setup(r => r.GetSessionFileResourceIfOwnerAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                command.SessionFileResourceId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionFileResource);
        _storageServiceMock.Setup(s => s.DeleteImageAsync(
                sessionFileResource.Name,
                StorageContainerEnum.Session))
            .ReturnsAsync(true);
        _sessionFileResourceRepositoryMock.Setup(r => r.DeleteAsync(
                sessionFileResource.Id, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Error);
        Assert.True(result.Data);
    }
}