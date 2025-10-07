using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.Hub.Polls;
using Application.Dto.Hub.Sessions;
using Domain.Enums;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Queries.Get;

public record GetSessionQuery(Guid SessionId) : IQuery<SessionDto?>;

internal sealed class GetSessionQueryHandler : IQueryHandler<GetSessionQuery, SessionDto?>
{
    private readonly IUser _user;
    private readonly ISessionRepository _sessionRepository;
    private readonly ISessionParticipantRepository _sessionParticipantRepository;
    private readonly IMongoService _mongoService;
    private readonly ILogger<GetSessionQueryHandler> _logger;

    public GetSessionQueryHandler(IUser user, ISessionRepository sessionRepository, ISessionParticipantRepository sessionParticipantRepository, ILogger<GetSessionQueryHandler> logger, IMongoService mongoService)
    {
        _user = user;
        _sessionRepository = sessionRepository;
        _sessionParticipantRepository = sessionParticipantRepository;
        _logger = logger;
        _mongoService = mongoService;
    }

    public async Task<Result<SessionDto?>> Handle(GetSessionQuery request, CancellationToken cancellationToken)
    {
        // Check if the User is a participant of the session
        var check = await _sessionParticipantRepository
            .IsUserParticipantOfSessionAsync(_user.Id, request.SessionId, cancellationToken);
        if (check is false)
        {
            _logger.LogWarning("User {UserId} is not a participant of session {SessionId}", _user.Id, request.SessionId);
            return Result<SessionDto?>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        var sessionFileResources = await _mongoService.GetSessionPicturesAsync(request.SessionId.ToString());
        
        var sessionEntity = await _sessionRepository
            .GetWithRelatedEntitiesNoTrackingAsync(request.SessionId, cancellationToken);
        if (sessionEntity is null)
        {
            return Result<SessionDto?>.Failure(ErrorMessage.NotFound);
        }
        
        sessionEntity.FileResources = sessionEntity.FileResources
            .Where(e => sessionFileResources.Contains(e.Url))
            .ToList();
        return Result<SessionDto?>.Success(sessionEntity.Adapt<SessionDto>());
    }
}