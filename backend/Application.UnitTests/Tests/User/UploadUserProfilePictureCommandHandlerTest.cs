using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Features.User.Commands.Create;
using Application.UnitTests.Utilities;
using Domain.Entities.User;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.User;

public class UploadUserProfilePictureCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IStorageService> _storageServiceMock = new();
    private readonly Mock<IUserFileResourceRepository> _userFileResourceRepositoryMock = new();
    private readonly UploadUserProfilePictureCommandHandler _handler;
    
    public UploadUserProfilePictureCommandHandlerTest()
    {
        _handler = new UploadUserProfilePictureCommandHandler(
            _userMock.Object,
            _storageServiceMock.Object,
            _userFileResourceRepositoryMock.Object,
            NullLogger<UploadUserProfilePictureCommandHandler>.Instance);
        
        _userMock.Setup(u => u.Id)
            .Returns(TestSeeding.UserId);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenFileIsTooBig()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(DbConstraint.MaxSizeInMb + 1);
        var command = new UploadUserProfilePictureCommand(fileMock.Object);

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
        var command = new UploadUserProfilePictureCommand(fileMock.Object);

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
        fileMock.Setup(f => f.Length).Returns(DbConstraint.MaxSizeInMb);
        var command = new UploadUserProfilePictureCommand(fileMock.Object);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUploadFails()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.FileName).Returns("profile.jpg");
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[1024]));
        
        var command = new UploadUserProfilePictureCommand(fileMock.Object);
        
        _storageServiceMock
            .Setup(s => s.UploadFileAsync(
                It.IsAny<string>(),
                It.IsAny<Stream>(),
                It.IsAny<StorageContainerEnum>()))
            .ReturnsAsync((string?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.FailedUploadFile, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUploadOnRepositoryFails()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.FileName).Returns("profile.jpg");
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[1024]));
        const string url = "azurite.url.test";
        
        var command = new UploadUserProfilePictureCommand(fileMock.Object);
        
        _storageServiceMock
            .Setup(s => s.UploadFileAsync(
                It.IsAny<string>(),
                It.IsAny<Stream>(),
                It.IsAny<StorageContainerEnum>()))
            .ReturnsAsync(url);
        
        _userFileResourceRepositoryMock
            .Setup(r => r.AddAsync(
                It.Is<UserFileResourceEntity>(e => e.Url == url && e.UserId == TestSeeding.UserId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.FailedUploadFile, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenUploadSucceeds()
    {
        // Arrange
        var fileMock = new Mock<IFormFile>();
        fileMock.Setup(f => f.Length).Returns(1024);
        fileMock.Setup(f => f.FileName).Returns("profile.jpg");
        fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
        fileMock.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[1024]));
        const string url = "azurite.url.test";
        
        var command = new UploadUserProfilePictureCommand(fileMock.Object);
        
        _storageServiceMock
            .Setup(s => s.UploadFileAsync(
                It.IsAny<string>(),
                It.IsAny<Stream>(),
                It.IsAny<StorageContainerEnum>()))
            .ReturnsAsync(url);
        
        _userFileResourceRepositoryMock
            .Setup(r => r.AddAsync(
                It.Is<UserFileResourceEntity>(e => e.Url == url && e.UserId == TestSeeding.UserId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Equal(url, result.Data);
    }
}