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

public class AnswerPollCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly Mock<IPollRepository> _pollRepositoryMock = new();
    private readonly Mock<IPollOptionRepository> _pollOptionRepositoryMock = new();
    private readonly Mock<IPollAnswerRepository> _pollAnswerRepositoryMock = new();
    private readonly AnswerPollCommandHandler _handler;
    
    public AnswerPollCommandHandlerTest()
    {
        _userMock.Setup(u => u.Id)
            .Returns(TestSeeding.UserId);
        
        _handler = new AnswerPollCommandHandler(
            _userMock.Object,
            _sessionParticipantRepositoryMock.Object,
            _pollRepositoryMock.Object,
            _pollAnswerRepositoryMock.Object,
            NullLogger<AnswerPollCommandHandler>.Instance,
            _pollOptionRepositoryMock.Object);

        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionByPollAsync(
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionByPollAsync(
                It.IsNotIn(TestSeeding.UserId),
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
    }

    [Fact]
    public void Validate_ShouldReturnFailure_WhenMinPollAnswerCount()
    {
        // Arrange
        var command = new AnswerPollCommand(Guid.NewGuid(), []);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MinCount(nameof(AnswerPollCommand.PollOptionIds), DbConstraint.MinPollAnswerCount),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenMaxPollAnswerCount()
    {
        // Arrange
        var tooManyOptions = Enumerable.Range(0, DbConstraint.MaxPollAnswerCount + 1)
            .Select(_ => Guid.NewGuid())
            .ToList();
        var command = new AnswerPollCommand(Guid.NewGuid(), tooManyOptions);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxCount(nameof(AnswerPollCommand.PollOptionIds), DbConstraint.MaxPollAnswerCount),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnFailure_WhenPollOptionIdsContainsEmptyGuid()
    {
        // Arrange
        var command = new AnswerPollCommand(Guid.NewGuid(), [Guid.NewGuid(), Guid.Empty]);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.InvalidGuid,
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnSuccess_WhenPollOptionIdsAreValid()
    {
        // Arrange
        var command = new AnswerPollCommand(Guid.NewGuid(), [Guid.NewGuid(), Guid.NewGuid()]);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_IfUserIsNotParticipantOfTheSession()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new AnswerPollCommand(Guid.NewGuid(), [Guid.NewGuid()]);
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_IfCannotDeletePreviousAnswer()
    {
        // Arrange
        var command = new AnswerPollCommand(Guid.NewGuid(), [Guid.NewGuid()]);
        var pollAnswers = new List<PollAnswerEntity>
        {
            new PollAnswerEntity
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            }
        };
        _pollOptionRepositoryMock
            .Setup(r => r.GetPreviousUserAnswersAsync(
                It.IsAny<Guid>(),
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([.. pollAnswers]);

        _pollAnswerRepositoryMock
            .Setup(r => r.DeleteRangeAsync(
                It.Is<List<PollAnswerEntity>>(pa => pa.Count == pollAnswers.Count),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.SomethingWentWrong, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_IfPollHasNotFound()
    {
        // Arrange
        var pollId = Guid.NewGuid();
        var command = new AnswerPollCommand(pollId, [Guid.NewGuid()]);
        _pollOptionRepositoryMock
            .Setup(r => r.GetPreviousUserAnswersAsync(
                It.IsAny<Guid>(),
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PollEntity?)null);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.NotFound, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_IfIsTryingToMultipleVoteWhenCannot()
    {
        // Arrange
        var pollId = Guid.NewGuid();
        var command = new AnswerPollCommand(pollId, [Guid.NewGuid(), Guid.NewGuid()]);
        var pollEntity = new PollEntity
        {
            Id = pollId,
            SessionId = Guid.NewGuid(),
            Question = "Question?",
            CanUsersAddOptions = false,
            CanUsersVoteMultipleOptions = false
        };
        _pollOptionRepositoryMock
            .Setup(r => r.GetPreviousUserAnswersAsync(
                It.IsAny<Guid>(),
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(pollEntity);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.MultipleOptionsNotAllowed, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_IfCannotAddAnswers()
    {
        // Arrange
        var pollId = Guid.NewGuid();
        var pollAnswersEntity = new List<PollAnswerEntity>
        {
            new()
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            },
            new()
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            }
        };
        var command = new AnswerPollCommand(pollId,
            [
                pollAnswersEntity.First().PollOptionId, 
                pollAnswersEntity.Last().PollOptionId
            ]);
        var pollEntity = new PollEntity
        {
            Id = pollId,
            SessionId = Guid.NewGuid(),
            Question = "Question?",
            CanUsersAddOptions = false,
            CanUsersVoteMultipleOptions = true
        };
        _pollOptionRepositoryMock
            .Setup(r => r.GetPreviousUserAnswersAsync(
                It.IsAny<Guid>(),
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(pollEntity);
        _pollAnswerRepositoryMock
            .Setup(r => r.AddRangeAsync(
                It.Is<List<PollAnswerEntity>>(pae => pae.Count == pollAnswersEntity.Count),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.SomethingWentWrong, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_IfUpdatedPollIsNotFound()
    {
        // Arrange
        var pollId = Guid.NewGuid();
        var pollAnswersEntity = new List<PollAnswerEntity>
        {
            new()
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            },
            new()
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            }
        };
        var command = new AnswerPollCommand(pollId,
        [
            pollAnswersEntity.First().PollOptionId, 
            pollAnswersEntity.Last().PollOptionId
        ]);
        var pollEntity = new PollEntity
        {
            Id = pollId,
            SessionId = Guid.NewGuid(),
            Question = "Question?",
            CanUsersAddOptions = false,
            CanUsersVoteMultipleOptions = true
        };
        _pollOptionRepositoryMock
            .Setup(r => r.GetPreviousUserAnswersAsync(
                It.IsAny<Guid>(),
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(pollEntity);
        _pollAnswerRepositoryMock
            .Setup(r => r.AddRangeAsync(
                It.Is<List<PollAnswerEntity>>(pae => pae.Count == pollAnswersEntity.Count),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingWithRelatedEntitiesAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((PollEntity?)null);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.NotFound, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_IfAllParametersAreCorrect()
    {
        // Arrange
        var pollId = Guid.NewGuid();
        var pollAnswersEntity = new List<PollAnswerEntity>
        {
            new()
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            },
            new()
            {
                PollOptionId = Guid.NewGuid(),
                UserId = TestSeeding.UserId
            }
        };
        var command = new AnswerPollCommand(pollId,
        [
            pollAnswersEntity.First().PollOptionId, 
            pollAnswersEntity.Last().PollOptionId
        ]);
        var pollEntity = new PollEntity
        {
            Id = pollId,
            SessionId = Guid.NewGuid(),
            Question = "Question?",
            CanUsersAddOptions = false,
            CanUsersVoteMultipleOptions = true
        };
        _pollOptionRepositoryMock
            .Setup(r => r.GetPreviousUserAnswersAsync(
                It.IsAny<Guid>(),
                It.Is<Guid>(e => e.Equals(TestSeeding.UserId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(pollEntity);
        _pollAnswerRepositoryMock
            .Setup(r => r.AddRangeAsync(
                It.Is<List<PollAnswerEntity>>(pae => pae.Count == pollAnswersEntity.Count),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _pollRepositoryMock
            .Setup(r => r.GetByIdAsNoTrackingWithRelatedEntitiesAsync(
                It.Is<Guid>(e => e.Equals(pollId)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(pollEntity);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Data);
        TestUtilities.AssertEntityMatchesDto(pollAnswersEntity, result.Data);
    }
}