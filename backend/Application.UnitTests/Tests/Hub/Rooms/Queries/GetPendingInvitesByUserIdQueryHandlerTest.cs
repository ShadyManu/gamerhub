using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.User;
using Application.Dto.Hub.Rooms;
using Application.Features.Hub.Rooms.Queries.GetPendingInvitesByUserId;
using Application.UnitTests.Utilities;
using Domain.Entities.Hub.Rooms;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Queries;

public class GetPendingInvitesByUserIdQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly Mock<IGameRepository> _gameRepositoryMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly GetPendingInvitesByUserIdQueryHandler _handler;

    public GetPendingInvitesByUserIdQueryHandlerTest()
    {
        _handler = new GetPendingInvitesByUserIdQueryHandler(
            _userMock.Object,
            _roomParticipantRepositoryMock.Object,
            _userRepositoryMock.Object,
            _roomRepositoryMock.Object,
            _gameRepositoryMock.Object);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoPendingInvites()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetPendingRoomInviteAsync(
                userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        
        var query = new GetPendingInvitesByUserIdQuery();
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnPendingInvites_WhenThereArePendingInvites()
    {
        // Arrange
        var userId = Guid.NewGuid();
        List<(Guid, string)> userIdsAndUsernames = [(userId, "username")];
        var pendingInviteDto = new PendingRoomInviteDto()
        {
            RoomId = Guid.NewGuid(),
            GameImageUrl = "image_url",
            CreatedBy = userId.ToString(),
            GameName = "Example Game"
        };
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetPendingRoomInviteAsync(
                userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([pendingInviteDto]);
        _userRepositoryMock
            .Setup(r => r.GetUsersIdsAndUsernamesByIdsAsync(
                It.Is<List<Guid>>(ids => ids.Count == userIdsAndUsernames.Count)))
            .ReturnsAsync(userIdsAndUsernames);
        
        var query = new GetPendingInvitesByUserIdQuery();
        
        // Act
        var result = await _handler.Handle(query, CancellationToken.None);
        
        // Assert
        Assert.Null(result.Error);
        Assert.NotNull(result.Data);
        Assert.NotEmpty(result.Data);
        Assert.Equal(pendingInviteDto.RoomId, result.Data.First().RoomId);
        Assert.Equal(pendingInviteDto.GameImageUrl, result.Data.First().GameImage);
        Assert.Equal(pendingInviteDto.GameName, result.Data.First().GameName);
        Assert.Equal(userIdsAndUsernames.First().Item2, result.Data.First().InvitedBy);
    }
}