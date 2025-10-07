using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Commands.Delete;

public record DeleteSessionPictureCommand(Guid SessionId, Guid SessionFileResourceId) : ICommand<bool>;

internal sealed class DeleteSessionPictureCommandHandler : ICommandHandler<DeleteSessionPictureCommand, bool>
{
    private readonly IUser _user;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly ISessionFileResourceRepository _sessionFileResourceRepository;
    private readonly IStorageService _storageService;
    private readonly ILogger<DeleteSessionPictureCommandHandler> _logger;

    public DeleteSessionPictureCommandHandler(IUser user, ISessionParticipantRepository sessionParticipantRepository, IStorageService storageService, ISessionFileResourceRepository sessionFileResourceRepository, ILogger<DeleteSessionPictureCommandHandler> logger)
    {
        _user = user;
        _sessionParticipantRepository = sessionParticipantRepository;
        _storageService = storageService;
        _sessionFileResourceRepository = sessionFileResourceRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(DeleteSessionPictureCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is a participant of the session
        var isParticipant = await _sessionParticipantRepository
            .IsUserParticipantOfSessionAsync(_user.Id, request.SessionId, cancellationToken);
        if (isParticipant is false)
        {
            _logger.LogWarning("User {UserId} tried to delete a file from session {SessionId} without being a participant", _user.Id, request.SessionId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Check if the user is the owner of the picture
        var sessionFileResource = await _sessionFileResourceRepository
            .GetSessionFileResourceIfOwnerAsync(_user.Id, request.SessionId, request.SessionFileResourceId, cancellationToken);
        if (sessionFileResource is null)
        {
            _logger.LogWarning("User {UserId} tried to delete a file {FileName} from session {SessionId} without being the owner", _user.Id, sessionFileResource?.Name, request.SessionId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }

        // Delete the file from storage
        var result = await _storageService.DeleteImageAsync(sessionFileResource.Name, StorageContainerEnum.Session);
        if (result is false)
        {
            _logger.LogError("Failed to delete file {FileName} from storage", sessionFileResource.Name);
            return Result<bool>.Failure(ErrorMessage.StorageError);
        }
        
        await _sessionFileResourceRepository.DeleteAsync(sessionFileResource.Id, cancellationToken);

        return Result<bool>.Success(true);
    }
}