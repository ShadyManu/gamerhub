namespace Application.Commons.Constants;

public static class DbConstraint
{
    // User
    public const short MinUsernameLength = 3;
    public const short MaxUsernameLength = 20;
    
    public const short MinFirstNameLength = 0;
    public const short MaxFirstNameLength = 50;
    
    public const short MinLastNameLength = 0;
    public const short MaxLastNameLength = 50;
    
    public const short MinEmailLength = 3;
    public const short MaxEmailLength = 50;
    
    public const short MinPasswordLength = 8;
    public const short MaxPasswordLength = 50;
    
    // Rooms
    public const short MinRoomNameLength = 3;
    public const short MaxRoomNameLength = 50;
    
    // Sessions
    public const short MinSessionNameLength = 3;
    public const short MaxSessionNameLength = 50;
    public const short MaxDaysAfterTodayStartDateEndDate = 7;
    
    // Files
    public const int MaxSizeInMb = 20 * 1024 * 1024; // 20 MB
    
    // Feedback
    public const short MinFeedbackTitleLength = 3;
    public const short MaxFeedbackTitleLength = 50;
    public const short MinFeedbackMessageLength = 3;
    public const short MaxFeedbackMessageLength = 500;
    
    // Polls
    public const short MinPollQuestionLength = 3;
    public const short MaxPollQuestionLength = 50;
    public const short MinPollOptionLength = 1;
    public const short MaxPollOptionLength = 50;
    public const short MinPollOptionCount = 2;
    public const short MaxPollOptionsCount = 10;
    public const short MinPollAnswerCount = 1;
    public const short MaxPollAnswerCount = 10;
    public const short MinPollDurationInHours = 1;
    public const short MaxPollDurationInHours = 168; // 7 days
    
    // Games
    public const short MinGameNameLength = 3;
    public const short MaxGameNameLength = 250;
}