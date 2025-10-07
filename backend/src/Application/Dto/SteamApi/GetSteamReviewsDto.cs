namespace Application.Dto.SteamApi;

public class GetSteamReviewsDto
{
    public long AppId { get; init; }
    public string? Cursor { get; init; }
}