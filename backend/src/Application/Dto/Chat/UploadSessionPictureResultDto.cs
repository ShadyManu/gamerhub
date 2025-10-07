namespace Application.Dto.Chat;

public class UploadSessionPictureResultDto
{
    public required Guid SessionFileResourceId { get; init; }
    public required string ImageUrl { get; init; }
}