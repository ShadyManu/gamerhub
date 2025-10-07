namespace Application.Commons.Result;

public static class ErrorMessage
{
    public const string NotFound = "Resource not found";
    public const string InvalidUser = "Invalid User";
    public const string InvalidCredentials = "Invalid Credentials";
    public const string UnauthorizedAction = "Unauthorized Action";
    public const string CreationFailed = "Creation Failed";
    public const string IdentityError = "Identity Error";
    public const string InvalidUserInputs = "Invalid User Inputs";
    public const string UsernameOrEmailAlreadyExists = "Username or Email Already Exists";
    public const string FailedUploadFile = "Failed to upload file";
    public const string MaxSizeExceeded = "File size exceeds the limit.";
    public const string EmptyFile = "File is empty.";
    public const string StorageError = "Storage Error";
    public const string AlreadyCreateRoom = "User has already created a room for this game.";
    public const string PasswordsDoNotMatch = "Passwords do not match.";
    public const string MultipleOptionsNotAllowed = "Multiple options are not allowed.";
    
    // Generic
    public const string SomethingWentWrong = "Something went wrong";
}