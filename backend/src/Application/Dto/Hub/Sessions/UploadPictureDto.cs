using Microsoft.AspNetCore.Http;

namespace Application.Dto.Hub.Sessions;

public class UploadPictureDto
{
    public required IFormFile File { get; init; }
    public required Guid SessionId { get; init; }
}