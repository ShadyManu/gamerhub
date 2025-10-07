using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories;
using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Result;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Feedback.Commands.Create;

public record CreateFeedbackCommand(string Title, string Message) : ICommand<bool>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        return Title.Length switch
        {
            < DbConstraint.MinFeedbackTitleLength => (false,
                ValidatorMessage.MinLength(nameof(Title), DbConstraint.MinFeedbackTitleLength)),
            > DbConstraint.MaxFeedbackTitleLength => (false,
                ValidatorMessage.MaxLength(nameof(Title), DbConstraint.MaxFeedbackTitleLength)),
            _ => Message.Length switch
            {
                < DbConstraint.MinFeedbackMessageLength => (false,
                    ValidatorMessage.MinLength(nameof(Message), DbConstraint.MinFeedbackMessageLength)),
                > DbConstraint.MaxFeedbackMessageLength => (false,
                    ValidatorMessage.MaxLength(nameof(Message), DbConstraint.MaxFeedbackMessageLength)),
                _ => (true, string.Empty)
            }
        };
    }
}

internal sealed class CreateFeedbackCommandHandler : ICommandHandler<CreateFeedbackCommand, bool>
{
    private readonly IUser _user;
    private readonly IFeedbackRepository _feedbackRepository;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<CreateFeedbackCommandHandler> _logger;

    public CreateFeedbackCommandHandler(IUser user, IFeedbackRepository feedbackRepository, IUserRepository userRepository, ILogger<CreateFeedbackCommandHandler> logger)
    {
        _user = user;
        _feedbackRepository = feedbackRepository;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(CreateFeedbackCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository
            .GetUserIdAndUsernameByIdsAsync(_user.Id, cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("User not found for ID: {UserId}", _user.Id);
            return Result<bool>.Failure(ErrorMessage.InvalidUser);
        }
        
        var feedback = new FeedbackEntity
        {
            Username = user.Value.Username,
            Title = request.Title,
            Message = request.Message
        };
        
        var result = await _feedbackRepository.AddAsync(feedback, cancellationToken);
        return Result<bool>.Success(result == 1);
    }
}