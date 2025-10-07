using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Features.Hub.Sessions.Commands.Create;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Commands;

public class UploadSessionPictureCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly Mock<ISessionFileResourceRepository> _sessionFileResourceRepositoryMock = new();
    private readonly Mock<IStorageService> _storageServiceMock = new();
    private readonly UploadSessionPictureCommandHandler _handler;

    public UploadSessionPictureCommandHandlerTest()
    {
        _handler = new UploadSessionPictureCommandHandler(
            _userMock.Object,
            _sessionParticipantRepositoryMock.Object,
            _sessionFileResourceRepositoryMock.Object,
            _storageServiceMock.Object,
            NullLogger<UploadSessionPictureCommandHandler>.Instance);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenFileIsTooBig()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(DbConstraint.MaxSizeInMb + 1);
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(ErrorMessage.MaxSizeExceeded, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenFileIsEmpty()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(0);
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(ErrorMessage.EmptyFile, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnSuccess_WhenFileIsValid()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserIsNotParticipant()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenStorageUploadFails()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.FileName).Returns("test.png");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[1024]));
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(It.IsAny<Guid>(), userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _storageServiceMock
            .Setup(s => s.UploadFileAsync(
                fileMock.Name,
                It.IsAny<Stream>(),
                StorageContainerEnum.Session))
            .ReturnsAsync(string.Empty);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.StorageError, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenFileIsNotUploaded()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.FileName).Returns("test.png");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[1024]));
        const string url = "url";
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(
                It.IsAny<Guid>(),
                userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _storageServiceMock
            .Setup(s => s.UploadFileAsync(
                It.IsAny<string>(),
                It.IsAny<Stream>(),
                StorageContainerEnum.Session))
            .ReturnsAsync(url);
        _sessionFileResourceRepositoryMock
            .Setup(r => r.AddAsync(
                It.IsAny<SessionFileResourceEntity>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.StorageError, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenFileIsUploaded()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.FileName).Returns("test.png");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[1024]));
        const string url = "url";
        var command = new UploadSessionPictureCommand(fileMock.Object, Guid.NewGuid());
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(
                It.IsAny<Guid>(),
                userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _storageServiceMock
            .Setup(s => s.UploadFileAsync(
                It.IsAny<string>(),
                It.IsAny<Stream>(),
                StorageContainerEnum.Session))
            .ReturnsAsync(url);
        _sessionFileResourceRepositoryMock
            .Setup(r => r.AddAsync(
                It.IsAny<SessionFileResourceEntity>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Equal(url, result.Data.Url);
        Assert.Null(result.Error);
    }
}