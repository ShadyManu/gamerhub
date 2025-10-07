using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Dto.Hub.Rooms;
using Application.Features.Hub.Rooms.Queries.GetAllByUserId;
using Application.UnitTests.Utilities;
using Moq;

namespace Application.UnitTests.Tests.Hub.Rooms.Queries;

public class GetMyRoomsQueryHandlerTest
{
    private readonly Mock<IUser> _userMock = new();
    private readonly Mock<IRoomRepository> _roomRepositoryMock = new();
    private readonly GetMyRoomsQueryHandler _handler;

    public GetMyRoomsQueryHandlerTest()
    {
        _handler = new GetMyRoomsQueryHandler(_roomRepositoryMock.Object, _userMock.Object);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccessResult_WhenRoomsExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var rooms = new List<RoomPreviewDto>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Room 1",
                GameName = "Game Name",
                GameImageUrl = "game_image_url",
                NumberOfParticipants = 5,
                NumberOfActiveSessions = 3
            },
        };
        _userMock.Setup(u => u.Id).Returns(userId);

        _roomRepositoryMock
            .Setup(r => r.GetMyRoomsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rooms);

        var query = new GetMyRoomsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Equal(rooms.Count, result.Data.Count);
        TestUtilities.AssertCollectionsEqual<RoomPreviewDto>(rooms, result.Data);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnSuccessResultWithEmptyList_WhenNoRoomsExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var rooms = new List<RoomPreviewDto>();
        _userMock.Setup(u => u.Id).Returns(userId);

        _roomRepositoryMock
            .Setup(r => r.GetMyRoomsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(rooms);

        var query = new GetMyRoomsQuery();

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }
}