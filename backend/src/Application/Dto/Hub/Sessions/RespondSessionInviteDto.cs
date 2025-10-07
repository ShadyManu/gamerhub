using Domain.Enums;

namespace Application.Dto.Hub.Sessions;

public class RespondSessionInviteDto
{
    public required Guid SessionId { get; init; }
    public required WillParticipateEnum Action { get; init; }
}