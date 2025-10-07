using System.Linq.Expressions;
using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Features.Hub.Rooms.Commands.Create;
using Domain.Entities.Hub.Rooms;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Commands;

public class EditRoomCommandHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly EditRoomCommandHandler _handler;

    public EditRoomCommandHandlerTest()
    {
        _handler = new EditRoomCommandHandler(
            _userMock.Object,
            _roomParticipantRepositoryMock.Object,
            _userRepositoryMock.Object,
            _roomRepositoryMock.Object,
            NullLogger<EditRoomCommandHandler>.Instance);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenNameIsTooLong()
    {
        // Arrange
        var longName = new string('a', DbConstraint.MaxRoomNameLength + 1); 
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            longName,
            [],
            []);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MaxLength(
                nameof(EditRoomCommand.RoomName), DbConstraint.MaxRoomNameLength),errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenNameIsTooShort()
    {
        // Arrange
        var shortName = new string('a', DbConstraint.MinRoomNameLength - 1); 
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            shortName,
            [],
            []);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(
            ValidatorMessage.MinLength(
                nameof(EditRoomCommand.RoomName), DbConstraint.MinRoomNameLength),errorMessage);
    }

    [Fact]
    public void Validate_ShouldReturnInvalid_WhenRoomIdIsInvalid()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.Empty,
            "ValidName",
            [],
            []);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ValidatorMessage.InvalidGuid,errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnValid_WhenParametersAreValid()
    {
        // Arrange
        var validName = new string('a', (DbConstraint.MinRoomNameLength + DbConstraint.MaxRoomNameLength) / 2); 
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            validName,
            [],
            []);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenUserIsNotOwner()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            "ValidName",
            [],
            []);
        
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(command.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenRoomDoesNotExist()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            "ValidName",
            [],
            []);
        
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(command.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdAsync(
                command.RoomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((RoomEntity?)null);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.NotFound, result.Error.Message);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenThereAreUsersToRemove()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            "ValidName",
            [],
            ["user1", "user2"]);
        var entity = new RoomEntity
        {
            Id = command.RoomId,
            Name = command.RoomName,
            GameId = Guid.NewGuid()
        };
        
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(command.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdAsync(
                command.RoomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        _userRepositoryMock
            .Setup(r => r.GetAllUserIdsFromUsernamesAsync(command.UsersToRemove))
            .ReturnsAsync([Guid.NewGuid(), Guid.NewGuid()]);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        _roomParticipantRepositoryMock.Verify(r => r.ExecuteDeleteAsync(
            It.IsAny<Expression<Func<RoomParticipantEntity,bool>>>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenThereAreNoUsersToAdd()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            "ValidName",
            [],
            []);
        var entity = new RoomEntity
        {
            Id = command.RoomId,
            Name = command.RoomName,
            GameId = Guid.NewGuid()
        };
        
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(command.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdAsync(
                command.RoomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenUsersToAddAreAlreadyInside()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            "ValidName",
            ["user1", "user2"],
            []);
        var entity = new RoomEntity
        {
            Id = command.RoomId,
            Name = command.RoomName,
            GameId = Guid.NewGuid()
        };
        List<Guid> existingUserIds = [Guid.NewGuid(), Guid.NewGuid()];
        
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(command.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdAsync(
                command.RoomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        _userRepositoryMock
            .Setup(r => r.GetAllUserIdsFromUsernamesAsync(command.UsersToRemove))
            .ReturnsAsync([]);
        _userRepositoryMock
            .Setup(r => r.GetAllUserIdsFromUsernamesAsync(command.UsersToAdd))
            .ReturnsAsync(existingUserIds);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetExistingUserIdsOfRoomAsync(
                command.RoomId,
                existingUserIds,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUserIds);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task Handle_ShouldReturnSuccess_WhenAllThereAreNewUsersToAdd()
    {
        // Arrange
        var command = new EditRoomCommand(
            Guid.NewGuid(),
            "ValidName",
            ["user1", "user2"],
            []);
        var entity = new RoomEntity
        {
            Id = command.RoomId,
            Name = command.RoomName,
            GameId = Guid.NewGuid()
        };
        List<Guid> existingUserIds = [Guid.NewGuid(), Guid.NewGuid()];
        List<Guid> userIdsToAdd = [Guid.NewGuid(), Guid.NewGuid()];
        
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(command.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomRepositoryMock
            .Setup(r => r.GetByIdAsync(
                command.RoomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        _userRepositoryMock
            .Setup(r => r.GetAllUserIdsFromUsernamesAsync(command.UsersToRemove))
            .ReturnsAsync([]);
        _userRepositoryMock
            .Setup(r => r.GetAllUserIdsFromUsernamesAsync(command.UsersToAdd))
            .ReturnsAsync(userIdsToAdd);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetExistingUserIdsOfRoomAsync(
                command.RoomId,
                userIdsToAdd,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        _roomParticipantRepositoryMock.Verify(r => r.AddRangeAsync(
            It.Is<List<RoomParticipantEntity>>(list => 
                list.Count == existingUserIds.Count && 
                list.First().UserId.Equals(userIdsToAdd.First()) &&
                list.Last().UserId.Equals(userIdsToAdd.Last())),
            It.IsAny<CancellationToken>()), Times.Once);
        Assert.True(result.Data);
    }
}