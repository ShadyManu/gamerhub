using Application.Commons.Interfaces.Hubs;
using Application.Commons.Interfaces.Repositories.Hub.Sessions;
using Application.Commons.Interfaces.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.WebSockets;

public sealed class ChatHub : Hub<IChatClient>
{
    private readonly IMongoService _mongoService;
    private readonly ISessionParticipantRepository _participantRepository;
    private readonly IMemoryCache _cache;
    
    private const string NameIdentifier = "identity/claims/nameidentifier";
    private const string Username = "preferred_username";
    private const string CacheSeparator = "____";

    public ChatHub(
        IMongoService mongoService,
        ISessionParticipantRepository participantRepository,
        IMemoryCache cache)
    {
        _mongoService = mongoService;
        _participantRepository = participantRepository;
        _cache = cache;
    }

    public async Task JoinSessionChat(Guid sessionId)
    {
        var user = GetUserIdAndUsername();
        if (user.HasValue is false)
        {
            Context.Abort();
            return;
        }

        var check = await _participantRepository
            .Queryable()
            .AnyAsync(x => x.SessionId == sessionId && x.UserId == user.Value.UserId);
        if (check is false)
        {
            Context.Abort();
            return;
        }

        var cacheKey = GetSessionCacheKey(sessionId);
        if (!_cache.TryGetValue(cacheKey, out HashSet<Guid>? participants))
        {
            participants = [];
        }
    
        participants!.Add(user.Value.UserId);
        _cache.Set(cacheKey, participants, TimeSpan.FromMinutes(30));
        
        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());
    }

    public async Task SendMessage(string message, Guid sessionId, string? pictureUrl)
    {
        if (message.Length > 500)
        {
            return;
        }
        
        var user = GetUserIdAndUsername();
        if (user.HasValue is false)
        {
            Context.Abort();
            return;
        }
        
        var cacheKey = GetSessionCacheKey(sessionId);
        if (!_cache.TryGetValue(cacheKey, out HashSet<Guid>? participants))
        {
            var dbParticipants = await _participantRepository
                .Queryable()
                .Where(x => x.SessionId == sessionId)
                .Select(x => x.UserId)
                .ToListAsync();

            participants = new HashSet<Guid>(dbParticipants);
            _cache.Set(cacheKey, participants, TimeSpan.FromMinutes(30));
        }

        if (!participants!.Contains(user.Value.UserId))
        {
            Context.Abort();
            return;
        }
        
        var result = await _mongoService.AddMessageToSession(user.Value.UserId.ToString(), user.Value.Username, sessionId.ToString(), message, pictureUrl);
        if (result is null)
        {
            return;
        }
        
        await Clients.Group(sessionId.ToString()).ReceiveMessage(result);
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        var httpContext = Context.GetHttpContext();
        var sessionId = httpContext?.Request.Query["sessionId"].ToString();
        if (!string.IsNullOrEmpty(sessionId))
        {
            Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);
        }

        return base.OnDisconnectedAsync(exception);
    }
    private static string GetSessionCacheKey(Guid sessionId) => 
        $"SessionParticipants{CacheSeparator}{sessionId}";

    private (Guid UserId, string Username)? GetUserIdAndUsername()
    {
        var httpContext = Context.GetHttpContext();
        var claims = httpContext?.User.Claims.ToList();
        if (claims is null) return null;
        
        var nameIdentifier = claims.FirstOrDefault(c => c.Type.EndsWith(NameIdentifier))?.Value;
        var result = Guid.TryParse(nameIdentifier, out var userId);
        if (result is false) return null;
        
        var username = claims.FirstOrDefault(c => c.Type.EndsWith(Username))?.Value;
        return username.IsNullOrEmpty() ? null : (userId, username!);   
    }
}