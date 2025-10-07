using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Polls;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Application.Dto.Hub.Polls;
using Domain.Entities.Hub.Polls;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Polls.Commands;

public record CreatePollCommand(
    Guid SessionId,
    string Question,
    bool CanUsersVoteMultipleOptions,
    short DurationInHours,
    List<string> Options) : ICommand<PollDto?>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        if (SessionId == Guid.Empty)
        {
            return (false, ValidatorMessage.InvalidGuid);
        }
        
        if (DurationInHours <= 0)
        {
            return (false, ValidatorMessage.InvalidDate);
        }
        
        var questionLength = Question.Length;
        switch (questionLength)
        {
            case < DbConstraint.MinPollQuestionLength:
                return (false, ValidatorMessage.MinLength(nameof(Question), DbConstraint.MinPollQuestionLength));
            case > DbConstraint.MaxPollQuestionLength:
                return (false, ValidatorMessage.MaxLength(nameof(Question), DbConstraint.MaxPollQuestionLength));
        }
        
        var optionsLength = Options.Count;
        switch(optionsLength)
        {
            case < DbConstraint.MinPollOptionCount: 
                return (false, ValidatorMessage.MinCount(nameof(Options), DbConstraint.MinPollOptionCount));
            case > DbConstraint.MaxPollOptionsCount: 
                return (false, ValidatorMessage.MaxCount(nameof(Options), DbConstraint.MaxPollOptionsCount));
        };

        return DurationInHours switch
        {
            > DbConstraint.MaxPollDurationInHours => (false,
                ValidatorMessage.MaxValue(nameof(DurationInHours), DbConstraint.MaxPollDurationInHours)),
            _ => (true, string.Empty)
        };
    }
}

internal sealed class CreatePollCommandHandler : ICommandHandler<CreatePollCommand, PollDto?>
{
    private readonly IUser _user;
    private readonly IPollRepository _pollRepository;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly ILogger<CreatePollCommandHandler> _logger;

    public CreatePollCommandHandler(IUser user, IPollRepository pollRepository, ISessionParticipantRepository sessionParticipantRepository, ILogger<CreatePollCommandHandler> logger)
    {
        _user = user;
        _pollRepository = pollRepository;
        _sessionParticipantRepository = sessionParticipantRepository;
        _logger = logger;
    }

    public async Task<Result<PollDto?>> Handle(CreatePollCommand request, CancellationToken cancellationToken)
    {
        var userId = _user.Id;
        
        // Check if the user is a participant in the session
        var isParticipant = await _sessionParticipantRepository
            .IsUserParticipantOfSessionAsync(userId, request.SessionId, cancellationToken);
        if (isParticipant is false)
        {
            _logger.LogWarning("User {UserId} tried to create a poll in session {SessionId} without being a member", _user.Id, request.SessionId);
            return Result<PollDto?>.Failure(ErrorMessage.UnauthorizedAction);
        }

        var pollEntity = new PollEntity
        {
            Id = Guid.NewGuid(),
            SessionId = request.SessionId,
            Question = request.Question,
            CanUsersAddOptions = false,
            CanUsersVoteMultipleOptions = request.CanUsersVoteMultipleOptions,
            EndDate = DateTime.UtcNow.AddHours(request.DurationInHours),
        };
        var pollOptions = request.Options.Select((option, index) => new PollOptionEntity
        {
            PollId = pollEntity.Id,
            Option = option,
            Rank = (short)index
        });
        pollEntity.Options.AddRange(pollOptions);
        
        var result = await _pollRepository.AddAsync(pollEntity, cancellationToken);
        var correctSavedCount = 1 + pollEntity.Options.Count;
        if (result != correctSavedCount)
        {
            _logger.LogError("Failed to create poll {PollId} for user {UserId}", pollEntity.Id, userId);
            _logger.LogError("Parameter: {Poll}", pollEntity);
            return Result<PollDto?>.Failure(ErrorMessage.CreationFailed);
        }
        
        var dto = new PollDto
        {
            Id = pollEntity.Id,
            SessionId = pollEntity.SessionId,
            Question = pollEntity.Question,
            CanUsersAddOptions = pollEntity.CanUsersAddOptions,
            CanUsersVoteMultipleOptions = pollEntity.CanUsersVoteMultipleOptions,
            EndDate = pollEntity.EndDate,
            Options = pollEntity.Options.Select(option => new PollOptionDto
            {
                Id = option.Id,
                PollId = pollEntity.Id,
                Option = option.Option,
                Rank = option.Rank,
                Answers = option.Answers.Select(answer => new PollAnswerDto()
                {
                    Id = answer.Id,
                    PollOptionId = option.Id,
                    Username = answer.User.Username,
                    ProfilePicture = answer.User.FileResources.FirstOrDefault() != null
                        ? answer.User.FileResources.FirstOrDefault()!.Url
                        : null
                }).ToList()
            })
            .OrderBy(e => e.Rank)
            .ToList(),
        };
        
        return Result<PollDto?>.Success(dto);
    }
}