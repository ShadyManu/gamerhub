using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Commands.Update;

public record RespondSessionInviteCommand(Guid SessionId, WillParticipateEnum Action) : ICommand<bool>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        return Action is WillParticipateEnum.Pending 
            ? (false, ErrorMessage.UnauthorizedAction) 
            : (true, string.Empty);
    }
}

internal sealed class RespondSessionInviteCommandHandler : ICommandHandler<RespondSessionInviteCommand, bool>
{
    private readonly IUser _user;
    private readonly ISessionRepository _sessionRepository;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly IMongoService _mongoService;
    private readonly ILogger<RespondSessionInviteCommandHandler> _logger;

    public RespondSessionInviteCommandHandler(IUser user, ISessionParticipantRepository sessionParticipantRepository, ISessionRepository sessionRepository, IRoomParticipantRepository roomParticipantRepository, ILogger<RespondSessionInviteCommandHandler> logger, IMongoService mongoService)
    {
        _user = user;
        _sessionParticipantRepository = sessionParticipantRepository;
        _sessionRepository = sessionRepository;
        _roomParticipantRepository = roomParticipantRepository;
        _logger = logger;
        _mongoService = mongoService;
    }

    public async Task<Result<bool>> Handle(RespondSessionInviteCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is member of the room
        var session = await _sessionRepository
            .GetByIdAsNoTrackingAsync(request.SessionId, cancellationToken);
        if (session is null)
        {
            _logger.LogWarning("User {UserId} tried to update session {SessionId} which does not exist", _user.Id, request.SessionId);
            return Result<bool>.Failure(ErrorMessage.InvalidUserInputs);
        }
        
        var isUserMemberOfTheRoom = await _roomParticipantRepository
            .IsUserMemberOfTheRoomAsync(session.RoomId, _user.Id, cancellationToken);
        if (isUserMemberOfTheRoom is false)
        {
            _logger.LogWarning("User {UserId} tried to update session {SessionId} without being a member of the room", _user.Id, request.SessionId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);    
        }

        var sessionParticipant = await _sessionParticipantRepository
            .GetByUserAndSessionAsync(_user.Id, request.SessionId, cancellationToken);
        if (sessionParticipant is null)
        {
            sessionParticipant = new SessionParticipantEntity
            {
                SessionId = request.SessionId,
                UserId = _user.Id,
                WillParticipate = request.Action,
                Role = session.CreatedBy == _user.Id.ToString() ? RoleEnum.Host : RoleEnum.Participant,
            };
            await _sessionParticipantRepository.AddAsync(sessionParticipant, cancellationToken);
        }
        else
        {
            sessionParticipant.WillParticipate = request.Action;
            await _sessionParticipantRepository.SaveChangesAsync(cancellationToken);
        }
        
        // Add user participant to the session chat collection
        if (request.Action == WillParticipateEnum.Yes)
        {
            await _mongoService.AddUserToMessageCollectionAsync(session.Id.ToString(), _user.Id.ToString());
        }

        return Result<bool>.Success(true);
    }
}