using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Features.Hub.Rooms.Commands.UpdateInvite;
using Domain.Entities.Hub.Rooms;
using Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Commands;

public class RespondRoomInviteCommandHandlerTest
{
    private readonly Mock<IUser> _user = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepository = new();
    private readonly RespondRoomInviteCommandHandler _handler;

    public RespondRoomInviteCommandHandlerTest()
    {
        _handler = new RespondRoomInviteCommandHandler(
            _user.Object,
            _roomParticipantRepository.Object, 
            NullLogger<RespondRoomInviteCommandHandler>.Instance);
    }
    
    [Fact]
    public void Validate_ShouldReturnInvalid_WhenActionIsPending()
    {
        // Arrange
        var command = new RespondRoomInviteCommand(Guid.NewGuid(), Domain.Enums.WillParticipateEnum.Pending);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.False(isValid);
        Assert.Equal(ErrorMessage.UnauthorizedAction, errorMessage);
    }
    
    [Fact]
    public void Validate_ShouldReturnValid_WhenActionIsNotPending()
    {
        // Arrange
        var command = new RespondRoomInviteCommand(Guid.NewGuid(), Domain.Enums.WillParticipateEnum.Yes);
        
        // Act
        var (isValid, errorMessage) = command.Validate();
        
        // Assert
        Assert.True(isValid);
        Assert.Equal(string.Empty, errorMessage);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotParticipant()
    {
        // Arrange
        var command = new RespondRoomInviteCommand(Guid.NewGuid(), Domain.Enums.WillParticipateEnum.Yes);
        _user.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepository
            .Setup(r => r.GetRoomParticipantIfAllowedAsync(
                command.RoomId,
                _user.Object.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((RoomParticipantEntity?)null);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.False(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldUpdateParticipant_WhenUserIsParticipant()
    {
        // Arrange
        var command = new RespondRoomInviteCommand(
            Guid.NewGuid(), 
            WillParticipateEnum.No);
        var userId = Guid.NewGuid();
        var participant = new RoomParticipantEntity
        {
            UserId = userId,
            RoomId = command.RoomId,
            WillParticipate = WillParticipateEnum.Pending,
            Role = RoleEnum.Participant
        };
        
        _user.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepository
            .Setup(r => r.GetRoomParticipantIfAllowedAsync(
                command.RoomId,
                _user.Object.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(participant);
        
        // Act
        var result = await _handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.True(result.Data);
        Assert.Null(result.Error);
        Assert.Equal(WillParticipateEnum.No, participant.WillParticipate);
        _roomParticipantRepository
            .Verify(r => r.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
                Times.Once);
    }
}