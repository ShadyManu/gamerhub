using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Features.Hub.Sessions.Commands.Update;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Commands;

public class RespondSessionInviteCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionRepository> _sessionRepositoryMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly Mock<IMongoService> _mongoServiceMock = new();
    private readonly RespondSessionInviteCommandHandler _handler;

    public RespondSessionInviteCommandHandlerTest()
    {
        _handler = new RespondSessionInviteCommandHandler(
            _userMock.Object,
            _sessionParticipantRepositoryMock.Object,
            _sessionRepositoryMock.Object,
            _roomParticipantRepositoryMock.Object,
            NullLogger<RespondSessionInviteCommandHandler>.Instance,
            _mongoServiceMock.Object);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenActionIsPending()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Pending);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.False(isValid);
        Assert.Equal(ErrorMessage.UnauthorizedAction, errorMessage);
    }

    [Fact]
    public void Validate_ShouldReturnSuccess_WhenActionIsSuccessful()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Yes);

        // Act
        var (isValid, errorMessage) = command.Validate();

        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenSessionDoesNotExist()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Yes);
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((SessionEntity?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.InvalidUserInputs, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotMemberOfTheRoom()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Yes);
        var sessionEntity = new SessionEntity
        {
            RoomId = Guid.NewGuid(),
            Name = "Session 1"
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionEntity);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserMemberOfTheRoomAsync(
                sessionEntity.RoomId, 
                _userMock.Object.Id, 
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
    public async Task Handle_ShouldReturnSuccess_WhenUserIsNotYetParticipant()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Yes);
        var sessionEntity = new SessionEntity
        {
            RoomId = Guid.NewGuid(),
            Name = "Session 1"
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionEntity);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserMemberOfTheRoomAsync(
                sessionEntity.RoomId, 
                _userMock.Object.Id, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionParticipantRepositoryMock.Setup(r => r.GetByUserAndSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((SessionParticipantEntity?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Data);
        Assert.Null(result.Error);
        _sessionParticipantRepositoryMock.Verify(r => r.AddAsync(
                It.Is<SessionParticipantEntity>(s => s.SessionId == command.SessionId && s.UserId == _userMock.Object.Id && s.WillParticipate == command.Action),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenUserIsAlreadyParticipant()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Yes);
        var sessionEntity = new SessionEntity
        {
            RoomId = Guid.NewGuid(),
            Name = "Session 1"
        };
        var sessionParticipant = new SessionParticipantEntity
        {
            SessionId = command.SessionId,
            UserId = _userMock.Object.Id,
            WillParticipate = WillParticipateEnum.Yes,
            Role = RoleEnum.Participant
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionEntity);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserMemberOfTheRoomAsync(
                sessionEntity.RoomId, 
                _userMock.Object.Id, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionParticipantRepositoryMock.Setup(r => r.GetByUserAndSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionParticipant);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Data);
        Assert.Null(result.Error);
        _sessionParticipantRepositoryMock.Verify(r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [Fact]
    public async Task Handle_ShouldAddUserToMessageCollection_WhenUserWillParticipate()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.Yes);
        var sessionEntity = new SessionEntity
        {
            RoomId = Guid.NewGuid(),
            Name = "Session 1"
        };
        var sessionParticipant = new SessionParticipantEntity
        {
            SessionId = command.SessionId,
            UserId = _userMock.Object.Id,
            WillParticipate = WillParticipateEnum.Yes,
            Role = RoleEnum.Participant
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionEntity);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserMemberOfTheRoomAsync(
                sessionEntity.RoomId, 
                _userMock.Object.Id, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionParticipantRepositoryMock.Setup(r => r.GetByUserAndSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionParticipant);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Data);
        Assert.Null(result.Error);
        _mongoServiceMock.Verify(s => s.AddUserToMessageCollectionAsync(
                sessionEntity.Id.ToString(), 
                _userMock.Object.Id.ToString()),
            Times.Once);
    }
    
    [Fact]
    public async Task Handle_ShouldNotAddUserToMessageCollection_WhenUserWillNotParticipate()
    {
        // Arrange
        var command = new RespondSessionInviteCommand(Guid.NewGuid(), WillParticipateEnum.No);
        var sessionEntity = new SessionEntity
        {
            RoomId = Guid.NewGuid(),
            Name = "Session 1"
        };
        var sessionParticipant = new SessionParticipantEntity
        {
            SessionId = command.SessionId,
            UserId = _userMock.Object.Id,
            WillParticipate = WillParticipateEnum.Yes,
            Role = RoleEnum.Participant
        };
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionRepositoryMock.Setup(r => r.GetByIdAsNoTrackingAsync(
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionEntity);
        _roomParticipantRepositoryMock.Setup(r => r.IsUserMemberOfTheRoomAsync(
                sessionEntity.RoomId, 
                _userMock.Object.Id, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _sessionParticipantRepositoryMock.Setup(r => r.GetByUserAndSessionAsync(
                _userMock.Object.Id, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionParticipant);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.Data);
        Assert.Null(result.Error);
        _mongoServiceMock.Verify(s => s.AddUserToMessageCollectionAsync(
                sessionEntity.Id.ToString(), 
                _userMock.Object.Id.ToString()),
            Times.Never);
    }
}