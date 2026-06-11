using StackExchange.Redis;

namespace IdentityFold.Web.Verification;

public class RedisVerificationCodeStore : IVerificationCodeStore
{
    private readonly IConnectionMultiplexer _redis;

    public RedisVerificationCodeStore(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task StoreAsync(string email, string code, TimeSpan expiry)
    {
        var db = _redis.GetDatabase();
        await db.StringSetAsync($"verify_code:{email}", code, expiry);
    }

    public async Task<bool> VerifyAsync(string email, string code)
    {
        var db = _redis.GetDatabase();
        var stored = await db.StringGetAsync($"verify_code:{email}");
        if (stored.IsNullOrEmpty) return false;
        return stored.ToString() == code;
    }

    public async Task RemoveAsync(string email)
    {
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync($"verify_code:{email}");
    }
}
