namespace Application.Dto.SteamApi;

public class SteamReviewsDto
{
    public long AppId { get; init; }
    public int TotalReviews { get; init; }
    public double? AverageReviews { get; init; }
    public string Cursor { get; init; }
    public List<SteamReview> Reviews { get; init; }
}

public class SteamReview
{
    public string ProfileSteamId { get; init; }
    public string Nickname { get; init; }
    public string ProfilePicture { get; init; }
    public string PlayTime { get; init; }
    public string Review { get; init; }
    public bool IsPositive { get; init; }
}