using Application.Dto.Chat;

namespace Application.Commons.Interfaces.Hubs;

public interface IChatClient
{
    Task ReceiveMessage(MessageDto message);
}