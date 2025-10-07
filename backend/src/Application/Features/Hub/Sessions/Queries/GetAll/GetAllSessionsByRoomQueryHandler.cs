using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Result;
using Application.Dto.Hub.Sessions;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Sessions.Queries.GetAll;

public record GetAllSessionsByRoomQuery(Guid RoomId) : IQuery<List<SessionPreviewResponseDto>>;

internal sealed  class GetAllSessionsByRoomQueryHandler : IQueryHandler<GetAllSessionsByRoomQuery, List<SessionPreviewResponseDto>>
{
    private readonly IUser _user;
    private readonly ISessionRepository _sessionRepository;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly ILogger<GetAllSessionsByRoomQueryHandler> _logger;

    public GetAllSessionsByRoomQueryHandler(IUser user, ISessionRepository sessionRepository, IRoomParticipantRepository roomParticipantRepository, ILogger<GetAllSessionsByRoomQueryHandler> logger)
    {
        _user = user;
        _sessionRepository = sessionRepository;
        _roomParticipantRepository = roomParticipantRepository;
        _logger = logger;
    }

    public async Task<Result<List<SessionPreviewResponseDto>>> Handle(GetAllSessionsByRoomQuery request, CancellationToken cancellationToken)
    {
        // Check if user has access to the room
        var hasUserAccessToTheRoom = await _roomParticipantRepository
            .IsUserMemberOfTheRoomAsync(request.RoomId, _user.Id, cancellationToken);
        if (hasUserAccessToTheRoom is false)
        {
            _logger.LogWarning("User {UserId} tried to fetch all sessions of room {RoomId} without being a participant.", _user.Id, request.RoomId);
            return Result<List<SessionPreviewResponseDto>>.Failure(ErrorMessage.UnauthorizedAction);
        }

        var sessions = await _sessionRepository
            .GetAllActiveSessionPreviewsByRoomIdAsync(request.RoomId, _user.Id, cancellationToken);
        
        var sessionPreviewResponse = sessions
            .GroupBy(e => e.StartDate?.Date)
            .Select(e => new SessionPreviewResponseDto
            {
                Day = e.Key!.Value,
                Sessions = e.ToList()
            })
            .ToList();
        
        return Result<List<SessionPreviewResponseDto>>.Success(sessionPreviewResponse);
    }
}