using System.Text.Json;
using StackExchange.Redis;

namespace IdentityFold.Web.Session;

public class RedisSessionStore : ISessionStore
{
    private readonly IConnectionMultiplexer _redis;

    public RedisSessionStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task CreateAsync(UserSession session, TimeSpan expiry)
    {
        var db = _redis.GetDatabase();
        var json = JsonSerializer.Serialize(session);
        await db.StringSetAsync($"session:{session.SessionId}", json, expiry);
        await db.SetAddAsync($"user_sessions:{session.UserId}", session.SessionId);
    }

    public async Task<UserSession?> GetAsync(string sessionId)
    {
        var db = _redis.GetDatabase();
        var json = await db.StringGetAsync($"session:{sessionId}");
        if (json.IsNullOrEmpty) return null;
        return JsonSerializer.Deserialize<UserSession>(json!);
    }

    public async Task<IReadOnlyList<UserSession>> GetByUserAsync(long userId)
    {
        var db = _redis.GetDatabase();
        var sessionIds = await db.SetMembersAsync($"user_sessions:{userId}");
        var sessions = new List<UserSession>();
        foreach (var id in sessionIds)
        {
            var s = await GetAsync(id!);
            if (s is not null) sessions.Add(s);
        }
        return sessions;
    }

    public async Task DeleteAsync(string sessionId)
    {
        var db = _redis.GetDatabase();
        var session = await GetAsync(sessionId);
        if (session is not null)
        {
            await db.SetRemoveAsync($"user_sessions:{session.UserId}", sessionId);
        }
        await db.KeyDeleteAsync($"session:{sessionId}");
    }

    public async Task DeleteByUserAsync(long userId, string? exceptSessionId = null)
    {
        var db = _redis.GetDatabase();
        var sessionIds = await db.SetMembersAsync($"user_sessions:{userId}");
        foreach (var id in sessionIds)
        {
            var sid = id!;
            if (sid == exceptSessionId) continue;
            await db.KeyDeleteAsync($"session:{sid}");
            await db.SetRemoveAsync($"user_sessions:{userId}", sid);
        }
    }
}
