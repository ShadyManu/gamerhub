using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Domain.Entities.User;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Application.Features.User.Commands.Create;

public record UploadUserProfilePictureCommand(IFormFile File) : ICommand<string?>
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

internal sealed class UploadUserProfilePictureCommandHandler : ICommandHandler<UploadUserProfilePictureCommand, string?>
{
    private readonly IUser _user;
    private readonly IStorageService _storageService;
    private readonly IUserFileResourceRepository _userFileResourceRepository;
    private readonly ILogger<UploadUserProfilePictureCommandHandler> _logger;

    public UploadUserProfilePictureCommandHandler(IUser user, IStorageService storageService, IUserFileResourceRepository userFileResourceRepository, ILogger<UploadUserProfilePictureCommandHandler> logger)
    {
        _user = user;
        _storageService = storageService;
        _userFileResourceRepository = userFileResourceRepository;
        _logger = logger;
    }


    public async Task<Result<string?>> Handle(UploadUserProfilePictureCommand request, CancellationToken cancellationToken)
    {
        var userId = _user.Id;
        
        // Delete previous profile picture if there's any
        await _userFileResourceRepository
            .ExecuteDeleteAsync(e => e.UserId == userId, cancellationToken);
        
        var fileName = $"{Guid.NewGuid()}_{request.File.FileName}";
        await using var fileStream = request.File.OpenReadStream();
        var imageUrl = await _storageService.UploadFileAsync(fileName, fileStream, StorageContainerEnum.User);
        if (string.IsNullOrEmpty(imageUrl))
        {
            _logger.LogError("Failed to upload file {FileName} for user {UserId}", fileName, userId);
            return Result<string?>.Failure(ErrorMessage.FailedUploadFile);
        }
        
        // TODO remove when deploying
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
        if (isDevelopment)
        {
            imageUrl = imageUrl.Replace("azurite", "host.docker.internal");
        }

        var profilePicture = new UserFileResourceEntity
        {
            UserId = userId,
            Name = fileName,
            Type = request.File.ContentType,
            Url = imageUrl
        };
        var result = await _userFileResourceRepository.AddAsync(profilePicture, cancellationToken);
        return result == 1 
            ? Result<string?>.Success(imageUrl) 
            : Result<string?>.Failure(ErrorMessage.FailedUploadFile);
    }
}