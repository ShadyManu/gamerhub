using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Application.Dto.Chat;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Queries.GetAll;

public record GetSessionUsersByUsernameCommand(List<string> Usernames, Guid SessionId) : ICommand<List<SessionUserDto>>;

internal sealed class GetSessionUsersByUsernameCommandHandler : ICommandHandler<GetSessionUsersByUsernameCommand, List<SessionUserDto>>
{
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUser _user;
    private readonly ILogger<GetSessionUsersByUsernameCommandHandler> _logger;
    
    public GetSessionUsersByUsernameCommandHandler(ISessionParticipantRepository sessionParticipantRepository, IUserRepository userRepository, IUser user, ILogger<GetSessionUsersByUsernameCommandHandler> logger)
    {
        _sessionParticipantRepository = sessionParticipantRepository;
        _userRepository = userRepository;
        _user = user;
        _logger = logger;
    }

    public async Task<Result<List<SessionUserDto>>> Handle(GetSessionUsersByUsernameCommand request, CancellationToken cancellationToken)
    {
        // Check if user is in session
        var isUserInSession = await _sessionParticipantRepository
            .IsUserParticipantOfSessionAsync(_user.Id, request.SessionId, cancellationToken);
        if (isUserInSession is false)
        {
            _logger.LogWarning("User {UserId} tried to fetch all users of session {SessionId} without being a participant.", _user.Id, request.SessionId);
            return Result<List<SessionUserDto>>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Get users by usernames
        var users = await _userRepository
            .GetSessionUsersByUsernamesAsync(request.Usernames, cancellationToken);
        
        return Result<List<SessionUserDto>>.Success(users);
    }
}