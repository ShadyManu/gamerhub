using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Application.Dto.Hub.Polls;
using Domain.Entities.Hub.Polls;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Polls.Commands;

public record AnswerPollCommand(Guid PollId, List<Guid> PollOptionIds) : ICommand<PollDto?>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        return PollOptionIds.Count switch
        {
            < DbConstraint.MinPollAnswerCount =>
                (false, ValidatorMessage.MinCount(nameof(PollOptionIds), DbConstraint.MinPollAnswerCount)),
            > DbConstraint.MaxPollAnswerCount =>
                (false, ValidatorMessage.MaxCount(nameof(PollOptionIds), DbConstraint.MaxPollAnswerCount)),
            _ => PollOptionIds.All(e => e != Guid.Empty)
                ? (true, string.Empty)
                : (false, ValidatorMessage.InvalidGuid)
        };
    }
}

internal sealed class AnswerPollCommandHandler : ICommandHandler<AnswerPollCommand, PollDto?>
{
    private readonly IUser _user;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly IPollRepository _pollRepository;
    private readonly IPollOptionRepository _pollOptionRepository;
    private readonly IPollAnswerRepository _pollAnswerRepository;
    private readonly ILogger<AnswerPollCommandHandler> _logger;

    public AnswerPollCommandHandler(
        IUser user,
        ISessionParticipantRepository sessionParticipantRepository,
        IPollRepository pollRepository,
        IPollAnswerRepository pollAnswerRepository,
        ILogger<AnswerPollCommandHandler> logger,
        IPollOptionRepository pollOptionRepository)
    {
        _user = user;
        _sessionParticipantRepository = sessionParticipantRepository;
        _pollRepository = pollRepository;
        _pollAnswerRepository = pollAnswerRepository;
        _logger = logger;
        _pollOptionRepository = pollOptionRepository;
    }

    public async Task<Result<PollDto?>> Handle(AnswerPollCommand request, CancellationToken cancellationToken)
    {
        var userId = _user.Id;
        
        // Check if the User is a participant of the session
        var isParticipant = await _sessionParticipantRepository
            .IsUserParticipantOfSessionByPollAsync(_user.Id, request.PollId, cancellationToken);
        if (isParticipant is false)
        {
            _logger.LogWarning(
                "User {UserId} tried to answer a Poll {PollId} without being a member of the session.",
                _user.Id, request.PollId);
            return Result<PollDto?>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        // Check if the Poll is already answered
        var previousUserAnswer = await _pollOptionRepository
            .GetPreviousUserAnswersAsync(request.PollId, _user.Id, cancellationToken);
        if (previousUserAnswer.Count > 0)
        {
            // Remove previous answers
            var result = await _pollAnswerRepository.DeleteRangeAsync(previousUserAnswer, cancellationToken);
            if (result != previousUserAnswer.Count)
            {
                _logger.LogError("Something went wrong while deleting the previous answers: {PreviousAnswers}", previousUserAnswer);
                return Result<PollDto?>.Failure(ErrorMessage.SomethingWentWrong);
            } 
        }
        
        // Add the new answers
        var pollEntity = await _pollRepository
            .GetByIdAsNoTrackingAsync(request.PollId, cancellationToken);
        if (pollEntity is null)
        {
            _logger.LogWarning("Poll {PollId} not found.", request.PollId);
            return Result<PollDto?>.Failure(ErrorMessage.NotFound);
        }
        
        if (pollEntity.CanUsersVoteMultipleOptions is false && request.PollOptionIds.Count > 1)
        {
            _logger.LogWarning("Poll {PollId} doesn't allow multiple choices.", request.PollId);
            return Result<PollDto?>.Failure(ErrorMessage.MultipleOptionsNotAllowed);
        }

        var pollAnswers = request.PollOptionIds
            .Select(optionId => new PollAnswerEntity
            {
                PollOptionId = optionId,
                UserId = userId,
            })
            .ToList();
        
        var answerResult = await _pollAnswerRepository.AddRangeAsync(pollAnswers, cancellationToken);
        if (answerResult is false)
        {
            _logger.LogError("Failed to answer poll {PollId} for user {UserId} with Options {PollOptionsIds}", request.PollId, userId, request.PollOptionIds);
            return Result<PollDto?>.Failure(ErrorMessage.SomethingWentWrong);
        }
        
        var updatedPollEntity = await _pollRepository
            .GetByIdAsNoTrackingWithRelatedEntitiesAsync(request.PollId, cancellationToken);
        if (updatedPollEntity is null)
        {
            _logger.LogWarning("Poll {PollId} not found.", request.PollId);
            return Result<PollDto?>.Failure(ErrorMessage.NotFound);
        }

        return Result<PollDto?>.Success(updatedPollEntity.Adapt<PollDto>());
    }
}