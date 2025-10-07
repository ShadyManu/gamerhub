using Application.Commons.Constants;
using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.Hub.Sessions;
using Domain.Entities.Hub.Sessions;
using Domain.Enums;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Commands.Create;

public record CreateSessionCommand(Guid RoomId, string Name, DateTime StartDate, DateTime EndDate)
    : ICommand<SessionPreviewDto>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        switch (Name.Length)
        {
            case < DbConstraint.MinSessionNameLength:
                return (false, ValidatorMessage.MinLength(nameof(Name), DbConstraint.MinSessionNameLength));
            case > DbConstraint.MaxSessionNameLength:
                return (false, ValidatorMessage.MaxLength(nameof(Name), DbConstraint.MaxSessionNameLength));
        }

        var sevenDaysFromNow = DateTime.UtcNow.AddDays(DbConstraint.MaxDaysAfterTodayStartDateEndDate);
        if (StartDate <= DateTime.UtcNow)
            return (false, ValidatorMessage.InvalidDate);
        if (StartDate >= sevenDaysFromNow)
            return (false, ValidatorMessage.MaxDays(nameof(StartDate), DbConstraint.MaxDaysAfterTodayStartDateEndDate));
        
        if (EndDate <= DateTime.UtcNow)
            return (false, ValidatorMessage.InvalidDate);
        if (EndDate < StartDate)
            return (false, ValidatorMessage.GreaterThanStartDate);
        if (EndDate >= sevenDaysFromNow)
            return (false, ValidatorMessage.MaxDays(nameof(EndDate), DbConstraint.MaxDaysAfterTodayStartDateEndDate));
        
        return (true, string.Empty);
    }
}

internal sealed class CreateSessionCommandHandler : ICommandHandler<CreateSessionCommand, SessionPreviewDto>
{
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IMongoService _mongoService;
    private readonly IUser _user;
    private readonly ILogger<CreateSessionCommandHandler> _logger;

    public CreateSessionCommandHandler(IRoomParticipantRepository roomParticipantRepository, ISessionRepository sessionRepository, IUser user, IMongoService mongoService, ILogger<CreateSessionCommandHandler> logger)
    {
        _roomParticipantRepository = roomParticipantRepository;
        _sessionRepository = sessionRepository;
        _user = user;
        _mongoService = mongoService;
        _logger = logger;
    }

    public async Task<Result<SessionPreviewDto>> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        // Check if the User is a member of the room
        var check = await _roomParticipantRepository
            .IsUserMemberOfTheRoomAsync(request.RoomId, _user.Id, cancellationToken);
        if (check is false)
        {
            _logger.LogWarning("User {UserId} tried to create a session in room {RoomId} without being a member", _user.Id, request.RoomId);
            return Result<SessionPreviewDto>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        var session = new SessionEntity
        {
            RoomId = request.RoomId,
            Name = request.Name,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            
        };
        var owner = new SessionParticipantEntity
        {
            SessionId = session.Id,
            UserId = _user.Id,
            WillParticipate = WillParticipateEnum.Yes,
            Role = RoleEnum.Host
        };
        session.Participants.Add(owner);

        var result = await _sessionRepository.AddAsync(session, cancellationToken);
        if (result != 2)
        {
            _logger.LogError("Failed to create session {SessionId} for user {UserId}", session.Id, _user.Id);
            _logger.LogError("Parameter: {Session}", session);
            return Result<SessionPreviewDto>.Failure(ErrorMessage.CreationFailed);
        }
        
        await _mongoService.CreateMessageCollectionForSession(session.Id.ToString());
        await _mongoService.AddUserToMessageCollectionAsync(session.Id.ToString(), _user.Id.ToString());

        var dto = session.Adapt<SessionPreviewDto>();
        dto.WillParticipate = owner.WillParticipate;
        dto.ParticipantCount = 1;
        
        return Result<SessionPreviewDto>.Success(dto);
    }
}