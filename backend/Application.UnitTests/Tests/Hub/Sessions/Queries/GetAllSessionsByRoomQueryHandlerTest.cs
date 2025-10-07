using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Application.Dto.Hub.Sessions;
using Application.Features.Hub.Sessions.Queries.GetAll;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Queries;

public class GetAllSessionsByRoomQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<ISessionRepository> _sessionRepositoryMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly GetAllSessionsByRoomQueryHandler _handler;

    public GetAllSessionsByRoomQueryHandlerTest()
    {
        _handler = new GetAllSessionsByRoomQueryHandler(
            _userMock.Object,
            _sessionRepositoryMock.Object,
            _roomParticipantRepositoryMock.Object,
            NullLogger<GetAllSessionsByRoomQueryHandler>.Instance);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserIsNotParticipantOfTheRoom()
    {
        // Arrange
        var query = new GetAllSessionsByRoomQuery(Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserMemberOfTheRoomAsync(query.RoomId, _userMock.Object.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSessionsGroupedByDay_WhenUserIsParticipantOfTheRoom()
    {
        // Arrange
        var roomId = Guid.NewGuid();
        var query = new GetAllSessionsByRoomQuery(roomId);
        var userId = Guid.NewGuid();
        _userMock.Setup(u => u.Id).Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.IsUserMemberOfTheRoomAsync(query.RoomId, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        
        var sessions = new List<SessionPreviewDto>
        {
            new()
            {
                Id = Guid.NewGuid(), 
                StartDate = DateTime.UtcNow.AddHours(1),
                RoomId = roomId,
                Name = "Session 1",
                Role = RoleEnum.Participant,
                ParticipantCount = 2,
                WillParticipate = WillParticipateEnum.Yes
            },
            new()
            {
                Id = Guid.NewGuid(), 
                StartDate = DateTime.UtcNow.AddDays(1),
                RoomId = roomId,
                Name = "Session 2",
                Role = RoleEnum.Participant,
                ParticipantCount = 5,
                WillParticipate = WillParticipateEnum.No
            },
        };
        
        _sessionRepositoryMock
            .Setup(s => s.GetAllActiveSessionPreviewsByRoomIdAsync(
                query.RoomId,
                userId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessions);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Null(result.Error);
        Assert.Equal(2, result.Data!.Count);
    }
}