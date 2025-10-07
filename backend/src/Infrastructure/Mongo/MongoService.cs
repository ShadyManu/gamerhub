using Application.Commons.Interfaces.Repositories.User;
using Application.Commons.Interfaces.Services;
using Application.Commons.Result;
using Application.Dto.Chat;
using Domain.Collections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Infrastructure.Mongo;

public class MongoService : IMongoService
{
    private readonly IMongoCollection<MessageCollection> _messages;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<MongoService> _logger;

    public MongoService(IMongoDatabase database, IUserRepository userRepository, ILogger<MongoService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;

        _messages = database.GetCollection<MessageCollection>("Messages");
    }
    
    public async Task<bool> CreateMessageCollectionForSession(string sessionId)
    {
        var stringSessionId = sessionId;
        var existingCollection = await _messages
            .Find(mc => mc.SessionId == stringSessionId)
            .FirstOrDefaultAsync();
        if (existingCollection is not null)
        {
            return false;
        }

        var newCollection = new MessageCollection
        {
            Id = ObjectId.GenerateNewId().ToString(),
            SessionId = stringSessionId,
            UserIds = [],
            Messages = []
        };

        await _messages.InsertOneAsync(newCollection);
        return true;
    }
    
    public async Task<Result<MessageCollectionDto?>> GetMessagesBySessionId(string sessionId)
    {
        var messages = await _messages
            .Find(mc => mc.SessionId == sessionId)
            .FirstOrDefaultAsync();
        if (messages is null)
        {
            _logger.LogError("Session not found for sessionId: {SessionId} inside MessageCollection", sessionId);
            return Result<MessageCollectionDto?>.Failure("Session not found");
        }
        
        var userIdsInsideMessages = messages.Messages
            .Select(m => m.UserId)
            .Distinct()
            .ToList();
        var userIds = messages.UserIds
            .Concat(userIdsInsideMessages)
            .Distinct()
            .ToList();

        var users = await _userRepository
            .Queryable()
            .Where(e => userIds.Contains(e.Id.ToString()))
            .Include(e => e.FileResources)
            .Select(e => new { Id = e.Id.ToString(), e.Username, e.FileResources })
            .ToListAsync();
        var messageCollectionDto = new MessageCollectionDto
        {
            Id = messages.Id,
            SessionId = messages.SessionId,
            Messages = messages.Messages.Select(m => new MessageDto
            {
                Username = users.Find(u => u.Id.Equals(m.UserId, StringComparison.OrdinalIgnoreCase))?.Username ?? "Unknown",
                MessageText = m.MessageText,
                PictureUrl = m.PictureUrl,
                Timestamp = m.Timestamp,
            }).ToList(),
            Users = users.Select(u => new SessionUserDto
            {
                Username = u.Username,
                ProfilePicture = u.FileResources.FirstOrDefault()?.Url
            }).ToList()
        };
        
        return Result<MessageCollectionDto?>.Success(messageCollectionDto);
    }

    public async Task<MessageDto?> AddMessageToSession(string userId, string username, string sessionId, string message, string? pictureUrl)
    {
        var messageToAdd = new Message
        {
            UserId = userId,
            MessageText = message,
            PictureUrl = pictureUrl,
            Timestamp = DateTime.UtcNow
        };
        // Find the collection for the specific session
        var filter = Builders<MessageCollection>
            .Filter
            .Eq(mc => mc.SessionId, sessionId);

        var update = Builders<MessageCollection>
            .Update
            .Push(mc => mc.Messages, messageToAdd);

        try
        {
            var result = await _messages.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true });
            // if something went wrong return null
            if (result.ModifiedCount == 0)
            {
                _logger.LogError("Failed to add message to session {SessionId}", sessionId);
                _logger.LogError("Message: {MessageText}", messageToAdd.MessageText);
                return null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while adding message to session {SessionId}", sessionId);
        }
        
        return new MessageDto
        {
            Username = username,
            MessageText = message,
            PictureUrl = pictureUrl,
            Timestamp = DateTime.UtcNow,
        };
    }

    public async Task<bool> DeleteMessageCollectionBySessionId(string sessionId)
    {
        var filter = Builders<MessageCollection>.Filter.Eq(mc => mc.SessionId, sessionId);
        var result = await _messages.DeleteOneAsync(filter);

        return result.DeletedCount > 0;
    }
    
    public async Task<bool> AddUserToMessageCollectionAsync(string sessionId, string userId)
    {
        var filter = Builders<MessageCollection>.Filter.Eq(mc => mc.SessionId, sessionId);
        if (filter is null)
        {
            _logger.LogError("Session not found for sessionId: {SessionId} inside MessageCollection", sessionId);
            return false;
        }
        
        var update = Builders<MessageCollection>.Update.AddToSet(mc => mc.UserIds, userId);
        var result = await _messages.UpdateOneAsync(filter, update);
        return result.ModifiedCount > 0;
    }

    public async Task<List<string>> GetSessionPicturesAsync(string sessionId)
    {
        var session = await _messages
            .Find(mc => mc.SessionId == sessionId)
            .FirstOrDefaultAsync();
        if (session is null) 
        {
            return [];
        }

        return session.Messages
            .Where(m => !string.IsNullOrEmpty(m.PictureUrl))
            .Select(m => m.PictureUrl!)
            .ToList();
    }
}