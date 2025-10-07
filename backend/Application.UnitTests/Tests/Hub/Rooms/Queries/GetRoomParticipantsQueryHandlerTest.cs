using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Dto.Hub.Rooms;
using Application.Features.Hub.Rooms.Queries.GetRoomParticipants;
using Application.UnitTests.Utilities;
using Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Queries;

public class GetRoomParticipantsQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly GetRoomParticipantsQueryHandler _handler;

    public GetRoomParticipantsQueryHandlerTest()
    {
        _handler = new GetRoomParticipantsQueryHandler(
            _userMock.Object,
            _roomParticipantRepositoryMock.Object,
            NullLogger<GetRoomParticipantsQueryHandler>.Instance);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotOwner()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(
                roomId,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        
        var query = new GetRoomParticipantsQuery(roomId);
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnParticipants_WhenUserIsOwner()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var query = new GetRoomParticipantsQuery(roomId);
        var participants = new List<RoomParticipantDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Username = "User 1",
                WillParticipate = WillParticipateEnum.Yes,
                Role = RoleEnum.Host
            },
            new()
            {
                Id = Guid.NewGuid(),
                Username = "User 2",
                WillParticipate = WillParticipateEnum.Yes,
                Role = RoleEnum.Participant
            }
        };
        
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(
                roomId,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetRoomParticipantsByRoomIdAsync(
                roomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(participants);
        
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.NotNull(result.Data);
        Assert.Equal(participants.Count, result.Data.Count);
        TestUtilities.AssertCollectionsEqual<RoomParticipantDto>(participants, result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenUserIsOwnerAndNoParticipantsInTheRoom()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var roomId = Guid.NewGuid();
        var query = new GetRoomParticipantsQuery(roomId);
        
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserOwnerOfTheRoomAsync(
                roomId,
                userId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetRoomParticipantsByRoomIdAsync(
                roomId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }
}