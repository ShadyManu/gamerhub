using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Dto.Chat;
using Application.Features.Hub.Sessions.Queries.GetAll;
using Application.UnitTests.Utilities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Application.UnitTests.Tests.Hub.Sessions.Queries;

public class GetSessionUsersByUsernameCommandHandlerTest
{
    private readonly Mock<ISessionParticipantRepository> _sessionParticipantRepositoryMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IUser> _userMock = new();
    private readonly GetSessionUsersByUsernameCommandHandler _handler;

    public GetSessionUsersByUsernameCommandHandlerTest()
    {
        _handler = new GetSessionUsersByUsernameCommandHandler(
            _sessionParticipantRepositoryMock.Object,
            _userRepositoryMock.Object,
            _userMock.Object,
            NullLogger<GetSessionUsersByUsernameCommandHandler>.Instance);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenUserNotInSession()
    {
        // Arrange
        var command = new GetSessionUsersByUsernameCommand(["user1", "user2"], Guid.NewGuid());
        _userMock.Setup(u => u.Id).Returns(Guid.NewGuid());
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Data);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorMessage.UnauthorizedAction, result.Error.Message);
    }
    
    [Fact]
    public async Task Handle_ShouldReturnUsers_WhenUserInSession()
    {
        // Arrange
        var command = new GetSessionUsersByUsernameCommand(["user1", "user2"], Guid.NewGuid());
        var userId = Guid.NewGuid();
        var expectedUsers = new List<SessionUserDto>
        {
            new() { Username = command.Usernames.First() },
            new() { Username = command.Usernames.Last() }
        };
        _userMock.Setup(u => u.Id).Returns(userId);
        _sessionParticipantRepositoryMock
            .Setup(r => r.IsUserParticipantOfSessionAsync(
                userId, 
                command.SessionId, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _userRepositoryMock
            .Setup(r => r.GetSessionUsersByUsernamesAsync(
                command.Usernames, 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedUsers);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Null(result.Error);
        Assert.NotNull(result.Data);
        Assert.Equal(expectedUsers.Count, result.Data.Count);
        TestUtilities.AssertCollectionsEqual<SessionUserDto>(expectedUsers, result.Data);
    }
}