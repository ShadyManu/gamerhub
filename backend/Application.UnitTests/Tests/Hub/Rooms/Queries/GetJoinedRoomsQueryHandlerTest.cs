using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Dto.Hub.Rooms;
using Application.Features.Hub.Rooms.Queries.GetAllByUserId;
using Application.UnitTests.Utilities;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Queries;

public class GetJoinedRoomsQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomParticipantRepository> _roomParticipantRepositoryMock = new();
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly GetJoinedRoomsQueryHandler _handler;

    public GetJoinedRoomsQueryHandlerTest()
    {
        _handler = new GetJoinedRoomsQueryHandler(
            _userMock.Object,
            _roomParticipantRepositoryMock.Object,
            _roomRepositoryMock.Object);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnJoinedRooms()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var joinedRooms = new List<RoomPreviewDto>
        {
            new RoomPreviewDto
            {
                Id = Guid.NewGuid(),
                Name = "Room 1",
                GameName = "Test game name",
                GameImageUrl = "image_url",
                NumberOfParticipants = 2,
                NumberOfActiveSessions = 1
            }
        };
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetJoinedRoomPreviewsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(joinedRooms);

        var query = new GetJoinedRoomsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Equal(joinedRooms.Count, result.Data.Count);
        TestUtilities.AssertCollectionsEqual<RoomPreviewDto>(joinedRooms, result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnEmptyList_WhenNoJoinedRooms()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var joinedRooms = new List<RoomPreviewDto>();
        _userMock.Setup(u => u.Id)
            .Returns(userId);
        _roomParticipantRepositoryMock
            .Setup(r => r.GetJoinedRoomPreviewsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(joinedRooms);

        var query = new GetJoinedRoomsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }
}