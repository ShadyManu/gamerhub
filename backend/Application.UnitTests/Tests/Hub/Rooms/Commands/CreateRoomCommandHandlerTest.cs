using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Features.Hub.Rooms.Commands.Create;
using Application.Features.Hub.Rooms.Queries.GetCanCreateRoom;
using Domain.Entities.Hub.Rooms;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Commands;

public class CreateRoomCommandHandlerTest
{
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<ISender> _senderMock = new();
    private readonly CreateRoomCommandHandler _handler;

    public CreateRoomCommandHandlerTest()
    {
        _handler = new CreateRoomCommandHandler(
            _roomRepositoryMock.Object,
            _roomParticipantRepositoryMock.Object,
            _userMock.Object,
            _userRepositoryMock.Object,
            _senderMock.Object,
            NullLogger<CreateRoomCommandHandler>.Instance);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenNameIsTooLong()
    {
        // Arrange
        var longName = new string('a', DbConstraint.MaxRoomNameLength + 1); 
        var command = new CreateRoomCommand(
            Guid.NewGuid(),
            longName,
            ["user1", "user2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxLength(
                nameof(CreateRoomCommand.Name), DbConstraint.MaxRoomNameLength),errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenNameIsTooShort()
    {
        // Arrange
        var shortName = new string('a', DbConstraint.MinRoomNameLength - 1); 
        var command = new CreateRoomCommand(
            Guid.NewGuid(),
            shortName,
            ["user1", "user2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MinLength(
                nameof(CreateRoomCommand.Name), DbConstraint.MinRoomNameLength),errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnValid_WhenNameIsWithinLimits()
    {
        // Arrange
        var validName = new string('a', (DbConstraint.MinRoomNameLength + DbConstraint.MaxRoomNameLength) / 2); 
        var command = new CreateRoomCommand(
            Guid.NewGuid(),
            validName,
            ["user1", "user2"]);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserCannotCreateRoom()
    {
        // Arrange
        var command = new CreateRoomCommand(
            Guid.NewGuid(),
            "Valid Room Name",
            ["user1", "user2"]);
        _senderMock.Setup(s => s.Send(
                It.Is<CanCreateRoomQuery>(e => e.GameId == command.GameId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.AlreadyCreateRoom, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenNoOtherUserAreInvited()
    {
        // Arrange
        var command = new CreateRoomCommand(
            Guid.NewGuid(),
            "Valid Room Name",
            []);
        _senderMock.Setup(s => s.Send(
                It.Is<CanCreateRoomQuery>(e => e.GameId == command.GameId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Data);
        _roomRepositoryMock.Verify(r => r.AddAsync(
            It.Is<RoomEntity>(e => e.GameId == command.GameId && e.Name == command.Name),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenOtherUsersAreInvited()
    {
        // Arrange
        var invitedUsernames = new List<string> { "user1", "user2" };
        var command = new CreateRoomCommand(
            Guid.NewGuid(),
            "Valid Room Name",
            invitedUsernames);
        _senderMock.Setup(s => s.Send(
                It.Is<CanCreateRoomQuery>(e => e.GameId == command.GameId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        
        _userRepositoryMock.Setup(r => r.GetAllUserIdsFromUsernamesAsync(
                It.Is<List<string>>(e =>
                    e.Count == invitedUsernames.Count &&
                    e.Contains("user1") &&
                    e.Contains("user2"))))
            .ReturnsAsync([Guid.NewGuid(), Guid.NewGuid()]);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Data);
        _roomParticipantRepositoryMock.Verify(r => r.AddRangeAsync(
            It.Is<List<RoomParticipantEntity>>(e => e.Count == invitedUsernames.Count + 1),
            It.IsAny<CancellationToken>()),
            Times.Once);
    }
}