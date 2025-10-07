using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Commands.Delete;

public record DeleteSessionCommand(Guid SessionId) : ICommand<bool>;

internal sealed class DeleteSessionCommandHandler : ICommandHandler<DeleteSessionCommand, bool>
{
    private readonly IUser _user;
    private readonly ISessionRepository _sessionRepository;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly ILogger<DeleteSessionCommandHandler> _logger;

    public DeleteSessionCommandHandler(IUser user, ISessionRepository sessionRepository, ILogger<DeleteSessionCommandHandler> logger, ISessionParticipantRepository sessionParticipantRepository)
    {
        _user = user;
        _sessionRepository = sessionRepository;
        _logger = logger;
        _sessionParticipantRepository = sessionParticipantRepository;
    }

    public async Task<Result<bool>> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is the owner of the session and nobody else but him is in the session
        var canDelete = await _sessionParticipantRepository
            .IsUserOwnerOfSessionAndOnlyParticipantAsync(_user.Id, request.SessionId, cancellationToken);
        if (canDelete is false)
        {
            _logger.LogWarning("User {UserId} tried to delete session {SessionId} without being the owner", _user.Id, request.SessionId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Delete the session
        var deleteResult = await _sessionRepository
            .DeleteAsync(request.SessionId, cancellationToken);
        
        return Result<bool>.Success(deleteResult == 1);
    }
}