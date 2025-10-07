namespace Application.Dto.Hub.Sessions;

public class SessionPreviewResponseDto
{
    public required DateTime Day { get; init; }
    public List<SessionPreviewDto> Sessions { get; init; } = [];
}