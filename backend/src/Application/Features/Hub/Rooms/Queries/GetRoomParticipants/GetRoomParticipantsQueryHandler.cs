using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Application.Dto.Hub.Rooms;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Rooms.Queries.GetRoomParticipants;

public record GetRoomParticipantsQuery(Guid RoomId) : IQuery<List<RoomParticipantDto>>;

internal sealed class GetRoomParticipantsQueryHandler : IQueryHandler<GetRoomParticipantsQuery, List<RoomParticipantDto>>
{
    private readonly IUser _user;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly ILogger<GetRoomParticipantsQueryHandler> _logger;

    public GetRoomParticipantsQueryHandler(IUser user, IRoomParticipantRepository roomParticipantRepository, ILogger<GetRoomParticipantsQueryHandler> logger)
    {
        _user = user;
        _roomParticipantRepository = roomParticipantRepository;
        _logger = logger;
    }

    public async Task<Result<List<RoomParticipantDto>>> Handle(GetRoomParticipantsQuery request, CancellationToken cancellationToken)
    {
        var isOwner = await _roomParticipantRepository
            .IsUserOwnerOfTheRoomAsync(request.RoomId, _user.Id, cancellationToken);
        if (isOwner is false)
        {
            _logger.LogWarning("User {UserId} tried to get participants of room {RoomId} without being the owner", _user.Id, request.RoomId);
            return Result<List<RoomParticipantDto>>.Failure(ErrorMessage.UnauthorizedAction);
        }

        var roomParticipants = await _roomParticipantRepository
            .GetRoomParticipantsByRoomIdAsync(request.RoomId, cancellationToken);
        
        return Result<List<RoomParticipantDto>>.Success(roomParticipants);
    }
}