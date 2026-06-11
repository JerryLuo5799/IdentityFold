using StackExchange.Redis;

namespace IdentityFold.Web.RateLimit;

public class RedisRateLimiter : IRateLimiter
{
    private readonly IConnectionMultiplexer _redis;

    public RedisRateLimiter(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<bool> IsAllowedAsync(string key, int maxAttempts, TimeSpan window)
    {
        var db = _redis.GetDatabase();
        var redisKey = $"ratelimit:{key}";

        var current = await db.StringIncrementAsync(redisKey);
        if (current == 1)
        {
            await db.KeyExpireAsync(redisKey, window);
        }

        return current <= maxAttempts;
    }
}
