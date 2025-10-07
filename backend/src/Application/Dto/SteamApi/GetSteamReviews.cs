using Newtonsoft.Json;

namespace Application.Dto.SteamApi;

public class GetSteamReviews
{
    [JsonProperty("success")]
    public int Success { get; init; }
    
    [JsonProperty("query_summary")]
    public QuerySummary QuerySummary { get; init; }
    
    [JsonProperty("reviews")]
    public List<Review> Reviews { get; set; }
    
    [JsonProperty("cursor")]
    public string Cursor { get; init; }
}

public class QuerySummary
{
    [JsonProperty("num_reviews")]
    public int NumReviews { get; init; }
    
    [JsonProperty("review_score")]
    public int ReviewScore { get; init; }
    
    [JsonProperty("review_score_desc")]
    public string ReviewScoreDesc { get; init; }
    
    [JsonProperty("total_positive")]
    public int TotalPositive { get; init; }
    
    [JsonProperty("total_negative")]
    public int TotalNegative { get; init; }
    
    [JsonProperty("total_reviews")]
    public int TotalReviews { get; init; }
}

public class Review
{
    [JsonProperty("recommendationid")]
    public string RecommendationId { get; init; }
    
    [JsonProperty("author")]
    public Author Author { get; init; }
    
    [JsonProperty("language")]
    public string Language { get; init; }
    
    [JsonProperty("review")]
    public string ReviewText { get; init; }
    
    [JsonProperty("timestamp_created")]
    public long TimestampCreated { get; init; }
    
    [JsonProperty("timestamp_updated")]
    public long TimestampUpdated { get; init; }
    
    [JsonProperty("voted_up")]
    public bool VotedUp { get; init; }
    
    [JsonProperty("votes_up")]
    public int VotesUp { get; init; }
    
    [JsonProperty("votes_funny")]
    public int VotesFunny { get; init; }
    
    [JsonProperty("weighted_vote_score")]
    public double WeightedVoteScore { get; init; }
    
    [JsonProperty("comment_count")]
    public int CommentCount { get; init; }
    
    [JsonProperty("steam_purchase")]
    public bool SteamPurchase { get; init; }
    
    [JsonProperty("received_for_free")]
    public bool ReceivedForFree { get; init; }
    
    [JsonProperty("written_during_early_access")]
    public bool WrittenDuringEarlyAccess { get; init; }
    
    [JsonProperty("primarily_steam_deck")]
    public bool PrimarilySteamDeck { get; init; }
}

public class Author
{
    [JsonProperty("steamid")]
    public string SteamId { get; init; }
    
    [JsonProperty("num_games_owned")]
    public int NumGamesOwned { get; init; }
    
    [JsonProperty("num_reviews")]
    public int NumReviews { get; init; }
    
    [JsonProperty("playtime_forever")]
    public int? PlaytimeForever { get; init; }
    
    [JsonProperty("playtime_last_two_weeks")]
    public int? PlaytimeLastTwoWeeks { get; init; }
    
    [JsonProperty("playtime_at_review")]
    public int? PlaytimeAtReview { get; init; }
    
    [JsonProperty("last_played")]
    public long? LastPlayed { get; init; }
}