using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Features.Hub.Sessions.Commands.Create;
using Domain.Entities.Hub.Sessions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Commands;

public class CreateSessionCommandHandlerTest
{
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepository = new();
    private readonly Mock<ISessionRepository> _sessionRepository = new();
    private readonly Mock<IMongoService> _mongoService = new();
    private readonly Mock<IUser> _user = new();
    private readonly CreateSessionCommandHandler _handler;

    public CreateSessionCommandHandlerTest()
    {
        _handler = new CreateSessionCommandHandler(
            _roomParticipantRepository.Object,
            _sessionRepository.Object, 
            _user.Object, _mongoService.Object,
            NullLogger<CreateSessionCommandHandler>.Instance);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenNameIsTooShort()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "ab",
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(2));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MinLength(nameof(CreateSessionCommand.Name), DbConstraint.MinSessionNameLength),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenNameIsTooLong()
    {
        // Arrange
        var longName = new string('a', DbConstraint.MaxSessionNameLength + 1);
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            longName,
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddHours(2));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxLength(nameof(CreateSessionCommand.Name), DbConstraint.MaxSessionNameLength),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenStartDateIsInThePast()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name",
            DateTime.UtcNow.AddHours(-1), 
            DateTime.UtcNow.AddHours(2));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.InvalidDate, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenStartDateIsTooFarInTheFuture()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddDays(DbConstraint.MaxDaysAfterTodayStartDateEndDate + 1), 
            DateTime.UtcNow.AddDays(DbConstraint.MaxDaysAfterTodayStartDateEndDate + 2));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxDays(nameof(CreateSessionCommand.StartDate), DbConstraint.MaxDaysAfterTodayStartDateEndDate),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenEndDateIsInThePast()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddHours(-1));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.InvalidDate, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenEndDateIsBeforeStartDate()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(2),
            DateTime.UtcNow.AddHours(1));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.GreaterThanStartDate, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnError_WhenEndDateIsTooFarInTheFuture()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddDays(DbConstraint.MaxDaysAfterTodayStartDateEndDate + 1));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxDays(nameof(CreateSessionCommand.EndDate), DbConstraint.MaxDaysAfterTodayStartDateEndDate),
            errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnSuccess_WhenAllParametersAreValid()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddHours(2));

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotMemberOfRoom()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddHours(2));
        
        _user.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepository
            .Setup(r => r.IsUserMemberOfTheRoomAsync(
                command.RoomId,
                _user.Object.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenErrorCreatingSession()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddHours(2));
        
        _user.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepository
            .Setup(r => r.IsUserMemberOfTheRoomAsync(
                command.RoomId,
                _user.Object.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        
        _sessionRepository
            .Setup(s => s.AddAsync(
                It.Is<SessionEntity>(s => s.RoomId == command.RoomId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.CreationFailed, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSessionPreviewDto_WhenSessionIsCreatedSuccessfully()
    {
        // Arrange
        var command = new CreateSessionCommand(
            Guid.NewGuid(), 
            "Valid Name", 
            DateTime.UtcNow.AddHours(1), 
            DateTime.UtcNow.AddHours(2));
        
        var userId = Guid.NewGuid();
        _user.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepository
            .Setup(r => r.IsUserMemberOfTheRoomAsync(
                command.RoomId,
                _user.Object.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        
        _sessionRepository
            .Setup(s => s.AddAsync(
                It.Is<SessionEntity>(s => s.RoomId == command.RoomId && s.Name == command.Name),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Null(result.Error);
        Assert.Equal(command.RoomId, result.Data!.RoomId);
        Assert.Equal(command.Name, result.Data.Name);
        Assert.Equal(command.StartDate, result.Data.StartDate);
        Assert.Equal(command.EndDate, result.Data.EndDate);
    }
}