namespace Application.Dto.Feedback;

public class CreateFeedbackDto
{
    public required string Title { get; init; }
    public required string Message { get; init; }
}