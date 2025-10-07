using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Application.Features.Hub.Polls.Commands;
using Application.UnitTests.Utilities;
using Domain.Entities.Hub.Polls;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Polls.Commands;

public class CreatePollCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IPollRepository> _pollRepositoryMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly CreatePollCommandHandler _handler;
    
    public CreatePollCommandHandlerTest()
    {
        _userMock.Setup(u => u.Id)
            .Returns(TestSeeding.UserId);
        
        _handler = new CreatePollCommandHandler(
            _userMock.Object,
            _pollRepositoryMock.Object,
            _sessionParticipantRepositoryMock.Object,
            NullLogger<CreatePollCommandHandler>.Instance);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenSessionIdIsEmpty()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.Empty,
            "Sample Question",
            false,
            1,
            ["Option 1", "Option 2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.InvalidGuid, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenDurationIsNonPositive()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            0,
            ["Option 1", "Option 2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.InvalidDate, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenQuestionIsTooShort()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Q",
            false,
            1,
            ["Option 1", "Option 2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.MinLength(nameof(command.Question), DbConstraint.MinPollQuestionLength), errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenQuestionIsTooLong()
    {
        // Arrange
        var longQuestion = new string('Q', DbConstraint.MaxPollQuestionLength + 1);
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            longQuestion,
            false,
            1,
            ["Option 1", "Option 2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.MaxLength(nameof(command.Question), DbConstraint.MaxPollQuestionLength), errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenOptionsCountIsTooLow()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            1,
            ["Only one option"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.MinCount(nameof(command.Options), DbConstraint.MinPollOptionCount), errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenOptionsCountIsTooHigh()
    {
        // Arrange
        var options = Enumerable.Range(1, DbConstraint.MaxPollOptionsCount + 1)
            .Select(i => $"Option {i}")
            .ToList();
        
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            1,
            options);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.MaxCount(nameof(command.Options), DbConstraint.MaxPollOptionsCount), errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenDurationIsTooLong()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            DbConstraint.MaxPollDurationInHours + 1,
            ["Option 1", "Option 2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.MaxValue(nameof(command.DurationInHours), DbConstraint.MaxPollDurationInHours), errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnValid_WhenAllParametersAreCorrect()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            1,
            ["Option 1", "Option 2"]);
        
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
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            1,
            ["Option 1", "Option 2"]);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.Is<Guid>(e => e.Equals(command.SessionId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenErrorAddingPoll()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            1,
            ["Option 1", "Option 2"]);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.Is<Guid>(e => e.Equals(command.SessionId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _pollRepositoryMock
            .Setup(r => r.AddAsync(
                It.Is<PollEntity>(e => e.SessionId == command.SessionId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.CreationFailed, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenAllParametersAreCorrect()
    {
        // Arrange
        var command = new CreatePollCommand(
            Guid.NewGuid(),
            "Sample Question",
            false,
            1,
            ["Option 1", "Option 2"]);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.Is<Guid>(e => e.Equals(command.SessionId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _pollRepositoryMock
            .Setup(r => r.AddAsync(
                It.Is<PollEntity>(e => e.SessionId == command.SessionId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(1 + command.Options.Count);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.NotNull(result.Data);
        Assert.Equal(command.SessionId, result.Data.SessionId);
        Assert.Equal(command.Question, result.Data.Question);
        Assert.Equal(command.CanUsersVoteMultipleOptions, result.Data.CanUsersVoteMultipleOptions);
        Assert.Equal(command.Options.Count, result.Data.Options.Count);
    }
}