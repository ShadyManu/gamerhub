using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Features.Feedback.Commands.Create;
using Application.UnitTests.Utilities;
using Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Feedback;

public class CreateFeedbackCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IFeedbackRepository> _feedbackRepositoryMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly CreateFeedbackCommandHandler _handler;
    
    public CreateFeedbackCommandHandlerTest()
    {
        _handler = new CreateFeedbackCommandHandler(
            _userMock.Object,
            _feedbackRepositoryMock.Object,
            _userRepositoryMock.Object,
            NullLogger<CreateFeedbackCommandHandler>.Instance);
        
        _userMock.Setup(u => u.Id)
            .Returns(TestSeeding.UserId);
        _userRepositoryMock.Setup(r => r.GetUserIdAndUsernameByIdsAsync(
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((TestSeeding.UserId, TestSeeding.Username));

        _feedbackRepositoryMock
            .Setup(e => e.AddAsync(
                It.IsAny<FeedbackEntity>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenTitleIsTooShort()
    {
        // Arrange
        var shortName = new string('a', DbConstraint.MinFeedbackTitleLength - 1);
        var command = new CreateFeedbackCommand(shortName, "This is a valid message.");

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MinLength(nameof(CreateFeedbackCommand.Title), DbConstraint.MinFeedbackTitleLength),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenTitleIsTooLong()
    {
        // Arrange
        var longName = new string('a', DbConstraint.MaxFeedbackTitleLength + 1);
        var command = new CreateFeedbackCommand(longName, "This is a valid message.");

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxLength(nameof(CreateFeedbackCommand.Title), DbConstraint.MaxFeedbackTitleLength),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenMessageIsTooShort()
    {
        // Arrange
        var shortMessage = new string('a', DbConstraint.MinFeedbackMessageLength - 1);
        var command = new CreateFeedbackCommand("This is a valid title.", shortMessage);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MinLength(nameof(CreateFeedbackCommand.Message), DbConstraint.MinFeedbackMessageLength),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenMessageIsTooLong()
    {
        // Arrange
        var longMessage = new string('a', DbConstraint.MaxFeedbackMessageLength + 1);
        var command = new CreateFeedbackCommand("This is a valid title.", longMessage);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxLength(nameof(CreateFeedbackCommand.Message), DbConstraint.MaxFeedbackMessageLength),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnSuccess_WhenTitleAndMessageAreValid()
    {
        // Arrange
        var command = new CreateFeedbackCommand("This is a valid title.", "This is a valid message.");

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserNotFound()
    {
        // Arrange
        _userRepositoryMock.Setup(r => r.GetUserIdAndUsernameByIdsAsync(
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ValueTuple<Guid, string>?)null);
        var command = new CreateFeedbackCommand(
            "This is a valid title.",
            "This is a valid message.");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.InvalidUser, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenFeedbackIsCreated()
    {
        // Arrange
        var command = new CreateFeedbackCommand(
            "This is a valid title.",
            "This is a valid message.");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Data);
        _feedbackRepositoryMock.Verify(r => r.AddAsync(
            It.Is<FeedbackEntity>(f => 
                f.Username == TestSeeding.Username &&
                f.Title == command.Title &&
                f.Message == command.Message),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}