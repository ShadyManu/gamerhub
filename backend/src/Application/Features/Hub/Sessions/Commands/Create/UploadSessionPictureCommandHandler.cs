using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.Hub.Sessions;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Commands.Create;

public record UploadSessionPictureCommand(IFormFile File, Guid SessionId) : ICommand<SessionFileResourceDto?>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        return File.Length switch
        {
            > DbConstraint.MaxSizeInMb => (false, ErrorMessage.MaxSizeExceeded),
            0 => (false, ErrorMessage.EmptyFile),
            _ => (true, string.Empty)
        };
    }
}

internal sealed class UploadSessionPictureCommandHandler : ICommandHandler<UploadSessionPictureCommand, SessionFileResourceDto?>
{
    private readonly IUser _user;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly ISessionFileResourceRepository _sessionFileResourceRepository;
    private readonly IStorageService _storageService;
    private readonly ILogger <UploadSessionPictureCommandHandler> _logger;

    public UploadSessionPictureCommandHandler(IUser user, ISessionParticipantRepository sessionParticipantRepository, ISessionFileResourceRepository sessionFileResourceRepository, IStorageService storageService, ILogger<UploadSessionPictureCommandHandler> logger)
    {
        _user = user;
        _sessionParticipantRepository = sessionParticipantRepository;
        _sessionFileResourceRepository = sessionFileResourceRepository;
        _storageService = storageService;
        _logger = logger;
    }

    public async Task<Result<SessionFileResourceDto?>> Handle(UploadSessionPictureCommand request, CancellationToken cancellationToken)
    {
        // Check if the user is a participant of the session
        var isParticipant = await _sessionParticipantRepository
            .IsUserParticipantOfSessionAsync(request.SessionId, _user.Id, cancellationToken);
        if (isParticipant is false)
        {
            _logger.LogWarning("User {UserId} tried to upload a file to session {SessionId} without being a participant", _user.Id, request.SessionId);
            return Result<SessionFileResourceDto?>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        var fileName = $"{Guid.NewGuid()}_{request.File.FileName}";
        await using var fileStream = request.File.OpenReadStream();
        var imageUrl = await _storageService.UploadFileAsync(fileName, fileStream, StorageContainerEnum.Session);
        if (string.IsNullOrEmpty(imageUrl))
        {
            _logger.LogError("Failed to upload file {FileName} to storage", fileName);
            return Result<SessionFileResourceDto?>.Failure(ErrorMessage.StorageError);
        }
        
        // TODO remove when deploying
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        if (isDevelopment)
        {
            imageUrl = imageUrl.Replace("azurite", "host.docker.internal");
        }

        var sessionFileResource = new SessionFileResourceEntity
        {
            SessionId = request.SessionId,
            Name = fileName,
            Type = request.File.ContentType,
            Url = imageUrl
        };
        var isFileUploaded = await _sessionFileResourceRepository.AddAsync(sessionFileResource, cancellationToken) == 1;
        if (isFileUploaded is false)
        {
            _logger.LogError("Failed to upload file {FileName} to session {SessionId}", fileName, request.SessionId);
            await _storageService.DeleteImageAsync(sessionFileResource.Name, StorageContainerEnum.Session);
            return Result<SessionFileResourceDto?>.Failure(ErrorMessage.StorageError);
        }

        var result = sessionFileResource.Adapt<SessionFileResourceDto>();
        
        return Result<SessionFileResourceDto?>.Success(result);
    }
}