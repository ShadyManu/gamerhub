namespace Application.Commons.Result;

public static class ValidatorMessage
{
    public const string InvalidGuid = "You have provided wrong Id(s).";
    public const string InvalidDate = "You have provided a wrong date.";

    public const string LessThanEndDate = "The field 'StartDate' must be less than the End Date.";
    public const string GreaterThanStartDate = "The field 'EndDate' must be greater than the Start Date.";

    public static string MinValue(string propertyName, short minValue) =>
        $"The field '{propertyName}' must be more than {minValue}.";
    public static string MaxValue(string propertyName, short maxValue) =>
        $"The field '{propertyName}' must be less than {maxValue}.";
    public static string MinLength(string propertyName, short minLength) =>
        $"The field '{propertyName}' must be more than {minLength} characters.";
    public static string MaxLength(string propertyName, short maxLength) =>
        $"The field '{propertyName}' must be less than {maxLength} characters.";
    public static string MinCount(string propertyName, short minCount) =>
        $"The field '{propertyName}' must have more than {minCount} entries.";
    public static string MaxCount(string propertyName, short maxCount) =>
        $"The field '{propertyName}' must have less than {maxCount} entries.";
    public static string MaxDays(string propertyName, short maxDays) =>
        $"'{propertyName}' must be within {maxDays} days from now.";
}