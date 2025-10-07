using Application.Commons.Result;
using Application.Dto.Chat;
using Domain.Collections;

namespace Application.Commons.Interfaces.Services;

public interface IMongoService
{
    Task<bool> CreateMessageCollectionForSession(string sessionId);
    Task<Result<MessageCollectionDto?>> GetMessagesBySessionId(string sessionId);
    Task<MessageDto?> AddMessageToSession(string userId, string username, string sessionId, string message, string? pictureUrl);
    Task<bool> DeleteMessageCollectionBySessionId(string sessionId);
    Task<bool> AddUserToMessageCollectionAsync(string sessionId, string userId);
    Task<List<string>> GetSessionPicturesAsync(string sessionId);
}