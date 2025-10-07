using Application.Commons.Interfaces.Auth;
using Application.Commons.Interfaces.CQRS;
using Application.Commons.Interfaces.Repositories.Hub.Rooms;
using Application.Commons.Result;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Hub.Rooms.Commands.UpdateInvite;

public record RespondRoomInviteCommand(Guid RoomId, WillParticipateEnum Action) : ICommand<bool>
{
    public (bool IsValid, string ErrorMessage) Validate()
    {
        return Action is WillParticipateEnum.Pending 
            ? (false, ErrorMessage.UnauthorizedAction)
            : (true, string.Empty);
    }
}

internal sealed class RespondRoomInviteCommandHandler : ICommandHandler<RespondRoomInviteCommand, bool>
{
    private readonly IUser _user;
    private readonly IRoomParticipantRepository _roomParticipantRepository;
    private readonly ILogger<RespondRoomInviteCommandHandler> _logger;

    public RespondRoomInviteCommandHandler(IUser user, IRoomParticipantRepository roomParticipantRepository, ILogger<RespondRoomInviteCommandHandler> logger)
    {
        _user = user;
        _roomParticipantRepository = roomParticipantRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RespondRoomInviteCommand request, CancellationToken cancellationToken)
    {
        // Check if user is allowed to perform this action for that room
        var participant = await _roomParticipantRepository
            .GetRoomParticipantIfAllowedAsync(request.RoomId, _user.Id, cancellationToken);
        if (participant is null)
        {
            _logger.LogWarning("User {UserId} tried to update room {RoomId} invite but is not a participant.", _user.Id, request.RoomId);
            return Result<bool>.Failure(ErrorMessage.UnauthorizedAction);
        }
        
        participant.WillParticipate = request.Action;
        await _roomParticipantRepository.SaveChangesAsync(cancellationToken);
        
        return Result<bool>.Success(true);
    }
}